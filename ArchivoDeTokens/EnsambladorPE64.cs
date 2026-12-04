using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace ArchivoDeTokens
{
    /// <summary>
    /// Registros fisicos de 64 bits de la arquitectura x86-64 (Windows 11).
    /// El valor numerico coincide con la codificacion oficial de Intel (0..15).
    /// </summary>
    public enum RegistroX64
    {
        RAX = 0,
        RCX = 1,
        RDX = 2,
        RBX = 3,
        RSP = 4,
        RBP = 5,
        RSI = 6,
        RDI = 7,
        R8  = 8,
        R9  = 9,
        R10 = 10,
        R11 = 11,
        R12 = 12,
        R13 = 13,
        R14 = 14,
        R15 = 15
    }

    /// <summary>
    /// Registros vectoriales SSE2 de 64 bits usados para numeros flotantes (FLOT).
    /// </summary>
    public enum RegistroFlotanteX64
    {
        XMM0 = 0,
        XMM1 = 1
    }

    /// <summary>
    /// Representa una variable, constante de cadena o buffer dentro de la seccion .data.
    /// </summary>
    public class EntradaSeccionDatos
    {
        public string EtiquetaSimbolica { get; set; }
        public string NombreOriginal { get; set; }
        public string TipoDato { get; set; }
        public byte[] BytesIniciales { get; set; }
        public int AlineacionBytes { get; set; } = 8;
        public int DesplazamientoEnData { get; set; }
        public ulong DireccionVirtual { get; set; }
        public string DeclaracionEnsamblador { get; set; }
        public string Comentario { get; set; }
    }

    /// <summary>
    /// Representa una instruccion ya codificada en Lenguaje Maquina x86-64,
    /// lista para mostrarse en la tabla de codigo maquina y escribirse en el archivo .EXE.
    /// </summary>
    public class InstruccionMaquinaX64
    {
        public int NumeroInstruccion { get; set; }
        public ulong DireccionVirtual { get; set; }
        public string DireccionHex => $"0x{DireccionVirtual:X16}";
        public string Seccion { get; set; }
        public string Etiqueta { get; set; }
        public string InstruccionEnsamblador { get; set; }
        public byte[] BytesMaquina { get; set; } = Array.Empty<byte>();
        public string CodigoHexadecimal => BytesMaquina.Length == 0 ? "-" : string.Join(" ", BytesMaquina.Select(b => b.ToString("X2")));
        public string CodigoBinario => BytesMaquina.Length == 0 ? "-" : string.Join(" ", BytesMaquina.Select(b => Convert.ToString(b, 2).PadLeft(8, '0')));
        public int TamanoBytes => BytesMaquina.Length;
        public string Comentario { get; set; }
    }

    /// <summary>
    /// Representa un segmento real del ejecutable PE32+ y la memoria en tiempo de ejecucion.
    /// </summary>
    public class SegmentoMemoriaX64
    {
        public string NombreSegmento { get; set; }
        public string DireccionInicioHex { get; set; }
        public string DireccionFinHex { get; set; }
        public int TamanoUsadoBytes { get; set; }
        public int TamanoReservadoBytes { get; set; }
        public string Permisos { get; set; }
        public string Proposito { get; set; }
    }

    /// <summary>
    /// Referencia pendiente (salto, llamada, variable en .data o API de Windows en .rdata)
    /// que se parcha en la segunda pasada del ensamblador binario.
    /// </summary>
    internal class ParcheDesplazamientoRelativo
    {
        public int PosicionEnBufferTexto { get; set; }
        public int PosicionSiguienteInstruccion { get; set; }
        public int IndiceInstruccionLista { get; set; }
        public int OffsetDentroInstruccion { get; set; }
        public string TipoDestino { get; set; } // "ETIQUETA", "DATA", "IAT"
        public string NombreDestino { get; set; }
    }

    /// <summary>
    /// Ensamblador binario nativo x86-64 y constructor de archivos ejecutables PE32+ (64 bits)
    /// para Windows 11. Genera codigo maquina real (hexadecimal y binario) sin herramientas externas.
    /// </summary>
    public class EnsambladorPE64
    {
        public const ulong DireccionBaseImagen = 0x0000000140000000UL;
        public const uint AlineacionSeccionMemoria = 0x1000;
        public const uint AlineacionSeccionArchivo = 0x0200;
        public const uint RvaSeccionTexto = 0x1000;

        // Funciones nativas de kernel32.dll importadas en la IAT
        private static readonly string[] FuncionesImportadasKernel32 =
        {
            "ExitProcess",
            "GetStdHandle",
            "WriteFile",
            "ReadFile"
        };

        private readonly List<byte> _bytesSeccionTexto = new List<byte>();
        private readonly Dictionary<string, int> _mapaEtiquetasCodigo = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly List<ParcheDesplazamientoRelativo> _parchesPendientes = new List<ParcheDesplazamientoRelativo>();
        private readonly List<InstruccionMaquinaX64> _listaInstrucciones = new List<InstruccionMaquinaX64>();
        private readonly List<EntradaSeccionDatos> _entradasDatos = new List<EntradaSeccionDatos>();
        private readonly Dictionary<string, EntradaSeccionDatos> _mapaDatosPorEtiqueta = new Dictionary<string, EntradaSeccionDatos>(StringComparer.Ordinal);

        private string _etiquetaPendienteProximaInstruccion = "";
        private int _numeroSecuencialInstruccion = 0;

        public IReadOnlyList<EntradaSeccionDatos> EntradasDatos => _entradasDatos;
        public IReadOnlyList<InstruccionMaquinaX64> InstruccionesMaquina => _listaInstrucciones;

        // =====================================================================
        // REGISTRO DE DATOS EN LA SECCION .data
        // =====================================================================
        public EntradaSeccionDatos RegistrarVariableQword(string etiquetaSimbolica, string nombreOriginal, string tipoDato, long valorInicial, string comentario)
        {
            if (_mapaDatosPorEtiqueta.TryGetValue(etiquetaSimbolica, out var existente))
                return existente;

            var entrada = new EntradaSeccionDatos
            {
                EtiquetaSimbolica = etiquetaSimbolica,
                NombreOriginal = nombreOriginal,
                TipoDato = tipoDato,
                BytesIniciales = BitConverter.GetBytes(valorInicial),
                AlineacionBytes = 8,
                DeclaracionEnsamblador = $"{etiquetaSimbolica,-22} QWORD {valorInicial}",
                Comentario = comentario
            };
            _entradasDatos.Add(entrada);
            _mapaDatosPorEtiqueta[etiquetaSimbolica] = entrada;
            return entrada;
        }

        public EntradaSeccionDatos RegistrarVariableReal8(string etiquetaSimbolica, string nombreOriginal, double valorInicial, string comentario)
        {
            if (_mapaDatosPorEtiqueta.TryGetValue(etiquetaSimbolica, out var existente))
                return existente;

            string textoValor = valorInicial.ToString("0.0####", CultureInfo.InvariantCulture);
            var entrada = new EntradaSeccionDatos
            {
                EtiquetaSimbolica = etiquetaSimbolica,
                NombreOriginal = nombreOriginal,
                TipoDato = "FLOT",
                BytesIniciales = BitConverter.GetBytes(valorInicial),
                AlineacionBytes = 8,
                DeclaracionEnsamblador = $"{etiquetaSimbolica,-22} REAL8 {textoValor}",
                Comentario = comentario
            };
            _entradasDatos.Add(entrada);
            _mapaDatosPorEtiqueta[etiquetaSimbolica] = entrada;
            return entrada;
        }

        public EntradaSeccionDatos RegistrarCadenaLiteral(string etiquetaSimbolica, string textoSinComillas, bool agregarSaltoLinea, string comentario)
        {
            if (_mapaDatosPorEtiqueta.TryGetValue(etiquetaSimbolica, out var existente))
                return existente;

            var bytesLista = new List<byte>(Encoding.ASCII.GetBytes(NormalizarTextoAsciiConsola(textoSinComillas)));
            if (agregarSaltoLinea)
            {
                bytesLista.Add(13); // CR
                bytesLista.Add(10); // LF
            }
            bytesLista.Add(0); // Terminador nulo

            string textoEscapado = NormalizarTextoAsciiConsola(textoSinComillas).Replace("\"", "'");
            string declaracion = agregarSaltoLinea
                ? $"{etiquetaSimbolica,-22} DB \"{textoEscapado}\", 13, 10, 0"
                : $"{etiquetaSimbolica,-22} DB \"{textoEscapado}\", 0";

            var entrada = new EntradaSeccionDatos
            {
                EtiquetaSimbolica = etiquetaSimbolica,
                NombreOriginal = $"\"{textoEscapado}\"",
                TipoDato = "CADENA",
                BytesIniciales = bytesLista.ToArray(),
                AlineacionBytes = 1,
                DeclaracionEnsamblador = declaracion,
                Comentario = comentario
            };
            _entradasDatos.Add(entrada);
            _mapaDatosPorEtiqueta[etiquetaSimbolica] = entrada;
            return entrada;
        }

        public EntradaSeccionDatos RegistrarBufferCeros(string etiquetaSimbolica, int tamanoBytes, string comentario)
        {
            if (_mapaDatosPorEtiqueta.TryGetValue(etiquetaSimbolica, out var existente))
                return existente;

            var entrada = new EntradaSeccionDatos
            {
                EtiquetaSimbolica = etiquetaSimbolica,
                NombreOriginal = etiquetaSimbolica,
                TipoDato = "BUFFER",
                BytesIniciales = new byte[tamanoBytes],
                AlineacionBytes = 8,
                DeclaracionEnsamblador = $"{etiquetaSimbolica,-22} DB {tamanoBytes} DUP(0)",
                Comentario = comentario
            };
            _entradasDatos.Add(entrada);
            _mapaDatosPorEtiqueta[etiquetaSimbolica] = entrada;
            return entrada;
        }

        // =====================================================================
        // DEFINICION DE ETIQUETAS Y EMISION DE INSTRUCCIONES x86-64
        // =====================================================================
        public void DefinirEtiqueta(string nombreEtiqueta)
        {
            _mapaEtiquetasCodigo[nombreEtiqueta] = _bytesSeccionTexto.Count;
            _etiquetaPendienteProximaInstruccion = string.IsNullOrEmpty(_etiquetaPendienteProximaInstruccion)
                ? nombreEtiqueta + ":"
                : _etiquetaPendienteProximaInstruccion + " " + nombreEtiqueta + ":";
        }

        private void EmitirInstruccionCruda(string textoEnsamblador, byte[] bytesMaquina, string comentario,
            string tipoParche = null, string nombreDestinoParche = null, int offsetParcheEnInstruccion = -1)
        {
            int inicioEnTexto = _bytesSeccionTexto.Count;
            _bytesSeccionTexto.AddRange(bytesMaquina);
            int finEnTexto = _bytesSeccionTexto.Count;

            _numeroSecuencialInstruccion++;
            var registro = new InstruccionMaquinaX64
            {
                NumeroInstruccion = _numeroSecuencialInstruccion,
                DireccionVirtual = DireccionBaseImagen + RvaSeccionTexto + (ulong)inicioEnTexto,
                Seccion = ".text",
                Etiqueta = _etiquetaPendienteProximaInstruccion,
                InstruccionEnsamblador = textoEnsamblador,
                BytesMaquina = (byte[])bytesMaquina.Clone(),
                Comentario = comentario
            };
            _etiquetaPendienteProximaInstruccion = "";
            int indiceRegistro = _listaInstrucciones.Count;
            _listaInstrucciones.Add(registro);

            if (!string.IsNullOrEmpty(tipoParche))
            {
                _parchesPendientes.Add(new ParcheDesplazamientoRelativo
                {
                    PosicionEnBufferTexto = inicioEnTexto + offsetParcheEnInstruccion,
                    PosicionSiguienteInstruccion = finEnTexto,
                    IndiceInstruccionLista = indiceRegistro,
                    OffsetDentroInstruccion = offsetParcheEnInstruccion,
                    TipoDestino = tipoParche,
                    NombreDestino = nombreDestinoParche
                });
            }
        }

        // =====================================================================
        // CODIFICADORES DE INSTRUCCIONES REALES INTEL x86-64
        // =====================================================================
        private static byte ConstruirRex(bool ancho64, bool extReg, bool extIndex, bool extRm)
        {
            return (byte)(0x40
                | (ancho64 ? 0x08 : 0)
                | (extReg ? 0x04 : 0)
                | (extIndex ? 0x02 : 0)
                | (extRm ? 0x01 : 0));
        }

        private static byte ModRM(int mod, int reg, int rm)
        {
            return (byte)(((mod & 3) << 6) | ((reg & 7) << 3) | (rm & 7));
        }

        private static bool EsExtendido(RegistroX64 r) => ((int)r) >= 8;
        private static int Id3Bits(RegistroX64 r) => ((int)r) & 7;
        private static string NombreReg(RegistroX64 r) => r.ToString().ToLowerInvariant();
        private static string NombreRegByteBajo(RegistroX64 r)
        {
            switch (r)
            {
                case RegistroX64.RAX: return "al";
                case RegistroX64.RCX: return "cl";
                case RegistroX64.RDX: return "dl";
                case RegistroX64.RBX: return "bl";
                case RegistroX64.RSP: return "spl";
                case RegistroX64.RBP: return "bpl";
                case RegistroX64.RSI: return "sil";
                case RegistroX64.RDI: return "dil";
                default: return r.ToString().ToLowerInvariant() + "b";
            }
        }

        public void EmitirPush(RegistroX64 reg, string comentario)
        {
            var bytes = EsExtendido(reg)
                ? new byte[] { 0x41, (byte)(0x50 + Id3Bits(reg)) }
                : new byte[] { (byte)(0x50 + Id3Bits(reg)) };
            EmitirInstruccionCruda($"push {NombreReg(reg)}", bytes, comentario);
        }

        public void EmitirPop(RegistroX64 reg, string comentario)
        {
            var bytes = EsExtendido(reg)
                ? new byte[] { 0x41, (byte)(0x58 + Id3Bits(reg)) }
                : new byte[] { (byte)(0x58 + Id3Bits(reg)) };
            EmitirInstruccionCruda($"pop {NombreReg(reg)}", bytes, comentario);
        }

        public void EmitirRet(string comentario)
        {
            EmitirInstruccionCruda("ret", new byte[] { 0xC3 }, comentario);
        }

        public void EmitirCqo(string comentario)
        {
            EmitirInstruccionCruda("cqo", new byte[] { 0x48, 0x99 }, comentario);
        }

        public void EmitirMovRegReg(RegistroX64 destino, RegistroX64 fuente, string comentario)
        {
            byte rex = ConstruirRex(true, EsExtendido(fuente), false, EsExtendido(destino));
            var bytes = new byte[] { rex, 0x89, ModRM(3, Id3Bits(fuente), Id3Bits(destino)) };
            EmitirInstruccionCruda($"mov {NombreReg(destino)}, {NombreReg(fuente)}", bytes, comentario);
        }

        public void EmitirMovRegInmediato(RegistroX64 destino, long valor, string comentario)
        {
            if (valor >= int.MinValue && valor <= int.MaxValue)
            {
                byte rex = ConstruirRex(true, false, false, EsExtendido(destino));
                byte[] imm = BitConverter.GetBytes((int)valor);
                var bytes = new byte[] { rex, 0xC7, ModRM(3, 0, Id3Bits(destino)), imm[0], imm[1], imm[2], imm[3] };
                EmitirInstruccionCruda($"mov {NombreReg(destino)}, {valor}", bytes, comentario);
            }
            else
            {
                byte rex = ConstruirRex(true, false, false, EsExtendido(destino));
                byte[] imm = BitConverter.GetBytes(valor);
                var bytes = new byte[]
                {
                    rex, (byte)(0xB8 + Id3Bits(destino)),
                    imm[0], imm[1], imm[2], imm[3], imm[4], imm[5], imm[6], imm[7]
                };
                EmitirInstruccionCruda($"mov {NombreReg(destino)}, {valor}", bytes, comentario);
            }
        }

        public void EmitirMovRegDesdeDatoGlobal(RegistroX64 destino, string etiquetaDato, string comentario)
        {
            byte rex = ConstruirRex(true, EsExtendido(destino), false, false);
            var bytes = new byte[] { rex, 0x8B, ModRM(0, Id3Bits(destino), 5), 0, 0, 0, 0 };
            EmitirInstruccionCruda($"mov {NombreReg(destino)}, qword ptr [{etiquetaDato}]", bytes, comentario, "DATA", etiquetaDato, 3);
        }

        public void EmitirMovDatoGlobalDesdeReg(string etiquetaDato, RegistroX64 fuente, string comentario)
        {
            byte rex = ConstruirRex(true, EsExtendido(fuente), false, false);
            var bytes = new byte[] { rex, 0x89, ModRM(0, Id3Bits(fuente), 5), 0, 0, 0, 0 };
            EmitirInstruccionCruda($"mov qword ptr [{etiquetaDato}], {NombreReg(fuente)}", bytes, comentario, "DATA", etiquetaDato, 3);
        }

        public void EmitirLeaRegDesdeDatoGlobal(RegistroX64 destino, string etiquetaDato, string comentario)
        {
            byte rex = ConstruirRex(true, EsExtendido(destino), false, false);
            var bytes = new byte[] { rex, 0x8D, ModRM(0, Id3Bits(destino), 5), 0, 0, 0, 0 };
            EmitirInstruccionCruda($"lea {NombreReg(destino)}, [{etiquetaDato}]", bytes, comentario, "DATA", etiquetaDato, 3);
        }

        public void EmitirMovRegDesdePilaRbp(RegistroX64 destino, int desplazamientoNegativoRbp, string comentario)
        {
            byte rex = ConstruirRex(true, EsExtendido(destino), false, false);
            string signo = desplazamientoNegativoRbp < 0 ? $"- {Math.Abs(desplazamientoNegativoRbp)}" : $"+ {desplazamientoNegativoRbp}";
            if (desplazamientoNegativoRbp >= sbyte.MinValue && desplazamientoNegativoRbp <= sbyte.MaxValue)
            {
                var bytes = new byte[] { rex, 0x8B, ModRM(1, Id3Bits(destino), 5), unchecked((byte)(sbyte)desplazamientoNegativoRbp) };
                EmitirInstruccionCruda($"mov {NombreReg(destino)}, qword ptr [rbp {signo}]", bytes, comentario);
            }
            else
            {
                byte[] disp = BitConverter.GetBytes(desplazamientoNegativoRbp);
                var bytes = new byte[] { rex, 0x8B, ModRM(2, Id3Bits(destino), 5), disp[0], disp[1], disp[2], disp[3] };
                EmitirInstruccionCruda($"mov {NombreReg(destino)}, qword ptr [rbp {signo}]", bytes, comentario);
            }
        }

        public void EmitirMovPilaRbpDesdeReg(int desplazamientoNegativoRbp, RegistroX64 fuente, string comentario)
        {
            byte rex = ConstruirRex(true, EsExtendido(fuente), false, false);
            string signo = desplazamientoNegativoRbp < 0 ? $"- {Math.Abs(desplazamientoNegativoRbp)}" : $"+ {desplazamientoNegativoRbp}";
            if (desplazamientoNegativoRbp >= sbyte.MinValue && desplazamientoNegativoRbp <= sbyte.MaxValue)
            {
                var bytes = new byte[] { rex, 0x89, ModRM(1, Id3Bits(fuente), 5), unchecked((byte)(sbyte)desplazamientoNegativoRbp) };
                EmitirInstruccionCruda($"mov qword ptr [rbp {signo}], {NombreReg(fuente)}", bytes, comentario);
            }
            else
            {
                byte[] disp = BitConverter.GetBytes(desplazamientoNegativoRbp);
                var bytes = new byte[] { rex, 0x89, ModRM(2, Id3Bits(fuente), 5), disp[0], disp[1], disp[2], disp[3] };
                EmitirInstruccionCruda($"mov qword ptr [rbp {signo}], {NombreReg(fuente)}", bytes, comentario);
            }
        }

        public void EmitirMovPilaRspCero(byte offsetRsp, string comentario)
        {
            var bytes = new byte[] { 0x48, 0xC7, 0x44, 0x24, offsetRsp, 0, 0, 0, 0 };
            EmitirInstruccionCruda($"mov qword ptr [rsp + {offsetRsp}], 0", bytes, comentario);
        }

        public void EmitirOperacionAluRegReg(string mnemonico, RegistroX64 destino, RegistroX64 fuente, string comentario)
        {
            if (mnemonico == "imul")
            {
                byte rexImul = ConstruirRex(true, EsExtendido(destino), false, EsExtendido(fuente));
                var bytesImul = new byte[] { rexImul, 0x0F, 0xAF, ModRM(3, Id3Bits(destino), Id3Bits(fuente)) };
                EmitirInstruccionCruda($"imul {NombreReg(destino)}, {NombreReg(fuente)}", bytesImul, comentario);
                return;
            }

            byte opcode;
            switch (mnemonico)
            {
                case "add": opcode = 0x01; break;
                case "sub": opcode = 0x29; break;
                case "and": opcode = 0x21; break;
                case "or":  opcode = 0x09; break;
                case "xor": opcode = 0x31; break;
                case "cmp": opcode = 0x39; break;
                case "test": opcode = 0x85; break;
                default: throw new InvalidOperationException("Operación ALU no soportada: " + mnemonico);
            }

            byte rex = ConstruirRex(true, EsExtendido(fuente), false, EsExtendido(destino));
            var bytes = new byte[] { rex, opcode, ModRM(3, Id3Bits(fuente), Id3Bits(destino)) };
            EmitirInstruccionCruda($"{mnemonico} {NombreReg(destino)}, {NombreReg(fuente)}", bytes, comentario);
        }

        public void EmitirOperacionAluRegInmediato(string mnemonico, RegistroX64 destino, int valorInmediato, string comentario)
        {
            if (mnemonico == "imul")
            {
                byte rexImul = ConstruirRex(true, EsExtendido(destino), false, EsExtendido(destino));
                byte[] imm4 = BitConverter.GetBytes(valorInmediato);
                var bytesImul = new byte[] { rexImul, 0x69, ModRM(3, Id3Bits(destino), Id3Bits(destino)), imm4[0], imm4[1], imm4[2], imm4[3] };
                EmitirInstruccionCruda($"imul {NombreReg(destino)}, {valorInmediato}", bytesImul, comentario);
                return;
            }

            int subOp;
            switch (mnemonico)
            {
                case "add": subOp = 0; break;
                case "or":  subOp = 1; break;
                case "and": subOp = 4; break;
                case "sub": subOp = 5; break;
                case "xor": subOp = 6; break;
                case "cmp": subOp = 7; break;
                default: throw new InvalidOperationException("Operación ALU inmediata no soportada: " + mnemonico);
            }

            byte rex = ConstruirRex(true, false, false, EsExtendido(destino));
            if (valorInmediato >= sbyte.MinValue && valorInmediato <= sbyte.MaxValue)
            {
                var bytes = new byte[] { rex, 0x83, ModRM(3, subOp, Id3Bits(destino)), unchecked((byte)(sbyte)valorInmediato) };
                EmitirInstruccionCruda($"{mnemonico} {NombreReg(destino)}, {valorInmediato}", bytes, comentario);
            }
            else
            {
                byte[] imm4 = BitConverter.GetBytes(valorInmediato);
                var bytes = new byte[] { rex, 0x81, ModRM(3, subOp, Id3Bits(destino)), imm4[0], imm4[1], imm4[2], imm4[3] };
                EmitirInstruccionCruda($"{mnemonico} {NombreReg(destino)}, {valorInmediato}", bytes, comentario);
            }
        }

        public void EmitirUnariaReg(string mnemonico, RegistroX64 reg, string comentario)
        {
            byte rex = ConstruirRex(true, false, false, EsExtendido(reg));
            byte opcode;
            int subOp;
            switch (mnemonico)
            {
                case "neg":  opcode = 0xF7; subOp = 3; break;
                case "div":  opcode = 0xF7; subOp = 6; break;
                case "idiv": opcode = 0xF7; subOp = 7; break;
                case "inc":  opcode = 0xFF; subOp = 0; break;
                case "dec":  opcode = 0xFF; subOp = 1; break;
                default: throw new InvalidOperationException("Operación unaria no soportada: " + mnemonico);
            }
            var bytes = new byte[] { rex, opcode, ModRM(3, subOp, Id3Bits(reg)) };
            EmitirInstruccionCruda($"{mnemonico} {NombreReg(reg)}", bytes, comentario);
        }

        public void EmitirSetCcYExtender(string mnemonicoSetCc, RegistroX64 destino, string comentarioSet, string comentarioMovzx)
        {
            byte cc;
            switch (mnemonicoSetCc)
            {
                case "sete":  cc = 0x94; break;
                case "setne": cc = 0x95; break;
                case "setl":  cc = 0x9C; break;
                case "setge": cc = 0x9D; break;
                case "setle": cc = 0x9E; break;
                case "setg":  cc = 0x9F; break;
                case "setb":  cc = 0x92; break;
                case "setae": cc = 0x93; break;
                case "setbe": cc = 0x96; break;
                case "seta":  cc = 0x97; break;
                default: throw new InvalidOperationException("SetCC no soportado: " + mnemonicoSetCc);
            }

            bool requiereRexByte = EsExtendido(destino) || Id3Bits(destino) >= 4;
            byte[] bytesSet = requiereRexByte
                ? new byte[] { ConstruirRex(false, false, false, EsExtendido(destino)), 0x0F, cc, ModRM(3, 0, Id3Bits(destino)) }
                : new byte[] { 0x0F, cc, ModRM(3, 0, Id3Bits(destino)) };

            EmitirInstruccionCruda($"{mnemonicoSetCc} {NombreRegByteBajo(destino)}", bytesSet, comentarioSet);

            byte rexMovzx = ConstruirRex(true, EsExtendido(destino), false, EsExtendido(destino));
            var bytesMovzx = new byte[] { rexMovzx, 0x0F, 0xB6, ModRM(3, Id3Bits(destino), Id3Bits(destino)) };
            EmitirInstruccionCruda($"movzx {NombreReg(destino)}, {NombreRegByteBajo(destino)}", bytesMovzx, comentarioMovzx);
        }

        // Instrucciones de byte para las rutinas auxiliares de consola
        public void EmitirMovBytePtrRegInmediato(RegistroX64 regPuntero, byte valorByte, string comentario)
        {
            // Asegurar uso con registros que no requieren SIB/disp8 en Mod=0 (ej. R8, R10, R11, RSI, RDI, RBX)
            byte[] bytes = EsExtendido(regPuntero)
                ? new byte[] { 0x41, 0xC6, ModRM(0, 0, Id3Bits(regPuntero)), valorByte }
                : new byte[] { 0xC6, ModRM(0, 0, Id3Bits(regPuntero)), valorByte };
            EmitirInstruccionCruda($"mov byte ptr [{NombreReg(regPuntero)}], {valorByte}", bytes, comentario);
        }

        public void EmitirMovBytePtrRegDesdeDl(RegistroX64 regPuntero, string comentario)
        {
            byte[] bytes = EsExtendido(regPuntero)
                ? new byte[] { 0x41, 0x88, ModRM(0, 2, Id3Bits(regPuntero)) }
                : new byte[] { 0x88, ModRM(0, 2, Id3Bits(regPuntero)) };
            EmitirInstruccionCruda($"mov byte ptr [{NombreReg(regPuntero)}], dl", bytes, comentario);
        }

        public void EmitirAddDlInmediato(byte valor, string comentario)
        {
            EmitirInstruccionCruda($"add dl, {valor}", new byte[] { 0x80, 0xC2, valor }, comentario);
        }

        public void EmitirMovzxRegDesdeBytePtrReg(RegistroX64 destino, RegistroX64 regPuntero, string comentario)
        {
            byte rex = ConstruirRex(true, EsExtendido(destino), false, EsExtendido(regPuntero));
            var bytes = new byte[] { rex, 0x0F, 0xB6, ModRM(0, Id3Bits(destino), Id3Bits(regPuntero)) };
            EmitirInstruccionCruda($"movzx {NombreReg(destino)}, byte ptr [{NombreReg(regPuntero)}]", bytes, comentario);
        }

        public void EmitirCmpBytePtrRegInmediato(RegistroX64 regPuntero, byte valor, string comentario)
        {
            byte[] bytes = EsExtendido(regPuntero)
                ? new byte[] { 0x41, 0x80, ModRM(0, 7, Id3Bits(regPuntero)), valor }
                : new byte[] { 0x80, ModRM(0, 7, Id3Bits(regPuntero)), valor };
            EmitirInstruccionCruda($"cmp byte ptr [{NombreReg(regPuntero)}], {valor}", bytes, comentario);
        }

        // Saltos y llamadas
        public void EmitirSaltoIncondicional(string etiquetaDestino, string comentario)
        {
            EmitirInstruccionCruda($"jmp {etiquetaDestino}", new byte[] { 0xE9, 0, 0, 0, 0 }, comentario, "ETIQUETA", etiquetaDestino, 1);
        }

        public void EmitirSaltoCondicional(string mnemonicoSalto, string etiquetaDestino, string comentario)
        {
            byte cc;
            switch (mnemonicoSalto)
            {
                case "je":
                case "jz":  cc = 0x84; break;
                case "jne":
                case "jnz": cc = 0x85; break;
                case "jl":  cc = 0x8C; break;
                case "jge": cc = 0x8D; break;
                case "jle": cc = 0x8E; break;
                case "jg":  cc = 0x8F; break;
                case "jns": cc = 0x89; break;
                case "jb":  cc = 0x82; break;
                case "jae": cc = 0x83; break;
                case "ja":  cc = 0x87; break;
                default: throw new InvalidOperationException("Salto condicional no soportado: " + mnemonicoSalto);
            }
            EmitirInstruccionCruda($"{mnemonicoSalto} {etiquetaDestino}", new byte[] { 0x0F, cc, 0, 0, 0, 0 }, comentario, "ETIQUETA", etiquetaDestino, 2);
        }

        public void EmitirLlamadaProcedimiento(string etiquetaProc, string comentario)
        {
            EmitirInstruccionCruda($"call {etiquetaProc}", new byte[] { 0xE8, 0, 0, 0, 0 }, comentario, "ETIQUETA", etiquetaProc, 1);
        }

        public void EmitirLlamadaApiWindows(string nombreApiKernel32, string comentario)
        {
            EmitirInstruccionCruda($"call {nombreApiKernel32}", new byte[] { 0xFF, 0x15, 0, 0, 0, 0 }, comentario, "IAT", nombreApiKernel32, 2);
        }

        // Instrucciones SSE2 de punto flotante (64 bits: XMM0, XMM1)
        public void EmitirMovsdDesdeDatoGlobal(RegistroFlotanteX64 xmm, string etiquetaDato, string comentario)
        {
            var bytes = new byte[] { 0xF2, 0x0F, 0x10, ModRM(0, (int)xmm, 5), 0, 0, 0, 0 };
            EmitirInstruccionCruda($"movsd {xmm.ToString().ToLowerInvariant()}, qword ptr [{etiquetaDato}]", bytes, comentario, "DATA", etiquetaDato, 4);
        }

        public void EmitirMovsdADatoGlobal(string etiquetaDato, RegistroFlotanteX64 xmm, string comentario)
        {
            var bytes = new byte[] { 0xF2, 0x0F, 0x11, ModRM(0, (int)xmm, 5), 0, 0, 0, 0 };
            EmitirInstruccionCruda($"movsd qword ptr [{etiquetaDato}], {xmm.ToString().ToLowerInvariant()}", bytes, comentario, "DATA", etiquetaDato, 4);
        }

        public void EmitirMovqRegDesdeXmm(RegistroX64 destino, RegistroFlotanteX64 fuenteXmm, string comentario)
        {
            byte rex = ConstruirRex(true, false, false, EsExtendido(destino));
            var bytes = new byte[] { 0x66, rex, 0x0F, 0x7E, ModRM(3, (int)fuenteXmm, Id3Bits(destino)) };
            EmitirInstruccionCruda($"movq {NombreReg(destino)}, {fuenteXmm.ToString().ToLowerInvariant()}", bytes, comentario);
        }

        public void EmitirMovqXmmDesdeReg(RegistroFlotanteX64 destinoXmm, RegistroX64 fuente, string comentario)
        {
            byte rex = ConstruirRex(true, false, false, EsExtendido(fuente));
            var bytes = new byte[] { 0x66, rex, 0x0F, 0x6E, ModRM(3, (int)destinoXmm, Id3Bits(fuente)) };
            EmitirInstruccionCruda($"movq {destinoXmm.ToString().ToLowerInvariant()}, {NombreReg(fuente)}", bytes, comentario);
        }

        public void EmitirCvtsi2sd(RegistroFlotanteX64 destinoXmm, RegistroX64 fuenteEntera, string comentario)
        {
            byte rex = ConstruirRex(true, false, false, EsExtendido(fuenteEntera));
            var bytes = new byte[] { 0xF2, rex, 0x0F, 0x2A, ModRM(3, (int)destinoXmm, Id3Bits(fuenteEntera)) };
            EmitirInstruccionCruda($"cvtsi2sd {destinoXmm.ToString().ToLowerInvariant()}, {NombreReg(fuenteEntera)}", bytes, comentario);
        }

        public void EmitirCvttsd2si(RegistroX64 destinoEntero, RegistroFlotanteX64 fuenteXmm, string comentario)
        {
            byte rex = ConstruirRex(true, EsExtendido(destinoEntero), false, false);
            var bytes = new byte[] { 0xF2, rex, 0x0F, 0x2C, ModRM(3, Id3Bits(destinoEntero), (int)fuenteXmm) };
            EmitirInstruccionCruda($"cvttsd2si {NombreReg(destinoEntero)}, {fuenteXmm.ToString().ToLowerInvariant()}", bytes, comentario);
        }

        public void EmitirOperacionSse2(string mnemonico, RegistroFlotanteX64 destino, RegistroFlotanteX64 fuente, string comentario)
        {
            byte opcode;
            switch (mnemonico)
            {
                case "addsd": opcode = 0x58; break;
                case "mulsd": opcode = 0x59; break;
                case "subsd": opcode = 0x5C; break;
                case "divsd": opcode = 0x5E; break;
                default: throw new InvalidOperationException("SSE2 no soportado: " + mnemonico);
            }
            var bytes = new byte[] { 0xF2, 0x0F, opcode, ModRM(3, (int)destino, (int)fuente) };
            EmitirInstruccionCruda($"{mnemonico} {destino.ToString().ToLowerInvariant()}, {fuente.ToString().ToLowerInvariant()}", bytes, comentario);
        }

        public void EmitirUcomisd(RegistroFlotanteX64 izq, RegistroFlotanteX64 der, string comentario)
        {
            var bytes = new byte[] { 0x66, 0x0F, 0x2E, ModRM(3, (int)izq, (int)der) };
            EmitirInstruccionCruda($"ucomisd {izq.ToString().ToLowerInvariant()}, {der.ToString().ToLowerInvariant()}", bytes, comentario);
        }

        // =====================================================================
        // CONSTRUCCION FINAL DEL EJECUTABLE NATIVO PE32+ (WINDOWS 11 64 BITS)
        // =====================================================================
        public byte[] ConstruirEjecutablePE64(out List<SegmentoMemoriaX64> segmentosMemoria)
        {
            // 1. Calcular layout de la seccion .text
            int tamanoUsadoTexto = _bytesSeccionTexto.Count;
            uint tamanoVirtualTexto = AlinearA((uint)Math.Max(1, tamanoUsadoTexto), AlineacionSeccionMemoria);
            uint tamanoArchivoTexto = AlinearA((uint)Math.Max(1, tamanoUsadoTexto), AlineacionSeccionArchivo);

            // 2. Construir seccion .rdata (Tabla de Importacion kernel32.dll + IAT)
            uint rvaSeccionRdata = RvaSeccionTexto + tamanoVirtualTexto;
            Dictionary<string, uint> mapaRvaIat;
            uint rvaDirectorioImportacion;
            uint tamanoDirectorioImportacion;
            uint rvaIat;
            uint tamanoIat;
            byte[] bytesSeccionRdataUsados = ConstruirSeccionRdataImportaciones(
                rvaSeccionRdata,
                out mapaRvaIat,
                out rvaDirectorioImportacion,
                out tamanoDirectorioImportacion,
                out rvaIat,
                out tamanoIat);

            uint tamanoVirtualRdata = AlinearA((uint)bytesSeccionRdataUsados.Length, AlineacionSeccionMemoria);
            uint tamanoArchivoRdata = AlinearA((uint)bytesSeccionRdataUsados.Length, AlineacionSeccionArchivo);

            // 3. Construir seccion .data y asignar direcciones virtuales exactas a cada variable/cadena
            uint rvaSeccionData = rvaSeccionRdata + tamanoVirtualRdata;
            var listaBytesData = new List<byte>();
            foreach (var entrada in _entradasDatos)
            {
                int alineacion = Math.Max(1, entrada.AlineacionBytes);
                while (listaBytesData.Count % alineacion != 0)
                {
                    listaBytesData.Add(0);
                }
                entrada.DesplazamientoEnData = listaBytesData.Count;
                entrada.DireccionVirtual = DireccionBaseImagen + rvaSeccionData + (ulong)entrada.DesplazamientoEnData;
                listaBytesData.AddRange(entrada.BytesIniciales);
            }
            if (listaBytesData.Count == 0) listaBytesData.Add(0);

            int tamanoUsadoData = listaBytesData.Count;
            uint tamanoVirtualData = AlinearA((uint)tamanoUsadoData, AlineacionSeccionMemoria);
            uint tamanoArchivoData = AlinearA((uint)tamanoUsadoData, AlineacionSeccionArchivo);

            // 4. SEGUNDA PASADA: Resolver todos los saltos, llamadas, referencias a .data y llamadas a API IAT
            foreach (var parche in _parchesPendientes)
            {
                long rvaDestino;
                if (parche.TipoDestino == "ETIQUETA")
                {
                    if (!_mapaEtiquetasCodigo.TryGetValue(parche.NombreDestino, out int offsetEtq))
                        throw new InvalidOperationException($"Etiqueta no encontrada durante el ensamblado: {parche.NombreDestino}");
                    rvaDestino = RvaSeccionTexto + offsetEtq;
                }
                else if (parche.TipoDestino == "DATA")
                {
                    if (!_mapaDatosPorEtiqueta.TryGetValue(parche.NombreDestino, out var entradaDato))
                        throw new InvalidOperationException($"Dato no encontrado en .data: {parche.NombreDestino}");
                    rvaDestino = rvaSeccionData + entradaDato.DesplazamientoEnData;
                }
                else if (parche.TipoDestino == "IAT")
                {
                    if (!mapaRvaIat.TryGetValue(parche.NombreDestino, out uint rvaEntradaIat))
                        throw new InvalidOperationException($"API no encontrada en IAT: {parche.NombreDestino}");
                    rvaDestino = rvaEntradaIat;
                }
                else
                {
                    throw new InvalidOperationException("Tipo de parche desconocido: " + parche.TipoDestino);
                }

                long rvaSiguienteInstruccion = RvaSeccionTexto + parche.PosicionSiguienteInstruccion;
                int desplazamientoRelativo = checked((int)(rvaDestino - rvaSiguienteInstruccion));
                byte[] bytesDisp = BitConverter.GetBytes(desplazamientoRelativo);

                // Parchar en el buffer maestro de .text
                for (int i = 0; i < 4; i++)
                {
                    _bytesSeccionTexto[parche.PosicionEnBufferTexto + i] = bytesDisp[i];
                }
                // Reflejar los bytes finales exactos en la tabla de Lenguaje Maquina
                var instr = _listaInstrucciones[parche.IndiceInstruccionLista];
                for (int i = 0; i < 4; i++)
                {
                    instr.BytesMaquina[parche.OffsetDentroInstruccion + i] = bytesDisp[i];
                }
            }

            // 5. Ensamblar encabezados PE32+ (DOS + PE + COFF + Optional64 + 3 Section Headers)
            uint tamanoEncabezadosArchivo = AlineacionSeccionArchivo; // 0x200 (512 bytes)
            uint offsetArchivoTexto = tamanoEncabezadosArchivo;
            uint offsetArchivoRdata = offsetArchivoTexto + tamanoArchivoTexto;
            uint offsetArchivoData = offsetArchivoRdata + tamanoArchivoRdata;
            uint tamanoTotalImagen = rvaSeccionData + tamanoVirtualData;

            uint rvaPuntoEntrada = RvaSeccionTexto + (uint)(_mapaEtiquetasCodigo.TryGetValue("main", out int offMain) ? offMain : 0);

            using (var ms = new MemoryStream())
            using (var bw = new BinaryWriter(ms))
            {
                // --- DOS HEADER (0x00 .. 0x3F) ---
                bw.Write((ushort)0x5A4D); // "MZ"
                for (int i = 0; i < 29; i++) bw.Write((ushort)0);
                bw.Write((uint)0x80);     // e_lfanew -> inicio del encabezado PE en 0x80

                // Relleno DOS Stub hasta 0x80
                while (ms.Position < 0x80) bw.Write((byte)0);

                // --- PE SIGNATURE (0x80) ---
                bw.Write((uint)0x00004550); // "PE\0\0"

                // --- COFF FILE HEADER (20 bytes) ---
                bw.Write((ushort)0x8664); // Machine = AMD64 (x86-64)
                bw.Write((ushort)3);      // NumberOfSections (.text, .rdata, .data)
                bw.Write((uint)0);        // TimeDateStamp
                bw.Write((uint)0);        // PointerToSymbolTable
                bw.Write((uint)0);        // NumberOfSymbols
                bw.Write((ushort)0x00F0); // SizeOfOptionalHeader (240 bytes para PE32+)
                bw.Write((ushort)0x0022); // Characteristics: EXECUTABLE_IMAGE | LARGE_ADDRESS_AWARE

                // --- OPTIONAL HEADER PE32+ (240 bytes) ---
                bw.Write((ushort)0x020B); // Magic = PE32+ (64 bits)
                bw.Write((byte)14);       // MajorLinkerVersion
                bw.Write((byte)0);        // MinorLinkerVersion
                bw.Write(tamanoArchivoTexto); // SizeOfCode
                bw.Write(tamanoArchivoRdata + tamanoArchivoData); // SizeOfInitializedData
                bw.Write((uint)0);        // SizeOfUninitializedData
                bw.Write(rvaPuntoEntrada);// AddressOfEntryPoint (main)
                bw.Write(RvaSeccionTexto);// BaseOfCode
                bw.Write(DireccionBaseImagen); // ImageBase (0x0000000140000000)
                bw.Write(AlineacionSeccionMemoria); // SectionAlignment (0x1000)
                bw.Write(AlineacionSeccionArchivo); // FileAlignment (0x200)
                bw.Write((ushort)6);      // MajorOperatingSystemVersion (Windows Vista/7/10/11)
                bw.Write((ushort)0);      // MinorOperatingSystemVersion
                bw.Write((ushort)0);      // MajorImageVersion
                bw.Write((ushort)0);      // MinorImageVersion
                bw.Write((ushort)6);      // MajorSubsystemVersion
                bw.Write((ushort)0);      // MinorSubsystemVersion
                bw.Write((uint)0);        // Win32VersionValue
                bw.Write(tamanoTotalImagen); // SizeOfImage
                bw.Write(tamanoEncabezadosArchivo); // SizeOfHeaders
                bw.Write((uint)0);        // CheckSum
                bw.Write((ushort)3);      // Subsystem = IMAGE_SUBSYSTEM_WINDOWS_CUI (Consola)
                bw.Write((ushort)0x8160); // DllCharacteristics: HIGH_ENTROPY_VA | DYNAMIC_BASE | NX_COMPAT | TERMINAL_SERVER_AWARE
                bw.Write((ulong)0x100000);// SizeOfStackReserve (1 MB)
                bw.Write((ulong)0x1000);  // SizeOfStackCommit (4 KB)
                bw.Write((ulong)0x100000);// SizeOfHeapReserve (1 MB)
                bw.Write((ulong)0x1000);  // SizeOfHeapCommit (4 KB)
                bw.Write((uint)0);        // LoaderFlags
                bw.Write((uint)16);       // NumberOfRvaAndSizes

                // --- 16 DATA DIRECTORIES (128 bytes) ---
                for (int dir = 0; dir < 16; dir++)
                {
                    if (dir == 1) // Import Table
                    {
                        bw.Write(rvaDirectorioImportacion);
                        bw.Write(tamanoDirectorioImportacion);
                    }
                    else if (dir == 12) // IAT
                    {
                        bw.Write(rvaIat);
                        bw.Write(tamanoIat);
                    }
                    else
                    {
                        bw.Write((uint)0);
                        bw.Write((uint)0);
                    }
                }

                // --- SECTION HEADERS (3 x 40 bytes = 120 bytes) ---
                EscribirEncabezadoSeccion(bw, ".text", (uint)tamanoUsadoTexto, RvaSeccionTexto, tamanoArchivoTexto, offsetArchivoTexto, 0x60000020);
                EscribirEncabezadoSeccion(bw, ".rdata", (uint)bytesSeccionRdataUsados.Length, rvaSeccionRdata, tamanoArchivoRdata, offsetArchivoRdata, 0x40000040);
                EscribirEncabezadoSeccion(bw, ".data", (uint)tamanoUsadoData, rvaSeccionData, tamanoArchivoData, offsetArchivoData, 0xC0000040);

                // Rellenar encabezados hasta 0x200
                while (ms.Position < offsetArchivoTexto) bw.Write((byte)0);

                // --- CONTENIDO DE .text ---
                bw.Write(_bytesSeccionTexto.ToArray());
                while (ms.Position < offsetArchivoRdata) bw.Write((byte)0);

                // --- CONTENIDO DE .rdata ---
                bw.Write(bytesSeccionRdataUsados);
                while (ms.Position < offsetArchivoData) bw.Write((byte)0);

                // --- CONTENIDO DE .data ---
                bw.Write(listaBytesData.ToArray());
                while (ms.Position < offsetArchivoData + tamanoArchivoData) bw.Write((byte)0);

                // 6. Reporte de Segmentos de Memoria para la pestaña de Administracion de Memoria
                segmentosMemoria = new List<SegmentoMemoriaX64>
                {
                    new SegmentoMemoriaX64
                    {
                        NombreSegmento = "Encabezados PE32+",
                        DireccionInicioHex = $"0x{DireccionBaseImagen:X16}",
                        DireccionFinHex = $"0x{(DireccionBaseImagen + RvaSeccionTexto - 1):X16}",
                        TamanoUsadoBytes = (int)tamanoEncabezadosArchivo,
                        TamanoReservadoBytes = (int)AlineacionSeccionMemoria,
                        Permisos = "R (Solo lectura)",
                        Proposito = "Encabezado MZ, firma PE64, ImageBase, punto de entrada (main) y tabla de secciones"
                    },
                    new SegmentoMemoriaX64
                    {
                        NombreSegmento = ".text (Codigo)",
                        DireccionInicioHex = $"0x{(DireccionBaseImagen + RvaSeccionTexto):X16}",
                        DireccionFinHex = $"0x{(DireccionBaseImagen + RvaSeccionTexto + tamanoVirtualTexto - 1):X16}",
                        TamanoUsadoBytes = tamanoUsadoTexto,
                        TamanoReservadoBytes = (int)tamanoVirtualTexto,
                        Permisos = "R-X (Lectura y Ejecucion)",
                        Proposito = "Instrucciones en Lenguaje Maquina x86-64 de main, funciones ACTIV y rutinas de consola"
                    },
                    new SegmentoMemoriaX64
                    {
                        NombreSegmento = ".rdata (Importaciones)",
                        DireccionInicioHex = $"0x{(DireccionBaseImagen + rvaSeccionRdata):X16}",
                        DireccionFinHex = $"0x{(DireccionBaseImagen + rvaSeccionRdata + tamanoVirtualRdata - 1):X16}",
                        TamanoUsadoBytes = bytesSeccionRdataUsados.Length,
                        TamanoReservadoBytes = (int)tamanoVirtualRdata,
                        Permisos = "R-- (Solo lectura)",
                        Proposito = "Import Address Table (IAT) enlazada dinamicamente a kernel32.dll (ExitProcess, GetStdHandle, WriteFile, ReadFile)"
                    },
                    new SegmentoMemoriaX64
                    {
                        NombreSegmento = ".data (Datos Globales)",
                        DireccionInicioHex = $"0x{(DireccionBaseImagen + rvaSeccionData):X16}",
                        DireccionFinHex = $"0x{(DireccionBaseImagen + rvaSeccionData + tamanoVirtualData - 1):X16}",
                        TamanoUsadoBytes = tamanoUsadoData,
                        TamanoReservadoBytes = (int)tamanoVirtualData,
                        Permisos = "RW- (Lectura y Escritura)",
                        Proposito = "Variables globales de 64 bits, constantes flotantes, literales de cadena y buffers de E/S"
                    },
                    new SegmentoMemoriaX64
                    {
                        NombreSegmento = "Stack (Pila / Marcos)",
                        DireccionInicioHex = "Dinamica (RSP / RBP)",
                        DireccionFinHex = "Crece hacia abajo (1 MB)",
                        TamanoUsadoBytes = 4096,
                        TamanoReservadoBytes = 1048576,
                        Permisos = "RW- (Lectura y Escritura)",
                        Proposito = "Marcos de pila (Stack Frames [rbp - offset]), direcciones de retorno, Shadow Space (32 B) y alineacion a 16 B"
                    }
                };

                return ms.ToArray();
            }
        }

        private static byte[] ConstruirSeccionRdataImportaciones(
            uint rvaBaseRdata,
            out Dictionary<string, uint> mapaRvaIat,
            out uint rvaDirectorioImportacion,
            out uint tamanoDirectorioImportacion,
            out uint rvaIat,
            out uint tamanoIat)
        {
            // Layout limpio dentro de .rdata:
            // [0x00] IAT: (N + 1) * 8 bytes (punteros de 64 bits que Windows rellena al cargar el .exe)
            // [offIdt] Import Directory Table: 2 * 20 = 40 bytes (1 entrada para kernel32.dll + 1 nula)
            // [offIlt] Import Lookup Table: (N + 1) * 8 bytes
            // [offDll] "kernel32.dll\0"
            // [offHints] Hint/Name para cada funcion (2 bytes hint + nombre ASCII + \0, alineado a 2 bytes)

            int cantidadFunciones = FuncionesImportadasKernel32.Length;
            int bytesTablaPunteros = (cantidadFunciones + 1) * 8;

            int offsetIat = 0;
            int offsetIdt = offsetIat + bytesTablaPunteros;
            int offsetIlt = offsetIdt + 40;
            int offsetNombreDll = offsetIlt + bytesTablaPunteros;

            byte[] bytesNombreDll = Encoding.ASCII.GetBytes("kernel32.dll\0");
            int offsetHints = offsetNombreDll + bytesNombreDll.Length;
            if (offsetHints % 2 != 0) offsetHints++;

            var offsetsHintPorFuncion = new int[cantidadFunciones];
            var bloqueHints = new List<byte>();
            for (int i = 0; i < cantidadFunciones; i++)
            {
                if ((offsetHints + bloqueHints.Count) % 2 != 0) bloqueHints.Add(0);
                offsetsHintPorFuncion[i] = offsetHints + bloqueHints.Count;
                bloqueHints.Add(0); // Hint low
                bloqueHints.Add(0); // Hint high
                bloqueHints.AddRange(Encoding.ASCII.GetBytes(FuncionesImportadasKernel32[i]));
                bloqueHints.Add(0);
            }

            int tamanoTotal = offsetHints + bloqueHints.Count;
            byte[] buffer = new byte[tamanoTotal];
            mapaRvaIat = new Dictionary<string, uint>(StringComparer.Ordinal);

            // Rellenar IAT e ILT con RVAs hacia los Hint/Name
            for (int i = 0; i < cantidadFunciones; i++)
            {
                ulong rvaHint = rvaBaseRdata + (uint)offsetsHintPorFuncion[i];
                Array.Copy(BitConverter.GetBytes(rvaHint), 0, buffer, offsetIat + i * 8, 8);
                Array.Copy(BitConverter.GetBytes(rvaHint), 0, buffer, offsetIlt + i * 8, 8);
                mapaRvaIat[FuncionesImportadasKernel32[i]] = rvaBaseRdata + (uint)(offsetIat + i * 8);
            }

            // Rellenar Import Directory Entry para kernel32.dll (20 bytes)
            Array.Copy(BitConverter.GetBytes(rvaBaseRdata + (uint)offsetIlt), 0, buffer, offsetIdt + 0, 4);      // OriginalFirstThunk (ILT)
            Array.Copy(BitConverter.GetBytes((uint)0), 0, buffer, offsetIdt + 4, 4);                              // TimeDateStamp
            Array.Copy(BitConverter.GetBytes((uint)0), 0, buffer, offsetIdt + 8, 4);                              // ForwarderChain
            Array.Copy(BitConverter.GetBytes(rvaBaseRdata + (uint)offsetNombreDll), 0, buffer, offsetIdt + 12, 4);// Name RVA
            Array.Copy(BitConverter.GetBytes(rvaBaseRdata + (uint)offsetIat), 0, buffer, offsetIdt + 16, 4);      // FirstThunk (IAT)

            // Nombre de kernel32.dll y bloque Hint/Name
            Array.Copy(bytesNombreDll, 0, buffer, offsetNombreDll, bytesNombreDll.Length);
            Array.Copy(bloqueHints.ToArray(), 0, buffer, offsetHints, bloqueHints.Count);

            rvaIat = rvaBaseRdata + (uint)offsetIat;
            tamanoIat = (uint)bytesTablaPunteros;
            rvaDirectorioImportacion = rvaBaseRdata + (uint)offsetIdt;
            tamanoDirectorioImportacion = 40;
            return buffer;
        }

        private static void EscribirEncabezadoSeccion(BinaryWriter bw, string nombre, uint virtualSize, uint virtualAddress, uint sizeOfRawData, uint pointerToRawData, uint characteristics)
        {
            byte[] nombreBytes = new byte[8];
            byte[] ascii = Encoding.ASCII.GetBytes(nombre);
            Array.Copy(ascii, nombreBytes, Math.Min(8, ascii.Length));
            bw.Write(nombreBytes);
            bw.Write(virtualSize);
            bw.Write(virtualAddress);
            bw.Write(sizeOfRawData);
            bw.Write(pointerToRawData);
            bw.Write((uint)0); // PointerToRelocations
            bw.Write((uint)0); // PointerToLinenumbers
            bw.Write((ushort)0); // NumberOfRelocations
            bw.Write((ushort)0); // NumberOfLinenumbers
            bw.Write(characteristics);
        }

        private static uint AlinearA(uint valor, uint alineacion)
        {
            return (valor + alineacion - 1) / alineacion * alineacion;
        }

        private static string NormalizarTextoAsciiConsola(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "";
            var sb = new StringBuilder(texto.Length);
            foreach (char ch in texto)
            {
                switch (ch)
                {
                    case 'á': sb.Append('a'); break;
                    case 'é': sb.Append('e'); break;
                    case 'í': sb.Append('i'); break;
                    case 'ó': sb.Append('o'); break;
                    case 'ú': sb.Append('u'); break;
                    case 'Á': sb.Append('A'); break;
                    case 'É': sb.Append('E'); break;
                    case 'Í': sb.Append('I'); break;
                    case 'Ó': sb.Append('O'); break;
                    case 'Ú': sb.Append('U'); break;
                    case 'ñ': sb.Append('n'); break;
                    case 'Ñ': sb.Append('N'); break;
                    case 'ü': sb.Append('u'); break;
                    case 'Ü': sb.Append('U'); break;
                    default:
                        sb.Append(ch >= 32 && ch <= 126 ? ch : ' ');
                        break;
                }
            }
            return sb.ToString();
        }
    }
}
