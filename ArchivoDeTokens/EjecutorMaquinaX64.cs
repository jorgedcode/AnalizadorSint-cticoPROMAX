using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace ArchivoDeTokens
{
    /// <summary>
    /// Resultado de ejecutar el codigo maquina x86-64 en el ejecutor gestionado de respaldo
    /// (se usa automaticamente si Windows 11 Smart App Control bloquea el .exe sin firma en disco).
    /// </summary>
    public class ResultadoEjecucionX64
    {
        public string SalidaConsola { get; set; } = "";
        public int CodigoSalida { get; set; }
        public long InstruccionesEjecutadas { get; set; }
        public Dictionary<string, long> RegistrosFinales { get; set; } = new Dictionary<string, long>();
    }

    /// <summary>
    /// Ejecutor gestionado en C# puro (sin codigo inseguro) que interpreta directamente
    /// las instrucciones x86-64 generadas por EnsambladorPE64 junto con su seccion .data,
    /// sus 16 registros de 64 bits, sus registros SSE2 (XMM0/XMM1), su pila real (RSP/RBP)
    /// y las 4 llamadas de kernel32.dll (GetStdHandle, WriteFile, ReadFile, ExitProcess).
    /// </summary>
    public class EjecutorMaquinaX64
    {
        private const ulong BaseDireccionDatos = 0x0000000140003000UL;
        private const ulong BaseDireccionPila  = 0x000000007FF00000UL;
        private const int TamanoPilaBytes = 65536; // 64 KB
        private const int LimiteInstruccionesSeguridad = 500000;

        private readonly Dictionary<string, ulong> _registrosGenerales = new Dictionary<string, ulong>(StringComparer.OrdinalIgnoreCase);
        private readonly double[] _registrosXmm = new double[2];
        private readonly byte[] _memoriaPila = new byte[TamanoPilaBytes];
        private byte[] _memoriaDatos;
        private readonly Dictionary<string, ulong> _mapaEtiquetaDatosADireccion = new Dictionary<string, ulong>(StringComparer.Ordinal);
        private readonly Dictionary<string, int> _mapaEtiquetaCodigoAIndice = new Dictionary<string, int>(StringComparer.Ordinal);

        // Banderas del procesador x86-64 (RFLAGS)
        private bool _banderaCeroZF;
        private bool _banderaSignoSF;
        private bool _banderaDesbordamientoOF;
        private bool _banderaAcarreoCF;

        public ResultadoEjecucionX64 Ejecutar(
            IReadOnlyList<InstruccionMaquinaX64> instrucciones,
            IReadOnlyList<EntradaSeccionDatos> entradasDatos,
            Func<string, string> proveedorEntradaTeclado = null)
        {
            var resultado = new ResultadoEjecucionX64();
            if (instrucciones == null || instrucciones.Count == 0) return resultado;

            InicializarRegistros();
            InicializarMemoriaDatos(entradasDatos);
            IndexarEtiquetasCodigo(instrucciones);

            // Direccion de retorno centinela para main
            EmpujarPila64(0xFFFFFFFFFFFFFFFFUL);

            var salidaConsola = new StringBuilder();
            int indiceActual = _mapaEtiquetaCodigoAIndice.TryGetValue("main", out int inicioMain) ? inicioMain : 0;
            long contadorInstrucciones = 0;
            bool terminoPorExitProcess = false;

            while (indiceActual >= 0 && indiceActual < instrucciones.Count)
            {
                contadorInstrucciones++;
                if (contadorInstrucciones > LimiteInstruccionesSeguridad)
                {
                    salidaConsola.AppendLine("\r\n[ADVERTENCIA: Se alcanzo el limite de 500,000 instrucciones (posible ciclo infinito).]");
                    resultado.CodigoSalida = -1;
                    break;
                }

                string textoInst = (instrucciones[indiceActual].InstruccionEnsamblador ?? "").Trim();
                int siguienteIndice = indiceActual + 1;

                if (!EjecutarInstruccion(textoInst, ref siguienteIndice, salidaConsola, proveedorEntradaTeclado, ref terminoPorExitProcess, resultado))
                {
                    break;
                }

                if (terminoPorExitProcess) break;
                indiceActual = siguienteIndice;
            }

            resultado.SalidaConsola = salidaConsola.ToString();
            resultado.InstruccionesEjecutadas = contadorInstrucciones;
            foreach (var nombre in new[] { "rax", "rbx", "rcx", "rdx", "r8", "r9", "rsp", "rbp" })
            {
                resultado.RegistrosFinales[nombre.ToUpperInvariant()] = unchecked((long)_registrosGenerales[nombre]);
            }
            return resultado;
        }

        private void InicializarRegistros()
        {
            string[] nombres = { "rax", "rbx", "rcx", "rdx", "rsi", "rdi", "rsp", "rbp", "r8", "r9", "r10", "r11", "r12", "r13", "r14", "r15" };
            foreach (var n in nombres) _registrosGenerales[n] = 0;
            // RSP inicia alineado a 16 bytes cerca del tope de la pila
            _registrosGenerales["rsp"] = BaseDireccionPila + (ulong)(TamanoPilaBytes - 64);
            _registrosGenerales["rbp"] = _registrosGenerales["rsp"];
            _registrosXmm[0] = 0.0;
            _registrosXmm[1] = 0.0;
        }

        private void InicializarMemoriaDatos(IReadOnlyList<EntradaSeccionDatos> entradasDatos)
        {
            var buffer = new List<byte>();
            _mapaEtiquetaDatosADireccion.Clear();

            if (entradasDatos != null)
            {
                foreach (var entrada in entradasDatos)
                {
                    int alineacion = Math.Max(1, entrada.AlineacionBytes);
                    while (buffer.Count % alineacion != 0) buffer.Add(0);
                    ulong dir = BaseDireccionDatos + (ulong)buffer.Count;
                    _mapaEtiquetaDatosADireccion[entrada.EtiquetaSimbolica] = dir;
                    buffer.AddRange(entrada.BytesIniciales);
                }
            }
            if (buffer.Count == 0) buffer.Add(0);
            _memoriaDatos = buffer.ToArray();
        }

        private void IndexarEtiquetasCodigo(IReadOnlyList<InstruccionMaquinaX64> instrucciones)
        {
            _mapaEtiquetaCodigoAIndice.Clear();
            for (int i = 0; i < instrucciones.Count; i++)
            {
                string etq = instrucciones[i].Etiqueta;
                if (string.IsNullOrWhiteSpace(etq)) continue;
                foreach (var parte in etq.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string limpia = parte.TrimEnd(':');
                    if (!_mapaEtiquetaCodigoAIndice.ContainsKey(limpia))
                    {
                        _mapaEtiquetaCodigoAIndice[limpia] = i;
                    }
                }
            }
        }

        private bool EjecutarInstruccion(
            string instruccion,
            ref int siguienteIndice,
            StringBuilder salidaConsola,
            Func<string, string> proveedorEntradaTeclado,
            ref bool terminoPorExitProcess,
            ResultadoEjecucionX64 resultado)
        {
            int espacio = instruccion.IndexOf(' ');
            string mnem = (espacio < 0 ? instruccion : instruccion.Substring(0, espacio)).ToLowerInvariant();
            string resto = espacio < 0 ? "" : instruccion.Substring(espacio + 1).Trim();

            string op1 = "", op2 = "";
            if (!string.IsNullOrEmpty(resto))
            {
                int coma = resto.IndexOf(',');
                if (coma >= 0)
                {
                    op1 = resto.Substring(0, coma).Trim();
                    op2 = resto.Substring(coma + 1).Trim();
                }
                else
                {
                    op1 = resto;
                }
            }

            switch (mnem)
            {
                case "push":
                    EmpujarPila64(LeerOperando64(op1));
                    return true;

                case "pop":
                    EscribirOperando64(op1, SacarPila64());
                    return true;

                case "ret":
                    ulong retorno = SacarPila64();
                    if (retorno == 0xFFFFFFFFFFFFFFFFUL) return false;
                    siguienteIndice = (int)retorno;
                    return true;

                case "cqo":
                    long valRax = unchecked((long)_registrosGenerales["rax"]);
                    _registrosGenerales["rdx"] = valRax < 0 ? ulong.MaxValue : 0UL;
                    return true;

                case "mov":
                    if (op1.StartsWith("byte ptr", StringComparison.OrdinalIgnoreCase))
                    {
                        ulong dirByte = ResolverDireccionMemoria(op1);
                        byte valByte = op2.Equals("dl", StringComparison.OrdinalIgnoreCase)
                            ? (byte)(_registrosGenerales["rdx"] & 0xFF)
                            : (byte)LeerOperando64(op2);
                        EscribirByteEnMemoria(dirByte, valByte);
                    }
                    else
                    {
                        EscribirOperando64(op1, LeerOperando64(op2));
                    }
                    return true;

                case "lea":
                    EscribirOperando64(op1, ResolverDireccionMemoria(op2));
                    return true;

                case "movzx":
                    if (op2.StartsWith("byte ptr", StringComparison.OrdinalIgnoreCase))
                    {
                        byte b = LeerByteDeMemoria(ResolverDireccionMemoria(op2));
                        EscribirOperando64(op1, b);
                    }
                    else
                    {
                        EscribirOperando64(op1, LeerRegistroByteBajo(op2));
                    }
                    return true;

                case "add":
                    if (op1.Equals("dl", StringComparison.OrdinalIgnoreCase))
                    {
                        byte nuevoDl = (byte)(((_registrosGenerales["rdx"] & 0xFF) + LeerOperando64(op2)) & 0xFF);
                        _registrosGenerales["rdx"] = (_registrosGenerales["rdx"] & ~0xFFUL) | nuevoDl;
                    }
                    else
                    {
                        long a = unchecked((long)LeerOperando64(op1));
                        long b = unchecked((long)LeerOperando64(op2));
                        long r = unchecked(a + b);
                        EscribirOperando64(op1, unchecked((ulong)r));
                        ActualizarBanderasLogicas(r);
                    }
                    return true;

                case "sub":
                    {
                        long a = unchecked((long)LeerOperando64(op1));
                        long b = unchecked((long)LeerOperando64(op2));
                        long r = unchecked(a - b);
                        EscribirOperando64(op1, unchecked((ulong)r));
                        ActualizarBanderasComparacion(a, b);
                        return true;
                    }

                case "imul":
                    {
                        long a = unchecked((long)LeerOperando64(op1));
                        long b = unchecked((long)LeerOperando64(op2));
                        long r = unchecked(a * b);
                        EscribirOperando64(op1, unchecked((ulong)r));
                        ActualizarBanderasLogicas(r);
                        return true;
                    }

                case "idiv":
                    {
                        long dividendo = unchecked((long)_registrosGenerales["rax"]);
                        long divisor = unchecked((long)LeerOperando64(op1));
                        if (divisor == 0)
                        {
                            salidaConsola.AppendLine("\r\n[ERROR EN EJECUCION: Division entre cero]");
                            resultado.CodigoSalida = -1;
                            return false;
                        }
                        _registrosGenerales["rax"] = unchecked((ulong)(dividendo / divisor));
                        _registrosGenerales["rdx"] = unchecked((ulong)(dividendo % divisor));
                        return true;
                    }

                case "div":
                    {
                        ulong dividendo = _registrosGenerales["rax"];
                        ulong divisor = LeerOperando64(op1);
                        if (divisor == 0)
                        {
                            salidaConsola.AppendLine("\r\n[ERROR EN EJECUCION: Division entre cero]");
                            resultado.CodigoSalida = -1;
                            return false;
                        }
                        _registrosGenerales["rax"] = dividendo / divisor;
                        _registrosGenerales["rdx"] = dividendo % divisor;
                        return true;
                    }

                case "and":
                    {
                        ulong r = LeerOperando64(op1) & LeerOperando64(op2);
                        EscribirOperando64(op1, r);
                        ActualizarBanderasLogicas(unchecked((long)r));
                        return true;
                    }

                case "or":
                    {
                        ulong r = LeerOperando64(op1) | LeerOperando64(op2);
                        EscribirOperando64(op1, r);
                        ActualizarBanderasLogicas(unchecked((long)r));
                        return true;
                    }

                case "xor":
                    {
                        ulong r = LeerOperando64(op1) ^ LeerOperando64(op2);
                        EscribirOperando64(op1, r);
                        ActualizarBanderasLogicas(unchecked((long)r));
                        return true;
                    }

                case "neg":
                    {
                        long r = unchecked(-unchecked((long)LeerOperando64(op1)));
                        EscribirOperando64(op1, unchecked((ulong)r));
                        ActualizarBanderasLogicas(r);
                        return true;
                    }

                case "inc":
                    {
                        long r = unchecked(unchecked((long)LeerOperando64(op1)) + 1);
                        EscribirOperando64(op1, unchecked((ulong)r));
                        ActualizarBanderasLogicas(r);
                        return true;
                    }

                case "dec":
                    {
                        long r = unchecked(unchecked((long)LeerOperando64(op1)) - 1);
                        EscribirOperando64(op1, unchecked((ulong)r));
                        ActualizarBanderasLogicas(r);
                        return true;
                    }

                case "cmp":
                    if (op1.StartsWith("byte ptr", StringComparison.OrdinalIgnoreCase))
                    {
                        byte b = LeerByteDeMemoria(ResolverDireccionMemoria(op1));
                        long der = unchecked((long)LeerOperando64(op2));
                        ActualizarBanderasComparacion(b, der);
                    }
                    else
                    {
                        long izq = unchecked((long)LeerOperando64(op1));
                        long der = unchecked((long)LeerOperando64(op2));
                        ActualizarBanderasComparacion(izq, der);
                    }
                    return true;

                case "test":
                    {
                        long r = unchecked((long)(LeerOperando64(op1) & LeerOperando64(op2)));
                        ActualizarBanderasLogicas(r);
                        return true;
                    }

                case "sete":  EscribirRegistroByteBajo(op1, _banderaCeroZF ? (byte)1 : (byte)0); return true;
                case "setne": EscribirRegistroByteBajo(op1, !_banderaCeroZF ? (byte)1 : (byte)0); return true;
                case "setl":  EscribirRegistroByteBajo(op1, (_banderaSignoSF != _banderaDesbordamientoOF) ? (byte)1 : (byte)0); return true;
                case "setle": EscribirRegistroByteBajo(op1, (_banderaCeroZF || (_banderaSignoSF != _banderaDesbordamientoOF)) ? (byte)1 : (byte)0); return true;
                case "setg":  EscribirRegistroByteBajo(op1, (!_banderaCeroZF && (_banderaSignoSF == _banderaDesbordamientoOF)) ? (byte)1 : (byte)0); return true;
                case "setge": EscribirRegistroByteBajo(op1, (_banderaSignoSF == _banderaDesbordamientoOF) ? (byte)1 : (byte)0); return true;
                case "setb":  EscribirRegistroByteBajo(op1, _banderaAcarreoCF ? (byte)1 : (byte)0); return true;
                case "setbe": EscribirRegistroByteBajo(op1, (_banderaAcarreoCF || _banderaCeroZF) ? (byte)1 : (byte)0); return true;
                case "seta":  EscribirRegistroByteBajo(op1, (!_banderaAcarreoCF && !_banderaCeroZF) ? (byte)1 : (byte)0); return true;
                case "setae": EscribirRegistroByteBajo(op1, !_banderaAcarreoCF ? (byte)1 : (byte)0); return true;

                case "jmp": siguienteIndice = _mapaEtiquetaCodigoAIndice[op1]; return true;
                case "je":
                case "jz":  if (_banderaCeroZF) siguienteIndice = _mapaEtiquetaCodigoAIndice[op1]; return true;
                case "jne":
                case "jnz": if (!_banderaCeroZF) siguienteIndice = _mapaEtiquetaCodigoAIndice[op1]; return true;
                case "jl":  if (_banderaSignoSF != _banderaDesbordamientoOF) siguienteIndice = _mapaEtiquetaCodigoAIndice[op1]; return true;
                case "jle": if (_banderaCeroZF || (_banderaSignoSF != _banderaDesbordamientoOF)) siguienteIndice = _mapaEtiquetaCodigoAIndice[op1]; return true;
                case "jg":  if (!_banderaCeroZF && (_banderaSignoSF == _banderaDesbordamientoOF)) siguienteIndice = _mapaEtiquetaCodigoAIndice[op1]; return true;
                case "jge": if (_banderaSignoSF == _banderaDesbordamientoOF) siguienteIndice = _mapaEtiquetaCodigoAIndice[op1]; return true;
                case "jns": if (!_banderaSignoSF) siguienteIndice = _mapaEtiquetaCodigoAIndice[op1]; return true;
                case "jb":  if (_banderaAcarreoCF) siguienteIndice = _mapaEtiquetaCodigoAIndice[op1]; return true;
                case "jae": if (!_banderaAcarreoCF) siguienteIndice = _mapaEtiquetaCodigoAIndice[op1]; return true;
                case "ja":  if (!_banderaAcarreoCF && !_banderaCeroZF) siguienteIndice = _mapaEtiquetaCodigoAIndice[op1]; return true;

                case "call":
                    if (op1 == "ExitProcess")
                    {
                        resultado.CodigoSalida = unchecked((int)_registrosGenerales["rcx"]);
                        terminoPorExitProcess = true;
                        return false;
                    }
                    if (op1 == "GetStdHandle")
                    {
                        _registrosGenerales["rax"] = _registrosGenerales["rcx"];
                        return true;
                    }
                    if (op1 == "WriteFile")
                    {
                        ulong dirTexto = _registrosGenerales["rdx"];
                        int len = (int)_registrosGenerales["r8"];
                        ulong dirBytesEscritos = _registrosGenerales["r9"];
                        var bytesTexto = new byte[Math.Max(0, len)];
                        for (int i = 0; i < len; i++) bytesTexto[i] = LeerByteDeMemoria(dirTexto + (ulong)i);
                        salidaConsola.Append(Encoding.ASCII.GetString(bytesTexto));
                        EscribirQwordEnMemoria(dirBytesEscritos, (ulong)len);
                        _registrosGenerales["rax"] = 1;
                        return true;
                    }
                    if (op1 == "ReadFile")
                    {
                        ulong dirBuffer = _registrosGenerales["rdx"];
                        int maxLen = (int)_registrosGenerales["r8"];
                        ulong dirBytesLeidos = _registrosGenerales["r9"];
                        string entrada = proveedorEntradaTeclado != null ? proveedorEntradaTeclado(salidaConsola.ToString()) : "0";
                        if (entrada == null) entrada = "0";
                        byte[] bytesIn = Encoding.ASCII.GetBytes(entrada + "\r\n");
                        int copiar = Math.Min(maxLen - 1, bytesIn.Length);
                        for (int i = 0; i < copiar; i++) EscribirByteEnMemoria(dirBuffer + (ulong)i, bytesIn[i]);
                        EscribirByteEnMemoria(dirBuffer + (ulong)copiar, 0);
                        EscribirQwordEnMemoria(dirBytesLeidos, (ulong)copiar);
                        salidaConsola.AppendLine(entrada);
                        _registrosGenerales["rax"] = 1;
                        return true;
                    }
                    EmpujarPila64((ulong)siguienteIndice);
                    siguienteIndice = _mapaEtiquetaCodigoAIndice[op1];
                    return true;

                // SSE2 punto flotante
                case "movsd":
                    if (EsXmm(op1))
                    {
                        ulong bits = LeerQwordDeMemoria(ResolverDireccionMemoria(op2));
                        _registrosXmm[IndiceXmm(op1)] = BitConverter.Int64BitsToDouble(unchecked((long)bits));
                    }
                    else
                    {
                        long bits = BitConverter.DoubleToInt64Bits(_registrosXmm[IndiceXmm(op2)]);
                        EscribirQwordEnMemoria(ResolverDireccionMemoria(op1), unchecked((ulong)bits));
                    }
                    return true;

                case "movq":
                    if (EsXmm(op1))
                        _registrosXmm[IndiceXmm(op1)] = BitConverter.Int64BitsToDouble(unchecked((long)LeerOperando64(op2)));
                    else
                        EscribirOperando64(op1, unchecked((ulong)BitConverter.DoubleToInt64Bits(_registrosXmm[IndiceXmm(op2)])));
                    return true;

                case "cvtsi2sd":
                    _registrosXmm[IndiceXmm(op1)] = unchecked((long)LeerOperando64(op2));
                    return true;

                case "cvttsd2si":
                    EscribirOperando64(op1, unchecked((ulong)(long)_registrosXmm[IndiceXmm(op2)]));
                    return true;

                case "addsd": _registrosXmm[IndiceXmm(op1)] += _registrosXmm[IndiceXmm(op2)]; return true;
                case "subsd": _registrosXmm[IndiceXmm(op1)] -= _registrosXmm[IndiceXmm(op2)]; return true;
                case "mulsd": _registrosXmm[IndiceXmm(op1)] *= _registrosXmm[IndiceXmm(op2)]; return true;
                case "divsd": _registrosXmm[IndiceXmm(op1)] /= _registrosXmm[IndiceXmm(op2)]; return true;

                case "ucomisd":
                    {
                        double d1 = _registrosXmm[IndiceXmm(op1)];
                        double d2 = _registrosXmm[IndiceXmm(op2)];
                        _banderaCeroZF = (d1 == d2);
                        _banderaAcarreoCF = (d1 < d2);
                        _banderaSignoSF = false;
                        _banderaDesbordamientoOF = false;
                        return true;
                    }
            }
            return true;
        }

        private void ActualizarBanderasLogicas(long resultado)
        {
            _banderaCeroZF = (resultado == 0);
            _banderaSignoSF = (resultado < 0);
            _banderaDesbordamientoOF = false;
            _banderaAcarreoCF = false;
        }

        private void ActualizarBanderasComparacion(long izq, long der)
        {
            long diff = unchecked(izq - der);
            _banderaCeroZF = (diff == 0);
            _banderaSignoSF = (diff < 0);
            _banderaAcarreoCF = unchecked((ulong)izq) < unchecked((ulong)der);
            _banderaDesbordamientoOF = ((izq ^ der) < 0) && ((izq ^ diff) < 0);
        }

        private ulong LeerOperando64(string op)
        {
            if (_registrosGenerales.TryGetValue(op, out ulong valReg)) return valReg;
            if (op.Contains("[")) return LeerQwordDeMemoria(ResolverDireccionMemoria(op));
            if (long.TryParse(op, NumberStyles.Integer, CultureInfo.InvariantCulture, out long imm)) return unchecked((ulong)imm);
            return 0;
        }

        private void EscribirOperando64(string op, ulong valor)
        {
            if (_registrosGenerales.ContainsKey(op)) { _registrosGenerales[op] = valor; return; }
            if (op.Contains("[")) { EscribirQwordEnMemoria(ResolverDireccionMemoria(op), valor); }
        }

        private ulong ResolverDireccionMemoria(string operando)
        {
            int i1 = operando.IndexOf('[');
            int i2 = operando.IndexOf(']');
            string interno = operando.Substring(i1 + 1, i2 - i1 - 1).Trim();

            if (_mapaEtiquetaDatosADireccion.TryGetValue(interno, out ulong dirGlobal)) return dirGlobal;
            if (_registrosGenerales.TryGetValue(interno, out ulong dirReg)) return dirReg;

            // Formato "rbp - 24" o "rsp + 32"
            string[] partes = interno.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length == 3 && _registrosGenerales.TryGetValue(partes[0], out ulong baseReg))
            {
                long offset = long.Parse(partes[2], CultureInfo.InvariantCulture);
                return partes[1] == "-" ? baseReg - (ulong)offset : baseReg + (ulong)offset;
            }
            return BaseDireccionDatos;
        }

        private void EmpujarPila64(ulong valor)
        {
            _registrosGenerales["rsp"] -= 8;
            EscribirQwordEnMemoria(_registrosGenerales["rsp"], valor);
        }

        private ulong SacarPila64()
        {
            ulong val = LeerQwordDeMemoria(_registrosGenerales["rsp"]);
            _registrosGenerales["rsp"] += 8;
            return val;
        }

        private ulong LeerQwordDeMemoria(ulong direccion)
        {
            if (direccion >= BaseDireccionDatos && direccion + 8 <= BaseDireccionDatos + (ulong)_memoriaDatos.Length)
                return BitConverter.ToUInt64(_memoriaDatos, (int)(direccion - BaseDireccionDatos));
            if (direccion >= BaseDireccionPila && direccion + 8 <= BaseDireccionPila + (ulong)_memoriaPila.Length)
                return BitConverter.ToUInt64(_memoriaPila, (int)(direccion - BaseDireccionPila));
            return 0;
        }

        private void EscribirQwordEnMemoria(ulong direccion, ulong valor)
        {
            byte[] bytes = BitConverter.GetBytes(valor);
            if (direccion >= BaseDireccionDatos && direccion + 8 <= BaseDireccionDatos + (ulong)_memoriaDatos.Length)
                Array.Copy(bytes, 0, _memoriaDatos, (int)(direccion - BaseDireccionDatos), 8);
            else if (direccion >= BaseDireccionPila && direccion + 8 <= BaseDireccionPila + (ulong)_memoriaPila.Length)
                Array.Copy(bytes, 0, _memoriaPila, (int)(direccion - BaseDireccionPila), 8);
        }

        private byte LeerByteDeMemoria(ulong direccion)
        {
            if (direccion >= BaseDireccionDatos && direccion < BaseDireccionDatos + (ulong)_memoriaDatos.Length)
                return _memoriaDatos[(int)(direccion - BaseDireccionDatos)];
            if (direccion >= BaseDireccionPila && direccion < BaseDireccionPila + (ulong)_memoriaPila.Length)
                return _memoriaPila[(int)(direccion - BaseDireccionPila)];
            return 0;
        }

        private void EscribirByteEnMemoria(ulong direccion, byte valor)
        {
            if (direccion >= BaseDireccionDatos && direccion < BaseDireccionDatos + (ulong)_memoriaDatos.Length)
                _memoriaDatos[(int)(direccion - BaseDireccionDatos)] = valor;
            else if (direccion >= BaseDireccionPila && direccion < BaseDireccionPila + (ulong)_memoriaPila.Length)
                _memoriaPila[(int)(direccion - BaseDireccionPila)] = valor;
        }

        private string MapearByteBajoARegistro64(string reg8)
        {
            switch (reg8.ToLowerInvariant())
            {
                case "al": return "rax";
                case "bl": return "rbx";
                case "cl": return "rcx";
                case "dl": return "rdx";
                case "sil": return "rsi";
                case "dil": return "rdi";
                case "spl": return "rsp";
                case "bpl": return "rbp";
                default: return reg8.EndsWith("b", StringComparison.OrdinalIgnoreCase) ? reg8.Substring(0, reg8.Length - 1) : reg8;
            }
        }

        private byte LeerRegistroByteBajo(string reg8) => (byte)(_registrosGenerales[MapearByteBajoARegistro64(reg8)] & 0xFF);
        private void EscribirRegistroByteBajo(string reg8, byte valor)
        {
            string reg64 = MapearByteBajoARegistro64(reg8);
            _registrosGenerales[reg64] = (_registrosGenerales[reg64] & ~0xFFUL) | valor;
        }

        private static bool EsXmm(string op) => op.StartsWith("xmm", StringComparison.OrdinalIgnoreCase);
        private static int IndiceXmm(string op) => op.Equals("xmm1", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
    }
}
