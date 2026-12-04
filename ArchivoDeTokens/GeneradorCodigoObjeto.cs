using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace ArchivoDeTokens
{
    // =========================================================================
    // MODELOS DE DATOS PARA GENERACION DE CODIGO OBJETO COMPLETA (x86-64 WINDOWS 11)
    // =========================================================================

    /// <summary>
    /// Representa el estado de un registro fisico de la CPU x86-64 (Windows 11 de 64 bits)
    /// dentro del Descriptor de Registros.
    /// </summary>
    public class DescriptorRegistro
    {
        public string Nombre { get; set; }
        public string Tamano { get; set; }
        public string RolWindowsX64 { get; set; }
        public string VariableAlojada { get; set; }
        public string Estado { get; set; }
        public int VecesUsado { get; set; }
        public int UltimoPasoUso { get; set; }
        public bool EsReservado { get; set; }
        public bool EsFlotante { get; set; }
    }

    /// <summary>
    /// Registra paso a paso cada decision del algoritmo de asignacion de registros.
    /// </summary>
    public class PasoAsignacionRegistro
    {
        public int Paso { get; set; }
        public string InstruccionOrigen { get; set; }
        public string RegistroAsignado { get; set; }
        public string Contenido { get; set; }
        public string Accion { get; set; }
        public string Explicacion { get; set; }
    }

    /// <summary>
    /// Representa una linea individual del codigo ensamblador x86-64 generado.
    /// </summary>
    public class LineaEnsambladorX64
    {
        public int Numero { get; set; }
        public string Seccion { get; set; }
        public string Etiqueta { get; set; }
        public string Instruccion { get; set; }
        public string Comentario { get; set; }
    }

    /// <summary>
    /// Describe la asignacion exacta en memoria (segmento .data o Stack Frame [rbp - offset])
    /// de cada variable, parametro y constante del programa compilado.
    /// </summary>
    public class AsignacionMemoriaVariable
    {
        public string NombreSimbolo { get; set; }
        public string TipoDato { get; set; }
        public string Ambito { get; set; }
        public string Segmento { get; set; }
        public string UbicacionEnsamblador { get; set; }
        public string DireccionVirtualOOffset { get; set; }
        public int TamanoBytes { get; set; }
        public int AlineacionBytes { get; set; }
        public string Detalle { get; set; }
    }

    /// <summary>
    /// Resultado integral de la Generacion de Codigo Objeto (Registros, Ensamblador x64,
    /// Lenguaje Maquina x64, Administracion de Memoria y Ejecutable PE32+ nativo de Windows 11).
    /// </summary>
    public class ResultadoCodigoObjeto
    {
        public string Arquitectura { get; set; } = "x86-64 (Windows 11 - 64 bits, PE32+ / ABI Microsoft x64)";
        public List<DescriptorRegistro> DescriptorRegistros { get; set; } = new List<DescriptorRegistro>();
        public Dictionary<string, string> DescriptorDirecciones { get; set; } = new Dictionary<string, string>();
        public List<PasoAsignacionRegistro> BitacoraRegistros { get; set; } = new List<PasoAsignacionRegistro>();
        public List<LineaEnsambladorX64> LineasEnsamblador { get; set; } = new List<LineaEnsambladorX64>();
        public List<InstruccionMaquinaX64> InstruccionesMaquina { get; set; } = new List<InstruccionMaquinaX64>();
        public List<EntradaSeccionDatos> EntradasSeccionDatos { get; set; } = new List<EntradaSeccionDatos>();
        public List<SegmentoMemoriaX64> SegmentosMemoria { get; set; } = new List<SegmentoMemoriaX64>();
        public List<AsignacionMemoriaVariable> AsignacionesMemoria { get; set; } = new List<AsignacionMemoriaVariable>();
        public string CodigoEnsambladorX64 { get; set; } = "";
        public string ResumenRegistros { get; set; } = "";
        public string ResumenMemoria { get; set; } = "";
        public byte[] BytesEjecutablePE64 { get; set; } = Array.Empty<byte>();
        public int TotalSpills { get; set; }
        public int TotalReutilizaciones { get; set; }
        public bool UsaEntradaUsuario { get; set; }
        public bool UsaFlotantes { get; set; }
    }

    // =========================================================================
    // GENERADOR DE CODIGO OBJETO COMPLETO PARA WINDOWS 11 (64 BITS x86-64)
    // =========================================================================
    public class GeneradorCodigoObjeto
    {
        private readonly string _codigoFuenteOptimizado;
        private readonly List<RegistroCuadruplo> _cuadruplosRespaldo;
        private readonly List<Simbolo> _tablaSimbolos;

        private EnsambladorPE64 _ensambladorBinario;
        private List<DescriptorRegistro> _bancoRegistros;
        private Dictionary<string, string> _descriptorDirecciones;
        private Dictionary<string, string> _mapaTiposVariables;
        private Dictionary<string, string> _mapaTipoRetornoFunciones;
        private Dictionary<string, string> _mapaEtiquetasCadenas;
        private Dictionary<string, string> _mapaConstantesFlotantes;
        private Dictionary<string, string> _mapaBuffersCadenaEntrada;
        private List<AsignacionMemoriaVariable> _asignacionesMemoria;

        // Contexto de ambito y Stack Frame de la funcion actual (si es null, estamos en main)
        private string _funcionEnCompilacion;
        private Dictionary<string, int> _offsetsLocalesRbp;
        private Stack<string> _pilaEtiquetasSalidaCiclo;
        private List<string> _registroMarcosDePilaResumen;

        private int _pasoAsignacionActual;
        private int _contadorEtiquetasInternas;
        private int _contadorCadenasLiterales;
        private int _contadorConstantesFlotantes;
        private int _totalDesalojosSpill;
        private int _totalReutilizacionesRegistro;
        private bool _programaUsaEntradaTeclado;
        private bool _programaUsaEntradaEntero;
        private bool _programaUsaEntradaCadena;
        private bool _programaUsaEntradaCaracter;
        private bool _programaUsaEntradaFlotante;
        private bool _programaUsaEntradaBooleano;
        private bool _programaUsaFlotantes;
        private bool _programaUsaBooleanos;

        // Registros usados por la convencion oficial Microsoft x64 ABI para los primeros 4 parametros
        private static readonly RegistroX64[] RegistrosParametrosAbiWindowsX64 =
        {
            RegistroX64.RCX,
            RegistroX64.RDX,
            RegistroX64.R8,
            RegistroX64.R9
        };

        // Registros generales asignables a expresiones (sin RSP/RBP)
        private static readonly Dictionary<string, RegistroX64> MapaNombreARegistroX64 = new Dictionary<string, RegistroX64>(StringComparer.OrdinalIgnoreCase)
        {
            ["RAX"] = RegistroX64.RAX,
            ["RBX"] = RegistroX64.RBX,
            ["RCX"] = RegistroX64.RCX,
            ["RDX"] = RegistroX64.RDX,
            ["R8"]  = RegistroX64.R8,
            ["R9"]  = RegistroX64.R9,
            ["R10"] = RegistroX64.R10,
            ["R11"] = RegistroX64.R11
        };

        // Constructor completo (recibe codigo fuente optimizado + cuadruplos + simbolos)
        public GeneradorCodigoObjeto(string codigoFuenteOptimizado, List<RegistroCuadruplo> cuadruplosOptimizados, List<Simbolo> tablaSimbolos)
        {
            _codigoFuenteOptimizado = codigoFuenteOptimizado ?? "";
            _cuadruplosRespaldo = cuadruplosOptimizados ?? new List<RegistroCuadruplo>();
            _tablaSimbolos = tablaSimbolos ?? new List<Simbolo>();
        }

        // Constructor de compatibilidad con la firma de la Parte 1
        public GeneradorCodigoObjeto(List<RegistroCuadruplo> cuadruplosOptimizados, List<Simbolo> tablaSimbolos)
            : this("", cuadruplosOptimizados, tablaSimbolos)
        {
        }

        // Metodo de compatibilidad con la Parte 1
        public ResultadoCodigoObjeto GenerarParte1() => GenerarTodo();

        /// <summary>
        /// Ejecuta las 4 fases de Generacion de Codigo Objeto para Windows 11 (x86-64):
        /// 1. Administracion de Registros x86-64 (asignacion, reutilizacion y spill LRU).
        /// 2. Generacion de Lenguaje Ensamblador x86-64 (Intel / MASM64 + Microsoft x64 ABI).
        /// 3. Codificacion real a Lenguaje Maquina x86-64 y construccion del ejecutable PE32+ (.EXE).
        /// 4. Generacion del mapa de Administracion de Memoria (.text, .rdata, .data y Stack Frames).
        /// </summary>
        public ResultadoCodigoObjeto GenerarTodo()
        {
            var resultado = new ResultadoCodigoObjeto();

            _ensambladorBinario = new EnsambladorPE64();
            InicializarBancoRegistrosX64();

            _descriptorDirecciones = new Dictionary<string, string>(StringComparer.Ordinal);
            _mapaTiposVariables = new Dictionary<string, string>(StringComparer.Ordinal);
            _mapaTipoRetornoFunciones = new Dictionary<string, string>(StringComparer.Ordinal);
            _mapaEtiquetasCadenas = new Dictionary<string, string>(StringComparer.Ordinal);
            _mapaConstantesFlotantes = new Dictionary<string, string>(StringComparer.Ordinal);
            _mapaBuffersCadenaEntrada = new Dictionary<string, string>(StringComparer.Ordinal);
            _asignacionesMemoria = new List<AsignacionMemoriaVariable>();
            _pilaEtiquetasSalidaCiclo = new Stack<string>();
            _registroMarcosDePilaResumen = new List<string>();

            _funcionEnCompilacion = null;
            _offsetsLocalesRbp = null;
            _pasoAsignacionActual = 0;
            _contadorEtiquetasInternas = 0;
            _contadorCadenasLiterales = 0;
            _contadorConstantesFlotantes = 0;
            _totalDesalojosSpill = 0;
            _totalReutilizacionesRegistro = 0;
            _programaUsaEntradaTeclado = false;
            _programaUsaEntradaEntero = false;
            _programaUsaEntradaCadena = false;
            _programaUsaEntradaCaracter = false;
            _programaUsaEntradaFlotante = false;
            _programaUsaEntradaBooleano = false;
            _programaUsaFlotantes = false;
            _programaUsaBooleanos = false;

            // Cargar tipos conocidos desde la Tabla de Simbolos
            foreach (var simbolo in _tablaSimbolos)
            {
                if (string.IsNullOrWhiteSpace(simbolo?.Nombre)) continue;
                if (!string.IsNullOrWhiteSpace(simbolo.Tipo) && simbolo.Tipo.StartsWith("FUNC", StringComparison.OrdinalIgnoreCase))
                {
                    string tipoRet = ExtraerTipoRetornoDeSimbolo(simbolo.Tipo);
                    _mapaTipoRetornoFunciones[simbolo.Nombre] = tipoRet;
                }
                else if (!string.IsNullOrWhiteSpace(simbolo.Tipo))
                {
                    _mapaTiposVariables[simbolo.Nombre] = NormalizarTipoDato(simbolo.Tipo);
                }
            }

            // 1. Parsear el codigo fuente optimizado en un arbol de sentencias limpio y exacto
            var tokensFuente = TokenizarCodigoFuente(_codigoFuenteOptimizado);
            var parserPrograma = new AnalizadorFuenteOptimizado(tokensFuente);
            var programa = parserPrograma.AnalizarPrograma();

            // Registrar datos de respaldo de consola siempre necesarios en .data
            RegistrarDatosAuxiliaresConsola();

            // Pre-registrar tipos de funciones declaradas con ACTIV
            foreach (var funcion in programa.Funciones)
            {
                _mapaTipoRetornoFunciones[funcion.NombreFuncion] = NormalizarTipoDato(funcion.TipoRetorno);
            }

            // Pre-recolectar todas las variables globales y literales para la seccion .data
            RecolectarGlobalesYConstantesEnSentencias(programa.SentenciasPrincipales, esGlobal: true, nombresLocales: null);
            foreach (var funcion in programa.Funciones)
            {
                var localesFuncion = new HashSet<string>(funcion.Parametros.Select(p => p.NombreParametro), StringComparer.Ordinal);
                RecolectarGlobalesYConstantesEnSentencias(funcion.Cuerpo, esGlobal: false, nombresLocales: localesFuncion);
            }

            // 2. Emitir procedimiento principal (main) y funciones ACTIV en lenguaje maquina + ensamblador
            EmitirProcedimientoPrincipal(programa.SentenciasPrincipales, resultado);
            foreach (var funcion in programa.Funciones)
            {
                EmitirProcedimientoFuncion(funcion, resultado);
            }

            // 3. Emitir rutinas auxiliares nativas de consola Windows 11 x64 (WriteFile / ReadFile)
            EmitirRutinasAuxiliaresConsolaWindowsX64();

            // 4. Construir el ejecutable PE32+ real (resuelve todas las direcciones virtuales, saltos e IAT)
            List<SegmentoMemoriaX64> segmentosMemoria;
            byte[] bytesExePE64 = _ensambladorBinario.ConstruirEjecutablePE64(out segmentosMemoria);

            // 5. Completar direcciones virtuales reales en la tabla de Administracion de Memoria
            CompletarDireccionesVirtualesEnAsignacionesMemoria();

            // 6. Construir el listado de texto ensamblador x86-64 (1 a 1 con las instrucciones compiladas)
            resultado.CodigoEnsambladorX64 = ConstruirTextoEnsambladorCompleto(programa);
            resultado.LineasEnsamblador = ConstruirLineasEnsambladorDesdeBinario();
            resultado.InstruccionesMaquina = _ensambladorBinario.InstruccionesMaquina.ToList();
            resultado.EntradasSeccionDatos = _ensambladorBinario.EntradasDatos.ToList();
            resultado.SegmentosMemoria = segmentosMemoria;
            resultado.AsignacionesMemoria = _asignacionesMemoria;
            resultado.DescriptorRegistros = _bancoRegistros;
            resultado.DescriptorDirecciones = new Dictionary<string, string>(_descriptorDirecciones);
            resultado.BytesEjecutablePE64 = bytesExePE64;
            resultado.TotalSpills = _totalDesalojosSpill;
            resultado.TotalReutilizaciones = _totalReutilizacionesRegistro;
            resultado.UsaEntradaUsuario = _programaUsaEntradaTeclado;
            resultado.UsaFlotantes = _programaUsaFlotantes;
            resultado.ResumenRegistros = ConstruirResumenRegistros(resultado);
            resultado.ResumenMemoria = ConstruirResumenMemoria(resultado);

            return resultado;
        }

        // =====================================================================
        // BANCO DE REGISTROS x86-64 Y ALGORITMO DE ASIGNACION (ObtenerRegistro)
        // =====================================================================
        private void InicializarBancoRegistrosX64()
        {
            _bancoRegistros = new List<DescriptorRegistro>
            {
                new DescriptorRegistro { Nombre = "RAX", Tamano = "64 bits", RolWindowsX64 = "Acumulador principal y valor de retorno de funciones", VariableAlojada = "Libre", Estado = "Libre" },
                new DescriptorRegistro { Nombre = "RBX", Tamano = "64 bits", RolWindowsX64 = "Registro base de proposito general (no volatil ABI x64)", VariableAlojada = "Libre", Estado = "Libre" },
                new DescriptorRegistro { Nombre = "RCX", Tamano = "64 bits", RolWindowsX64 = "Contador de ciclos y 1er parametro (Microsoft x64 ABI)", VariableAlojada = "Libre", Estado = "Libre" },
                new DescriptorRegistro { Nombre = "RDX", Tamano = "64 bits", RolWindowsX64 = "Extension de division (cqo/idiv) y 2do parametro (ABI)", VariableAlojada = "Libre", Estado = "Libre" },
                new DescriptorRegistro { Nombre = "R8",  Tamano = "64 bits", RolWindowsX64 = "Registro extendido y 3er parametro (Microsoft x64 ABI)", VariableAlojada = "Libre", Estado = "Libre" },
                new DescriptorRegistro { Nombre = "R9",  Tamano = "64 bits", RolWindowsX64 = "Registro extendido y 4to parametro (Microsoft x64 ABI)", VariableAlojada = "Libre", Estado = "Libre" },
                new DescriptorRegistro { Nombre = "R10", Tamano = "64 bits", RolWindowsX64 = "Registro temporal auxiliar de 64 bits (volatil)", VariableAlojada = "Libre", Estado = "Libre" },
                new DescriptorRegistro { Nombre = "R11", Tamano = "64 bits", RolWindowsX64 = "Registro temporal auxiliar de 64 bits (volatil)", VariableAlojada = "Libre", Estado = "Libre" },
                new DescriptorRegistro { Nombre = "XMM0", Tamano = "64 bits (SSE2)", RolWindowsX64 = "Registro flotante principal (FLOT) y retorno decimal", VariableAlojada = "Libre", Estado = "Libre", EsFlotante = true },
                new DescriptorRegistro { Nombre = "XMM1", Tamano = "64 bits (SSE2)", RolWindowsX64 = "Operando flotante auxiliar (FLOT)", VariableAlojada = "Libre", Estado = "Libre", EsFlotante = true },
                new DescriptorRegistro { Nombre = "RSP", Tamano = "64 bits", RolWindowsX64 = "Puntero al tope de pila (alineado a 16 bytes)", VariableAlojada = "(Tope de Pila)", Estado = "Reservado (Pila)", EsReservado = true },
                new DescriptorRegistro { Nombre = "RBP", Tamano = "64 bits", RolWindowsX64 = "Puntero base del marco de pila (Stack Frame)", VariableAlojada = "(Base de Marco)", Estado = "Reservado (Pila)", EsReservado = true }
            };
        }

        /// <summary>
        /// Algoritmo de asignacion de registros (ObtenerRegistro):
        /// 1. Si el valor ya reside en un registro -> lo reutiliza (ahorra acceso a RAM).
        /// 2. Si se solicita un registro especifico (ej. RAX para idiv o retorno) -> lo asigna (haciendo spill si estaba ocupado).
        /// 3. Si existe un registro libre -> lo asigna.
        /// 4. Si todos estan ocupados -> desaloja (spill) el usado menos recientemente (LRU).
        /// </summary>
        private RegistroX64 SolicitarRegistroEntero(string nombreSimbolo, string instruccionOrigen, ResultadoCodigoObjeto resultado, string registroPreferido = null, HashSet<string> registrosExcluidos = null)
        {
            _pasoAsignacionActual++;

            var candidatos = _bancoRegistros
                .Where(reg => !reg.EsReservado && !reg.EsFlotante && (registrosExcluidos == null || !registrosExcluidos.Contains(reg.Nombre)))
                .ToList();

            // 1. Verificar reutilizacion si ya estaba en registro
            var yaEnRegistro = candidatos.FirstOrDefault(reg => reg.VariableAlojada == nombreSimbolo);
            if (yaEnRegistro != null && (registroPreferido == null || yaEnRegistro.Nombre == registroPreferido))
            {
                yaEnRegistro.VecesUsado++;
                yaEnRegistro.UltimoPasoUso = _pasoAsignacionActual;
                _totalReutilizacionesRegistro++;
                resultado.BitacoraRegistros.Add(new PasoAsignacionRegistro
                {
                    Paso = _pasoAsignacionActual,
                    InstruccionOrigen = instruccionOrigen,
                    RegistroAsignado = yaEnRegistro.Nombre,
                    Contenido = nombreSimbolo,
                    Accion = "Reutilizacion",
                    Explicacion = $"'{nombreSimbolo}' ya residia en {yaEnRegistro.Nombre}; se reutiliza evitando leer de memoria."
                });
                return MapaNombreARegistroX64[yaEnRegistro.Nombre];
            }

            DescriptorRegistro registroElegido = null;

            // 2. Registro preferido (por ejemplo RAX para division o retorno)
            if (!string.IsNullOrEmpty(registroPreferido))
            {
                registroElegido = candidatos.FirstOrDefault(reg => reg.Nombre == registroPreferido);
                if (registroElegido != null && registroElegido.Estado == "Ocupado" && registroElegido.VariableAlojada != nombreSimbolo)
                {
                    EjecutarDesalojoSpill(registroElegido, instruccionOrigen, resultado);
                }
            }

            // 3. Buscar un registro libre
            if (registroElegido == null)
            {
                registroElegido = candidatos.FirstOrDefault(reg => reg.Estado == "Libre");
            }

            // 4. Desalojo LRU si todos estan ocupados
            if (registroElegido == null)
            {
                registroElegido = candidatos.OrderBy(reg => reg.UltimoPasoUso).First();
                EjecutarDesalojoSpill(registroElegido, instruccionOrigen, resultado);
            }

            registroElegido.VariableAlojada = nombreSimbolo;
            registroElegido.Estado = "Ocupado";
            registroElegido.VecesUsado++;
            registroElegido.UltimoPasoUso = _pasoAsignacionActual;

            if (nombreSimbolo.StartsWith("@"))
            {
                _descriptorDirecciones[nombreSimbolo] = $"Registro {registroElegido.Nombre} y {ObtenerUbicacionMemoriaLegible(nombreSimbolo)}";
            }

            resultado.BitacoraRegistros.Add(new PasoAsignacionRegistro
            {
                Paso = _pasoAsignacionActual,
                InstruccionOrigen = instruccionOrigen,
                RegistroAsignado = registroElegido.Nombre,
                Contenido = nombreSimbolo,
                Accion = "Asignacion",
                Explicacion = $"Se asigna el registro {registroElegido.Nombre} (64 bits) para alojar '{nombreSimbolo}'."
            });

            return MapaNombreARegistroX64[registroElegido.Nombre];
        }

        private void RegistrarUsoFlotante(string nombreXmm, string contenido, string instruccionOrigen, ResultadoCodigoObjeto resultado)
        {
            _pasoAsignacionActual++;
            var desc = _bancoRegistros.FirstOrDefault(r => r.Nombre == nombreXmm);
            if (desc != null)
            {
                desc.VariableAlojada = contenido;
                desc.Estado = "Ocupado";
                desc.VecesUsado++;
                desc.UltimoPasoUso = _pasoAsignacionActual;
            }
            resultado.BitacoraRegistros.Add(new PasoAsignacionRegistro
            {
                Paso = _pasoAsignacionActual,
                InstruccionOrigen = instruccionOrigen,
                RegistroAsignado = nombreXmm,
                Contenido = contenido,
                Accion = "Asignacion SSE2",
                Explicacion = $"Se usa el registro de punto flotante {nombreXmm} (64 bits) para '{contenido}'."
            });
        }

        private void EjecutarDesalojoSpill(DescriptorRegistro registroSaliente, string instruccionOrigen, ResultadoCodigoObjeto resultado)
        {
            string variableAnterior = registroSaliente.VariableAlojada;
            _totalDesalojosSpill++;

            if (!string.IsNullOrEmpty(variableAnterior) && variableAnterior.StartsWith("@"))
            {
                _descriptorDirecciones[variableAnterior] = ObtenerUbicacionMemoriaLegible(variableAnterior);
            }

            resultado.BitacoraRegistros.Add(new PasoAsignacionRegistro
            {
                Paso = _pasoAsignacionActual,
                InstruccionOrigen = instruccionOrigen,
                RegistroAsignado = registroSaliente.Nombre,
                Contenido = variableAnterior,
                Accion = "Desalojo (Spill)",
                Explicacion = $"Se libera {registroSaliente.Nombre} (politica LRU) respaldando '{variableAnterior}' en memoria."
            });

            registroSaliente.VariableAlojada = "Libre";
            registroSaliente.Estado = "Libre";
        }

        private void LiberarRegistroEspecifico(RegistroX64 registro)
        {
            string nombre = registro.ToString();
            var desc = _bancoRegistros.FirstOrDefault(r => r.Nombre == nombre && !r.EsReservado);
            if (desc != null)
            {
                if (!string.IsNullOrEmpty(desc.VariableAlojada) && desc.VariableAlojada.StartsWith("@"))
                {
                    _descriptorDirecciones[desc.VariableAlojada] = ObtenerUbicacionMemoriaLegible(desc.VariableAlojada);
                }
                desc.VariableAlojada = "Libre";
                desc.Estado = "Libre";
            }
        }

        private void SincronizarRegistrosAlFinDeBloque(string motivo, ResultadoCodigoObjeto resultado)
        {
            bool liberoAlguno = false;
            foreach (var reg in _bancoRegistros.Where(r => !r.EsReservado && r.Estado == "Ocupado"))
            {
                if (!string.IsNullOrEmpty(reg.VariableAlojada) && reg.VariableAlojada.StartsWith("@"))
                {
                    _descriptorDirecciones[reg.VariableAlojada] = ObtenerUbicacionMemoriaLegible(reg.VariableAlojada);
                }
                reg.VariableAlojada = "Libre";
                reg.Estado = "Libre";
                liberoAlguno = true;
            }

            if (liberoAlguno)
            {
                _pasoAsignacionActual++;
                resultado.BitacoraRegistros.Add(new PasoAsignacionRegistro
                {
                    Paso = _pasoAsignacionActual,
                    InstruccionOrigen = motivo,
                    RegistroAsignado = "Todos",
                    Contenido = "-",
                    Accion = "Sincronizacion",
                    Explicacion = "Al cruzar un salto, etiqueta o llamada se liberan los registros temporales para mantener consistencia."
                });
            }
        }

        // =====================================================================
        // SECCION .data Y ADMINISTRACION DE MEMORIA DE VARIABLES
        // =====================================================================
        private void RegistrarDatosAuxiliaresConsola()
        {
            _ensambladorBinario.RegistrarCadenaLiteral("_textoLeg", "LEG", true, "Texto de salida para booleano verdadero (LEG)");
            _ensambladorBinario.RegistrarCadenaLiteral("_textoMent", "MENT", true, "Texto de salida para booleano falso (MENT)");
            _ensambladorBinario.RegistrarVariableReal8("_constCienFlot", "100.0", 100.0, "Constante 100.0 para imprimir flotantes con 2 decimales");
            _ensambladorBinario.RegistrarVariableReal8("_constMedioFlot", "0.5", 0.5, "Constante 0.5 para redondeo correcto de decimales");
            _ensambladorBinario.RegistrarVariableReal8("_constMenosUnoFlot", "-1.0", -1.0, "Constante -1.0 para negar flotantes");
            _ensambladorBinario.RegistrarVariableReal8("_constCeroFlot", "0.0", 0.0, "Constante 0.0 para comprobar signo flotante");
            _ensambladorBinario.RegistrarVariableReal8("_tmpFlotAcum", "_tmpFlotAcum", 0.0, "Temporal SSE2 para conversion de texto a flotante");
            _ensambladorBinario.RegistrarBufferCeros("_bufferSalida", 64, "Buffer de conversion numerica para WriteFile");
            _ensambladorBinario.RegistrarBufferCeros("_bufferEntrada", 128, "Buffer de lectura desde teclado para ReadFile");
            _ensambladorBinario.RegistrarVariableQword("_bytesIO", "_bytesIO", "QWORD", 0, "Contador de bytes leidos/escritos por la API de Windows");
        }

        private string RegistrarCadenaEnData(string literalConComillas)
        {
            if (_mapaEtiquetasCadenas.TryGetValue(literalConComillas, out string etqExistente))
                return etqExistente;

            _contadorCadenasLiterales++;
            string etiqueta = $"str_{_contadorCadenasLiterales}";
            string sinComillas = literalConComillas.Length >= 2 && literalConComillas.StartsWith("\"") && literalConComillas.EndsWith("\"")
                ? literalConComillas.Substring(1, literalConComillas.Length - 2)
                : literalConComillas.Trim('\'');

            _ensambladorBinario.RegistrarCadenaLiteral(etiqueta, sinComillas, true, $"Cadena literal {literalConComillas}");
            _mapaEtiquetasCadenas[literalConComillas] = etiqueta;
            return etiqueta;
        }

        private string RegistrarConstanteFlotanteEnData(double valorFlotante)
        {
            string clave = valorFlotante.ToString("R", CultureInfo.InvariantCulture);
            if (_mapaConstantesFlotantes.TryGetValue(clave, out string etqExistente))
                return etqExistente;

            _contadorConstantesFlotantes++;
            string etiqueta = $"flt_{_contadorConstantesFlotantes}";
            _ensambladorBinario.RegistrarVariableReal8(etiqueta, clave, valorFlotante, $"Constante flotante {clave}");
            _mapaConstantesFlotantes[clave] = etiqueta;
            _programaUsaFlotantes = true;
            return etiqueta;
        }

        private string AsegurarBufferEntradaParaVariable(string nombreVariable)
        {
            if (_mapaBuffersCadenaEntrada.TryGetValue(nombreVariable, out string etqExistente))
                return etqExistente;

            string etiquetaBuffer = "buf_" + (nombreVariable ?? "cad").TrimStart('@');
            _ensambladorBinario.RegistrarBufferCeros(etiquetaBuffer, 128, $"Buffer dedicado en .data para lectura VIENE de '{nombreVariable}' (128 bytes)");
            _mapaBuffersCadenaEntrada[nombreVariable] = etiquetaBuffer;
            return etiquetaBuffer;
        }

        private void AsegurarVariableGlobalEnData(string nombreVariable, string tipoDeclarado)
        {
            if (string.IsNullOrWhiteSpace(nombreVariable) || !nombreVariable.StartsWith("@")) return;
            if (_mapaTipoRetornoFunciones.ContainsKey(nombreVariable)) return;

            string tipoFinal = !string.IsNullOrWhiteSpace(tipoDeclarado)
                ? NormalizarTipoDato(tipoDeclarado)
                : (_mapaTiposVariables.TryGetValue(nombreVariable, out string conocido) ? conocido : "COMP");

            _mapaTiposVariables[nombreVariable] = tipoFinal;
            if (tipoFinal == "FLOT") _programaUsaFlotantes = true;
            if (tipoFinal == "LOGI") _programaUsaBooleanos = true;

            string etiquetaAsm = NombreAsmVariableGlobal(nombreVariable);
            bool yaExistia = _asignacionesMemoria.Any(a => a.NombreSimbolo == nombreVariable && a.Ambito == "Global");
            if (!yaExistia)
            {
                if (tipoFinal == "FLOT")
                {
                    _ensambladorBinario.RegistrarVariableReal8(etiquetaAsm, nombreVariable, 0.0, $"Variable global flotante 64 bits ({nombreVariable})");
                }
                else
                {
                    string desc = tipoFinal == "MTX"
                        ? $"Puntero de 64 bits a cadena ({nombreVariable})"
                        : tipoFinal == "LOGI"
                            ? $"Variable global booleana ({nombreVariable}: LEG=1, MENT=0)"
                            : $"Variable global entera de 64 bits ({nombreVariable})";
                    _ensambladorBinario.RegistrarVariableQword(etiquetaAsm, nombreVariable, tipoFinal, 0, desc);
                }

                _asignacionesMemoria.Add(new AsignacionMemoriaVariable
                {
                    NombreSimbolo = nombreVariable,
                    TipoDato = tipoFinal,
                    Ambito = "Global",
                    Segmento = ".data",
                    UbicacionEnsamblador = $"[{etiquetaAsm}]",
                    DireccionVirtualOOffset = "(pendiente)",
                    TamanoBytes = 8,
                    AlineacionBytes = 8,
                    Detalle = "Variable global en seccion .data con acceso RIP-relativo"
                });
                _descriptorDirecciones[nombreVariable] = $"Memoria .data [{etiquetaAsm}]";
            }
        }

        private void RecolectarGlobalesYConstantesEnSentencias(List<SentenciaAst> sentencias, bool esGlobal, HashSet<string> nombresLocales)
        {
            if (sentencias == null) return;
            foreach (var sent in sentencias)
            {
                switch (sent)
                {
                    case SentenciaDeclaracion dec:
                        if (esGlobal)
                        {
                            AsegurarVariableGlobalEnData(dec.NombreVariable, dec.TipoDato);
                        }
                        else
                        {
                            nombresLocales?.Add(dec.NombreVariable);
                            _mapaTiposVariables[dec.NombreVariable] = NormalizarTipoDato(dec.TipoDato);
                            if (NormalizarTipoDato(dec.TipoDato) == "FLOT") _programaUsaFlotantes = true;
                            if (NormalizarTipoDato(dec.TipoDato) == "LOGI") _programaUsaBooleanos = true;
                        }
                        RecolectarConstantesEnExpresion(dec.ExpresionInicial, esGlobal, nombresLocales);
                        break;

                    case SentenciaAsignacion asig:
                        if (esGlobal && (nombresLocales == null || !nombresLocales.Contains(asig.NombreVariable)))
                        {
                            AsegurarVariableGlobalEnData(asig.NombreVariable, null);
                        }
                        RecolectarConstantesEnExpresion(asig.ExpresionValor, esGlobal, nombresLocales);
                        break;

                    case SentenciaSalidaVa va:
                        RecolectarConstantesEnExpresion(va.ExpresionAMostrar, esGlobal, nombresLocales);
                        break;

                    case SentenciaEntradaViene viene:
                        _programaUsaEntradaTeclado = true;
                        if (esGlobal && (nombresLocales == null || !nombresLocales.Contains(viene.NombreVariable)))
                        {
                            // Pasar null para preservar el tipo real de la variable (MTX, PTX, FLOT, LOGI o COMP)
                            AsegurarVariableGlobalEnData(viene.NombreVariable, null);
                        }
                        string tipoVarEntrada = _mapaTiposVariables.TryGetValue(viene.NombreVariable, out string te) ? te : "COMP";
                        if (tipoVarEntrada == "MTX")
                        {
                            _programaUsaEntradaCadena = true;
                            AsegurarBufferEntradaParaVariable(viene.NombreVariable);
                        }
                        else if (tipoVarEntrada == "PTX")
                        {
                            _programaUsaEntradaCadena = true;
                            _programaUsaEntradaCaracter = true;
                            AsegurarBufferEntradaParaVariable(viene.NombreVariable);
                        }
                        else if (tipoVarEntrada == "FLOT")
                        {
                            _programaUsaFlotantes = true;
                            _programaUsaEntradaCadena = true;
                            _programaUsaEntradaFlotante = true;
                        }
                        else if (tipoVarEntrada == "LOGI")
                        {
                            _programaUsaBooleanos = true;
                            _programaUsaEntradaCadena = true;
                            _programaUsaEntradaBooleano = true;
                        }
                        else
                        {
                            _programaUsaEntradaEntero = true;
                        }
                        break;

                    case SentenciaSi si:
                        RecolectarConstantesEnExpresion(si.Condicion, esGlobal, nombresLocales);
                        RecolectarGlobalesYConstantesEnSentencias(si.BloqueVerdadero, esGlobal, nombresLocales);
                        RecolectarGlobalesYConstantesEnSentencias(si.BloqueSino, esGlobal, nombresLocales);
                        break;

                    case SentenciaCiclo ciclo:
                        if (ciclo.Inicializacion != null)
                            RecolectarGlobalesYConstantesEnSentencias(new List<SentenciaAst> { ciclo.Inicializacion }, esGlobal, nombresLocales);
                        RecolectarConstantesEnExpresion(ciclo.Condicion, esGlobal, nombresLocales);
                        if (ciclo.Incremento != null)
                            RecolectarGlobalesYConstantesEnSentencias(new List<SentenciaAst> { ciclo.Incremento }, esGlobal, nombresLocales);
                        RecolectarGlobalesYConstantesEnSentencias(ciclo.Cuerpo, esGlobal, nombresLocales);
                        break;

                    case SentenciaMientras mts:
                        RecolectarConstantesEnExpresion(mts.Condicion, esGlobal, nombresLocales);
                        RecolectarGlobalesYConstantesEnSentencias(mts.Cuerpo, esGlobal, nombresLocales);
                        break;

                    case SentenciaRetornoDevo devo:
                        RecolectarConstantesEnExpresion(devo.ExpresionRetorno, esGlobal, nombresLocales);
                        break;

                    case SentenciaLlamadaSuelta llam:
                        foreach (var arg in llam.Argumentos)
                            RecolectarConstantesEnExpresion(arg, esGlobal, nombresLocales);
                        break;
                }
            }
        }

        private void RecolectarConstantesEnExpresion(ExpresionAst expr, bool esGlobal, HashSet<string> nombresLocales)
        {
            if (expr == null) return;
            switch (expr)
            {
                case ExpresionLiteralCadena litCad:
                    RegistrarCadenaEnData(litCad.ValorConComillas);
                    break;
                case ExpresionLiteralFlotante litFlot:
                    RegistrarConstanteFlotanteEnData(litFlot.Valor);
                    break;
                case ExpresionLiteralBooleano _:
                    _programaUsaBooleanos = true;
                    break;
                case ExpresionVariable varExpr:
                    if (esGlobal || (nombresLocales != null && !nombresLocales.Contains(varExpr.NombreVariable)))
                    {
                        AsegurarVariableGlobalEnData(varExpr.NombreVariable, null);
                    }
                    break;
                case ExpresionUnaria un:
                    RecolectarConstantesEnExpresion(un.Operando, esGlobal, nombresLocales);
                    break;
                case ExpresionBinaria bin:
                    if (EsOperadorRelacional(bin.Operador) || bin.Operador == "TMB" || bin.Operador == "OLO")
                        _programaUsaBooleanos = true;
                    RecolectarConstantesEnExpresion(bin.Izquierda, esGlobal, nombresLocales);
                    RecolectarConstantesEnExpresion(bin.Derecha, esGlobal, nombresLocales);
                    break;
                case ExpresionLlamadaFuncion call:
                    foreach (var arg in call.Argumentos)
                        RecolectarConstantesEnExpresion(arg, esGlobal, nombresLocales);
                    break;
            }
        }

        // =====================================================================
        // GENERACION DE PROCEDIMIENTO PRINCIPAL (main) Y FUNCIONES (ACTIV)
        // =====================================================================
        private void EmitirProcedimientoPrincipal(List<SentenciaAst> sentenciasPrincipales, ResultadoCodigoObjeto resultado)
        {
            _funcionEnCompilacion = null;
            _offsetsLocalesRbp = null;

            _ensambladorBinario.DefinirEtiqueta("main");
            _ensambladorBinario.EmitirPush(RegistroX64.RBP, "Prologo main: guarda RBP anterior");
            _ensambladorBinario.EmitirMovRegReg(RegistroX64.RBP, RegistroX64.RSP, "Prologo main: establece marco de pila (Stack Frame)");
            _ensambladorBinario.EmitirPush(RegistroX64.RBX, "Respalda registro no volatil RBX (Windows x64 ABI)");
            _ensambladorBinario.EmitirPush(RegistroX64.RSI, "Respalda registro no volatil RSI y mantiene alineacion a 16 bytes");
            _ensambladorBinario.EmitirOperacionAluRegInmediato("sub", RegistroX64.RSP, 32, "Reserva 32 bytes de Shadow Space (Microsoft x64 ABI)");

            _registroMarcosDePilaResumen.Add("main: [rbp+8]=RetAddr | [rbp+0]=OldRBP | [rbp-8]=RBX | [rbp-16]=RSI | [rsp+0..31]=ShadowSpace (32 B) | Alineacion: 16 B");

            foreach (var sentencia in sentenciasPrincipales)
            {
                EmitirSentencia(sentencia, resultado);
            }

            SincronizarRegistrosAlFinDeBloque("Fin de main", resultado);
            _ensambladorBinario.DefinirEtiqueta("L_SALIDA_MAIN");
            _ensambladorBinario.EmitirOperacionAluRegReg("xor", RegistroX64.RCX, RegistroX64.RCX, "Codigo de salida 0 en RCX (1er parametro de ExitProcess; mantiene Shadow Space y alineacion 16 B)");
            _ensambladorBinario.EmitirLlamadaApiWindows("ExitProcess", "Finaliza el proceso nativo de Windows 11 (kernel32.dll)");
            _ensambladorBinario.EmitirOperacionAluRegInmediato("add", RegistroX64.RSP, 32, "Epilogo estructural (inalcanzable tras ExitProcess)");
            _ensambladorBinario.EmitirPop(RegistroX64.RSI, "Restaura RSI");
            _ensambladorBinario.EmitirPop(RegistroX64.RBX, "Restaura RBX");
            _ensambladorBinario.EmitirPop(RegistroX64.RBP, "Restaura RBP anterior");
            _ensambladorBinario.EmitirRet("Fin de main");
        }

        private void EmitirProcedimientoFuncion(DeclaracionFuncionAst funcion, ResultadoCodigoObjeto resultado)
        {
            string nombreAsmFuncion = NombreAsmFuncion(funcion.NombreFuncion);
            _funcionEnCompilacion = funcion.NombreFuncion;
            _offsetsLocalesRbp = new Dictionary<string, int>(StringComparer.Ordinal);

            // Recolectar parametros + declaraciones locales dentro de la funcion para asignar su Stack Frame [rbp - offset]
            var listaLocales = new List<Tuple<string, string, bool>>();
            foreach (var param in funcion.Parametros)
            {
                string tipoP = NormalizarTipoDato(param.TipoDato);
                _mapaTiposVariables[param.NombreParametro] = tipoP;
                listaLocales.Add(Tuple.Create(param.NombreParametro, tipoP, true));
            }
            RecolectarVariablesLocalesFuncion(funcion.Cuerpo, listaLocales);

            // [rbp - 8] = RBX guardado, [rbp - 16] = RSI guardado; locales empiezan en [rbp - 24]
            int offsetActualRbp = -24;
            foreach (var local in listaLocales)
            {
                if (_offsetsLocalesRbp.ContainsKey(local.Item1)) continue;
                _offsetsLocalesRbp[local.Item1] = offsetActualRbp;

                _asignacionesMemoria.Add(new AsignacionMemoriaVariable
                {
                    NombreSimbolo = local.Item1,
                    TipoDato = local.Item2,
                    Ambito = $"Funcion {funcion.NombreFuncion}",
                    Segmento = "Stack Frame",
                    UbicacionEnsamblador = $"[rbp - {Math.Abs(offsetActualRbp)}]",
                    DireccionVirtualOOffset = $"RBP - 0x{Math.Abs(offsetActualRbp):X2} ({offsetActualRbp} B)",
                    TamanoBytes = 8,
                    AlineacionBytes = 8,
                    Detalle = local.Item3
                        ? "Parametro formal recibido via ABI x64 y respaldado en Stack Frame"
                        : "Variable local asignada dinamicamente en el Stack Frame"
                });
                _descriptorDirecciones[local.Item1] = $"Stack Frame [rbp - {Math.Abs(offsetActualRbp)}]";
                offsetActualRbp -= 8;
            }

            int bytesLocales = _offsetsLocalesRbp.Count * 8;
            int bytesLocalesAlineados = ((bytesLocales + 15) / 16) * 16;
            int tamanoReservaPila = bytesLocalesAlineados + 32; // Locales alineados + 32 bytes Shadow Space

            _registroMarcosDePilaResumen.Add(
                $"{nombreAsmFuncion}: Locales={_offsetsLocalesRbp.Count} ({bytesLocales} B -> alineado a {bytesLocalesAlineados} B) + ShadowSpace (32 B) = sub rsp, {tamanoReservaPila}");

            _ensambladorBinario.DefinirEtiqueta(nombreAsmFuncion);
            _ensambladorBinario.EmitirPush(RegistroX64.RBP, $"Prologo {nombreAsmFuncion}: guarda RBP anterior");
            _ensambladorBinario.EmitirMovRegReg(RegistroX64.RBP, RegistroX64.RSP, $"Prologo {nombreAsmFuncion}: fija base del Stack Frame");
            _ensambladorBinario.EmitirPush(RegistroX64.RBX, "Respalda RBX (no volatil)");
            _ensambladorBinario.EmitirPush(RegistroX64.RSI, "Respalda RSI (alineacion 16 bytes)");
            _ensambladorBinario.EmitirOperacionAluRegInmediato("sub", RegistroX64.RSP, tamanoReservaPila,
                $"Reserva {bytesLocalesAlineados} B para locales + 32 B de Shadow Space");

            // Guardar los parametros recibidos por ABI x64 (RCX, RDX, R8, R9) en sus slots [rbp - offset]
            for (int i = 0; i < funcion.Parametros.Count && i < RegistrosParametrosAbiWindowsX64.Length; i++)
            {
                string nombreParam = funcion.Parametros[i].NombreParametro;
                int offRbp = _offsetsLocalesRbp[nombreParam];
                RegistroX64 regAbi = RegistrosParametrosAbiWindowsX64[i];
                _ensambladorBinario.EmitirMovPilaRbpDesdeReg(offRbp, regAbi,
                    $"Almacena parametro #{i + 1} ('{nombreParam}') recibido en {regAbi} dentro del Stack Frame");
            }

            foreach (var sentencia in funcion.Cuerpo)
            {
                EmitirSentencia(sentencia, resultado);
            }

            SincronizarRegistrosAlFinDeBloque($"Fin de funcion {funcion.NombreFuncion}", resultado);
            string etiquetaEpilogoFn = $"L_FIN_{nombreAsmFuncion}";
            _ensambladorBinario.DefinirEtiqueta(etiquetaEpilogoFn);
            _ensambladorBinario.EmitirOperacionAluRegInmediato("add", RegistroX64.RSP, tamanoReservaPila, $"Epilogo {nombreAsmFuncion}: libera marco local y Shadow Space");
            _ensambladorBinario.EmitirPop(RegistroX64.RSI, "Restaura RSI");
            _ensambladorBinario.EmitirPop(RegistroX64.RBX, "Restaura RBX");
            _ensambladorBinario.EmitirPop(RegistroX64.RBP, "Restaura RBP");
            _ensambladorBinario.EmitirRet($"Retorna de '{funcion.NombreFuncion}' (resultado en RAX)");

            _funcionEnCompilacion = null;
            _offsetsLocalesRbp = null;
        }

        private void RecolectarVariablesLocalesFuncion(List<SentenciaAst> sentencias, List<Tuple<string, string, bool>> locales)
        {
            if (sentencias == null) return;
            foreach (var sent in sentencias)
            {
                if (sent is SentenciaDeclaracion dec)
                {
                    locales.Add(Tuple.Create(dec.NombreVariable, NormalizarTipoDato(dec.TipoDato), false));
                }
                else if (sent is SentenciaSi si)
                {
                    RecolectarVariablesLocalesFuncion(si.BloqueVerdadero, locales);
                    RecolectarVariablesLocalesFuncion(si.BloqueSino, locales);
                }
                else if (sent is SentenciaCiclo ciclo)
                {
                    if (ciclo.Inicializacion != null)
                        RecolectarVariablesLocalesFuncion(new List<SentenciaAst> { ciclo.Inicializacion }, locales);
                    RecolectarVariablesLocalesFuncion(ciclo.Cuerpo, locales);
                }
                else if (sent is SentenciaMientras mts)
                {
                    RecolectarVariablesLocalesFuncion(mts.Cuerpo, locales);
                }
            }
        }

        // =====================================================================
        // EMISION DE SENTENCIAS Y EXPRESIONES A x86-64
        // =====================================================================
        private void EmitirSentencia(SentenciaAst sentencia, ResultadoCodigoObjeto resultado)
        {
            if (sentencia == null) return;

            if (sentencia is SentenciaDeclaracion decl)
            {
                if (decl.ExpresionInicial != null)
                {
                    EmitirAsignacionAVariable(decl.NombreVariable, decl.ExpresionInicial, $"{decl.TipoDato} {decl.NombreVariable} = ...", resultado);
                }
                return;
            }

            if (sentencia is SentenciaAsignacion asig)
            {
                EmitirAsignacionAVariable(asig.NombreVariable, asig.ExpresionValor, $"{asig.NombreVariable} = ...", resultado);
                return;
            }

            if (sentencia is SentenciaSalidaVa va)
            {
                string tipoExpr = InferirTipoExpresion(va.ExpresionAMostrar);
                if (tipoExpr == "FLOT")
                {
                    EvaluarExpresionFlotanteEnXmm0(va.ExpresionAMostrar, "VA (FLOT)", resultado);
                    _ensambladorBinario.EmitirLlamadaProcedimiento("_imprimir_flotante", "Imprime numero flotante (XMM0) en consola Windows 11");
                }
                else
                {
                    EvaluarExpresionEnteraEnRegistro(va.ExpresionAMostrar, RegistroX64.RCX, "VA (...)", resultado);
                    if (tipoExpr == "MTX" || tipoExpr == "PTX")
                        _ensambladorBinario.EmitirLlamadaProcedimiento("_imprimir_cadena", "Imprime cadena o caracter apuntado por RCX en consola Windows 11");
                    else if (tipoExpr == "LOGI")
                        _ensambladorBinario.EmitirLlamadaProcedimiento("_imprimir_booleano", "Imprime valor booleano (LEG/MENT) en consola Windows 11");
                    else
                        _ensambladorBinario.EmitirLlamadaProcedimiento("_imprimir_entero", "Convierte entero 64 bits en RCX a texto y lo imprime");
                }
                SincronizarRegistrosAlFinDeBloque("Post-llamada VA", resultado);
                return;
            }

            if (sentencia is SentenciaEntradaViene viene)
            {
                string tipoVar = _mapaTiposVariables.TryGetValue(viene.NombreVariable, out string tv) ? tv : "COMP";
                if (tipoVar == "MTX")
                {
                    string etqBuf = AsegurarBufferEntradaParaVariable(viene.NombreVariable);
                    _ensambladorBinario.EmitirLeaRegDesdeDatoGlobal(RegistroX64.RCX, etqBuf, $"Pasa buffer dedicado [{etqBuf}] en RCX para leer cadena '{viene.NombreVariable}'");
                    _ensambladorBinario.EmitirLlamadaProcedimiento("_leer_cadena", $"Lee cadena de texto desde teclado (ReadFile) para '{viene.NombreVariable}'");
                    EmitirGuardarRegistroEnVariable(viene.NombreVariable, RegistroX64.RAX, $"Guarda puntero a cadena leida en '{viene.NombreVariable}'");
                }
                else if (tipoVar == "PTX")
                {
                    string etqBuf = AsegurarBufferEntradaParaVariable(viene.NombreVariable);
                    _ensambladorBinario.EmitirLeaRegDesdeDatoGlobal(RegistroX64.RCX, etqBuf, $"Pasa buffer dedicado [{etqBuf}] en RCX para leer caracter '{viene.NombreVariable}'");
                    _ensambladorBinario.EmitirLlamadaProcedimiento("_leer_caracter", $"Lee caracter desde teclado (ReadFile) para '{viene.NombreVariable}'");
                    EmitirGuardarRegistroEnVariable(viene.NombreVariable, RegistroX64.RAX, $"Guarda puntero al caracter leido en '{viene.NombreVariable}'");
                }
                else if (tipoVar == "FLOT")
                {
                    _ensambladorBinario.EmitirLlamadaProcedimiento("_leer_flotante", $"Lee numero decimal FLOT desde teclado (ReadFile) para '{viene.NombreVariable}'");
                    EmitirGuardarRegistroEnVariable(viene.NombreVariable, RegistroX64.RAX, $"Guarda bits IEEE-754 leidos en '{viene.NombreVariable}'");
                }
                else if (tipoVar == "LOGI")
                {
                    _ensambladorBinario.EmitirLlamadaProcedimiento("_leer_booleano", $"Lee valor logico LEG/MENT desde teclado (ReadFile) para '{viene.NombreVariable}'");
                    EmitirGuardarRegistroEnVariable(viene.NombreVariable, RegistroX64.RAX, $"Guarda booleano leido (1=LEG, 0=MENT) en '{viene.NombreVariable}'");
                }
                else
                {
                    _ensambladorBinario.EmitirLlamadaProcedimiento("_leer_entero", $"Lee entero COMP desde teclado (ReadFile) para '{viene.NombreVariable}'");
                    EmitirGuardarRegistroEnVariable(viene.NombreVariable, RegistroX64.RAX, $"Guarda entero leido desde teclado en '{viene.NombreVariable}'");
                }
                SincronizarRegistrosAlFinDeBloque("Post-llamada VIENE", resultado);
                return;
            }

            if (sentencia is SentenciaSi si)
            {
                int idSi = ++_contadorEtiquetasInternas;
                string etiquetaSino = $"L_SINO_{idSi}";
                string etiquetaFinSi = $"L_FIN_SI_{idSi}";
                bool tieneSino = si.BloqueSino != null && si.BloqueSino.Count > 0;

                RegistroX64 regCond = EvaluarExpresionEnteraEnRegistro(si.Condicion, null, $"SI #{idSi}", resultado);
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", regCond, 0, $"Evalua condicion de SI #{idSi} (0 = MENT/Falso)");
                _ensambladorBinario.EmitirSaltoCondicional("je", tieneSino ? etiquetaSino : etiquetaFinSi,
                    tieneSino ? "Si la condicion es falsa, salta al bloque SINO" : "Si la condicion es falsa, omite el bloque SI");
                SincronizarRegistrosAlFinDeBloque($"Inicio rama SI #{idSi}", resultado);

                foreach (var s in si.BloqueVerdadero) EmitirSentencia(s, resultado);

                if (tieneSino)
                {
                    SincronizarRegistrosAlFinDeBloque($"Fin rama SI #{idSi}", resultado);
                    _ensambladorBinario.EmitirSaltoIncondicional(etiquetaFinSi, "Termina bloque SI y salta despues de SINO");
                    _ensambladorBinario.DefinirEtiqueta(etiquetaSino);
                    foreach (var s in si.BloqueSino) EmitirSentencia(s, resultado);
                }

                SincronizarRegistrosAlFinDeBloque($"Fin SI/SINO #{idSi}", resultado);
                _ensambladorBinario.DefinirEtiqueta(etiquetaFinSi);
                return;
            }

            if (sentencia is SentenciaCiclo ciclo)
            {
                int idCiclo = ++_contadorEtiquetasInternas;
                string etqCond = $"L_CICLO_COND_{idCiclo}";
                string etqFin = $"L_CICLO_FIN_{idCiclo}";

                if (ciclo.Inicializacion != null) EmitirSentencia(ciclo.Inicializacion, resultado);
                SincronizarRegistrosAlFinDeBloque($"Inicio CICLO #{idCiclo}", resultado);

                _ensambladorBinario.DefinirEtiqueta(etqCond);
                if (ciclo.Condicion != null)
                {
                    RegistroX64 regCond = EvaluarExpresionEnteraEnRegistro(ciclo.Condicion, null, $"Condicion CICLO #{idCiclo}", resultado);
                    _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", regCond, 0, $"Comprueba condicion de permanencia del CICLO #{idCiclo}");
                    _ensambladorBinario.EmitirSaltoCondicional("je", etqFin, "Si es falsa, sale del CICLO");
                }
                SincronizarRegistrosAlFinDeBloque($"Cuerpo CICLO #{idCiclo}", resultado);

                _pilaEtiquetasSalidaCiclo.Push(etqFin);
                foreach (var s in ciclo.Cuerpo) EmitirSentencia(s, resultado);
                _pilaEtiquetasSalidaCiclo.Pop();

                if (ciclo.Incremento != null) EmitirSentencia(ciclo.Incremento, resultado);
                SincronizarRegistrosAlFinDeBloque($"Retorno CICLO #{idCiclo}", resultado);
                _ensambladorBinario.EmitirSaltoIncondicional(etqCond, $"Regresa a reevaluar la condicion del CICLO #{idCiclo}");
                _ensambladorBinario.DefinirEtiqueta(etqFin);
                return;
            }

            if (sentencia is SentenciaMientras mts)
            {
                int idMts = ++_contadorEtiquetasInternas;
                string etqCond = $"L_MTS_COND_{idMts}";
                string etqFin = $"L_MTS_FIN_{idMts}";

                SincronizarRegistrosAlFinDeBloque($"Inicio MTS #{idMts}", resultado);
                _ensambladorBinario.DefinirEtiqueta(etqCond);
                RegistroX64 regCond = EvaluarExpresionEnteraEnRegistro(mts.Condicion, null, $"Condicion MTS #{idMts}", resultado);
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", regCond, 0, $"Comprueba condicion del ciclo MTS #{idMts}");
                _ensambladorBinario.EmitirSaltoCondicional("je", etqFin, "Si es falsa, termina MTS");
                SincronizarRegistrosAlFinDeBloque($"Cuerpo MTS #{idMts}", resultado);

                _pilaEtiquetasSalidaCiclo.Push(etqFin);
                foreach (var s in mts.Cuerpo) EmitirSentencia(s, resultado);
                _pilaEtiquetasSalidaCiclo.Pop();

                SincronizarRegistrosAlFinDeBloque($"Retorno MTS #{idMts}", resultado);
                _ensambladorBinario.EmitirSaltoIncondicional(etqCond, $"Vuelve a evaluar condicion MTS #{idMts}");
                _ensambladorBinario.DefinirEtiqueta(etqFin);
                return;
            }

            if (sentencia is SentenciaDeten)
            {
                if (_pilaEtiquetasSalidaCiclo.Count > 0)
                {
                    _ensambladorBinario.EmitirSaltoIncondicional(_pilaEtiquetasSalidaCiclo.Peek(), "DETEN: interrumpe el ciclo actual");
                }
                return;
            }

            if (sentencia is SentenciaRetornoDevo devo)
            {
                if (devo.ExpresionRetorno != null)
                {
                    string tipoRet = _funcionEnCompilacion != null && _mapaTipoRetornoFunciones.TryGetValue(_funcionEnCompilacion, out string tr)
                        ? tr : InferirTipoExpresion(devo.ExpresionRetorno);

                    if (tipoRet == "FLOT")
                    {
                        EvaluarExpresionFlotanteEnXmm0(devo.ExpresionRetorno, "DEVO (FLOT)", resultado);
                        _ensambladorBinario.EmitirMovqRegDesdeXmm(RegistroX64.RAX, RegistroFlotanteX64.XMM0, "Copia bits de retorno flotante a RAX");
                    }
                    else
                    {
                        EvaluarExpresionEnteraEnRegistro(devo.ExpresionRetorno, RegistroX64.RAX, "DEVO", resultado);
                    }
                }
                if (_funcionEnCompilacion != null)
                {
                    _ensambladorBinario.EmitirSaltoIncondicional($"L_FIN_{NombreAsmFuncion(_funcionEnCompilacion)}", "Salta al epilogo de la funcion (DEVO)");
                }
                else
                {
                    _ensambladorBinario.EmitirSaltoIncondicional("L_SALIDA_MAIN", "Finaliza main");
                }
                return;
            }

            if (sentencia is SentenciaLlamadaSuelta llamadaSuelta)
            {
                EmitirInvocacionFuncion(llamadaSuelta.NombreFuncion, llamadaSuelta.Argumentos, resultado);
                SincronizarRegistrosAlFinDeBloque($"Post-llamada {llamadaSuelta.NombreFuncion}", resultado);
            }
        }

        private void EmitirAsignacionAVariable(string nombreVariable, ExpresionAst expresion, string contexto, ResultadoCodigoObjeto resultado)
        {
            string tipoVar = _mapaTiposVariables.TryGetValue(nombreVariable, out string t) ? t : InferirTipoExpresion(expresion);
            if (tipoVar == "FLOT")
            {
                EvaluarExpresionFlotanteEnXmm0(expresion, contexto, resultado);
                _ensambladorBinario.EmitirMovqRegDesdeXmm(RegistroX64.RAX, RegistroFlotanteX64.XMM0, $"Prepara valor flotante de '{nombreVariable}' en RAX");
                EmitirGuardarRegistroEnVariable(nombreVariable, RegistroX64.RAX, $"Almacena valor flotante en '{nombreVariable}'");
            }
            else
            {
                RegistroX64 regValor = EvaluarExpresionEnteraEnRegistro(expresion, null, contexto, resultado);
                EmitirGuardarRegistroEnVariable(nombreVariable, regValor, $"Almacena resultado en '{nombreVariable}'");
                // Actualizar descriptor de registro indicando que ahora ese registro contiene a esta variable
                var desc = _bancoRegistros.FirstOrDefault(r => r.Nombre == regValor.ToString());
                if (desc != null && !desc.EsReservado)
                {
                    desc.VariableAlojada = nombreVariable;
                    desc.Estado = "Ocupado";
                    _descriptorDirecciones[nombreVariable] = $"Registro {desc.Nombre} y {ObtenerUbicacionMemoriaLegible(nombreVariable)}";
                }
            }
        }

        private RegistroX64 EvaluarExpresionEnteraEnRegistro(ExpresionAst expr, RegistroX64? registroForzado, string contexto, ResultadoCodigoObjeto resultado, HashSet<string> registrosExcluidos = null)
        {
            string prefNombre = registroForzado?.ToString();

            if (expr is ExpresionLiteralEntero litEnt)
            {
                RegistroX64 reg = SolicitarRegistroEntero($"const_{litEnt.Valor}", contexto, resultado, prefNombre, registrosExcluidos);
                _ensambladorBinario.EmitirMovRegInmediato(reg, litEnt.Valor, $"Carga constante entera {litEnt.Valor} en {reg}");
                return reg;
            }

            if (expr is ExpresionLiteralBooleano litBool)
            {
                long val = litBool.Valor ? 1 : 0;
                RegistroX64 reg = SolicitarRegistroEntero(litBool.Valor ? "LEG" : "MENT", contexto, resultado, prefNombre, registrosExcluidos);
                _ensambladorBinario.EmitirMovRegInmediato(reg, val, $"Carga constante booleana {(litBool.Valor ? "LEG (1)" : "MENT (0)")} en {reg}");
                return reg;
            }

            if (expr is ExpresionLiteralCadena litCad)
            {
                string etq = RegistrarCadenaEnData(litCad.ValorConComillas);
                RegistroX64 reg = SolicitarRegistroEntero(etq, contexto, resultado, prefNombre, registrosExcluidos);
                _ensambladorBinario.EmitirLeaRegDesdeDatoGlobal(reg, etq, $"Carga direccion RIP-relativa de {litCad.ValorConComillas} en {reg}");
                return reg;
            }

            if (expr is ExpresionLiteralFlotante litFlot)
            {
                RegistroX64 reg = SolicitarRegistroEntero($"int_{(long)litFlot.Valor}", contexto, resultado, prefNombre, registrosExcluidos);
                _ensambladorBinario.EmitirMovRegInmediato(reg, (long)litFlot.Valor, $"Carga parte entera {(long)litFlot.Valor} en {reg}");
                return reg;
            }

            if (expr is ExpresionVariable varExpr)
            {
                // Revisar si la variable ya esta viva en un registro permitido (reutilizacion real)
                var regExistente = _bancoRegistros.FirstOrDefault(r =>
                    !r.EsReservado && !r.EsFlotante && r.VariableAlojada == varExpr.NombreVariable &&
                    (registrosExcluidos == null || !registrosExcluidos.Contains(r.Nombre)));
                if (regExistente != null && (registroForzado == null || regExistente.Nombre == prefNombre))
                {
                    return SolicitarRegistroEntero(varExpr.NombreVariable, contexto, resultado, regExistente.Nombre, registrosExcluidos);
                }

                RegistroX64 reg = SolicitarRegistroEntero(varExpr.NombreVariable, contexto, resultado, prefNombre, registrosExcluidos);
                EmitirCargarVariableEnRegistro(reg, varExpr.NombreVariable, $"Carga variable '{varExpr.NombreVariable}' en {reg}");
                return reg;
            }

            if (expr is ExpresionLlamadaFuncion llamada)
            {
                EmitirInvocacionFuncion(llamada.NombreFuncion, llamada.Argumentos, resultado);
                RegistroX64 destino = registroForzado ?? RegistroX64.RAX;
                if (destino != RegistroX64.RAX)
                {
                    _ensambladorBinario.EmitirMovRegReg(destino, RegistroX64.RAX, $"Transfiere retorno de {llamada.NombreFuncion} desde RAX a {destino}");
                }
                return destino;
            }

            if (expr is ExpresionUnaria unaria)
            {
                RegistroX64 reg = EvaluarExpresionEnteraEnRegistro(unaria.Operando, registroForzado, contexto, resultado);
                if (unaria.Operador == "-")
                {
                    _ensambladorBinario.EmitirUnariaReg("neg", reg, $"Niega aritmeticamente el valor en {reg}");
                }
                else if (unaria.Operador == "NAH")
                {
                    _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", reg, 0, $"Evalua negacion logica NAH sobre {reg}");
                    _ensambladorBinario.EmitirSetCcYExtender("sete", reg, "1 si era MENT (0), 0 si era LEG (1)", $"Extiende resultado booleano a 64 bits en {reg}");
                }
                MarcarRegistroComoTemporal(reg, "temp_unaria");
                return reg;
            }

            if (expr is ExpresionBinaria binaria)
            {
                // Si alguno de los operandos es FLOT en una comparacion relacional, usar SSE2 ucomisd
                if (EsOperadorRelacional(binaria.Operador) && (InferirTipoExpresion(binaria.Izquierda) == "FLOT" || InferirTipoExpresion(binaria.Derecha) == "FLOT"))
                {
                    EvaluarExpresionFlotanteEnXmm0(binaria.Izquierda, contexto, resultado);
                    _ensambladorBinario.EmitirMovqRegDesdeXmm(RegistroX64.RAX, RegistroFlotanteX64.XMM0, "Respalda operando izquierdo flotante en pila");
                    _ensambladorBinario.EmitirPush(RegistroX64.RAX, "Empuja operando izquierdo flotante");
                    _ensambladorBinario.EmitirPush(RegistroX64.RAX, "Mantiene alineacion a 16 bytes en la pila");

                    EvaluarExpresionFlotanteEnXmm0(binaria.Derecha, contexto, resultado);
                    _ensambladorBinario.EmitirMovqRegDesdeXmm(RegistroX64.RDX, RegistroFlotanteX64.XMM0, "Mueve operando derecho flotante a RDX");
                    _ensambladorBinario.EmitirMovqXmmDesdeReg(RegistroFlotanteX64.XMM1, RegistroX64.RDX, "Coloca operando derecho en XMM1");
                    _ensambladorBinario.EmitirPop(RegistroX64.RAX, "Libera relleno de alineacion");
                    _ensambladorBinario.EmitirPop(RegistroX64.RAX, "Recupera operando izquierdo flotante");
                    _ensambladorBinario.EmitirMovqXmmDesdeReg(RegistroFlotanteX64.XMM0, RegistroX64.RAX, "Coloca operando izquierdo en XMM0");

                    _ensambladorBinario.EmitirUcomisd(RegistroFlotanteX64.XMM0, RegistroFlotanteX64.XMM1, $"Compara flotantes XMM0 {binaria.Operador} XMM1");
                    RegistroX64 regRes = SolicitarRegistroEntero("cmp_flot", contexto, resultado, prefNombre);
                    string setFlot = ObtenerSetCcFlotante(binaria.Operador);
                    _ensambladorBinario.EmitirSetCcYExtender(setFlot, regRes, $"Resultado relacional flotante ({binaria.Operador})", $"Extiende resultado a 64 bits en {regRes}");
                    return regRes;
                }

                // Evaluar operando izquierdo y guardarlo en pila si el derecho es compuesto (evita cualquier colision de registros!)
                RegistroX64 regIzq = EvaluarExpresionEnteraEnRegistro(binaria.Izquierda, null, contexto, resultado);
                bool derechaEsSimple = binaria.Derecha is ExpresionLiteralEntero || binaria.Derecha is ExpresionLiteralBooleano || binaria.Derecha is ExpresionVariable;

                RegistroX64 regDer;
                if (derechaEsSimple)
                {
                    var excluidos = new HashSet<string> { regIzq.ToString() };
                    if (binaria.Operador == "/") { excluidos.Add("RAX"); excluidos.Add("RDX"); }
                    if (binaria.Operador == "^" || binaria.Operador == "ALA") { excluidos.Add("RAX"); excluidos.Add("RCX"); }
                    regDer = EvaluarExpresionEnteraEnRegistro(binaria.Derecha, null, contexto, resultado, excluidos);
                    if (regDer == regIzq)
                    {
                        RegistroX64 regCopia = SolicitarRegistroEntero("op_der", contexto, resultado, null, excluidos);
                        _ensambladorBinario.EmitirMovRegReg(regCopia, regDer, $"Copia operando derecho a {regCopia}");
                        regDer = regCopia;
                    }
                }
                else
                {
                    // Empujar regIzq (en par para mantener alineacion a 16 bytes durante posibles llamadas dentro de Derecha)
                    _ensambladorBinario.EmitirPush(regIzq, $"Respalda operando izquierdo ({regIzq}) en pila");
                    _ensambladorBinario.EmitirPush(regIzq, "Mantiene alineacion a 16 bytes");
                    LiberarRegistroEspecifico(regIzq);

                    regDer = EvaluarExpresionEnteraEnRegistro(binaria.Derecha, null, contexto, resultado);
                    var excluidos = new HashSet<string> { regDer.ToString() };
                    regIzq = SolicitarRegistroEntero("op_izq", contexto, resultado, null, excluidos);
                    _ensambladorBinario.EmitirPop(regIzq, "Libera relleno de alineacion");
                    _ensambladorBinario.EmitirPop(regIzq, $"Recupera operando izquierdo en {regIzq}");
                }

                RegistroX64 regFinal = AplicarOperacionBinariaEntera(binaria.Operador, regIzq, regDer, registroForzado, contexto, resultado);
                LiberarRegistroEspecifico(regDer);
                MarcarRegistroComoTemporal(regFinal, $"res_{binaria.Operador}");
                return regFinal;
            }

            RegistroX64 regCero = SolicitarRegistroEntero("cero", contexto, resultado, prefNombre);
            _ensambladorBinario.EmitirOperacionAluRegReg("xor", regCero, regCero, "Inicializa en 0");
            return regCero;
        }

        private RegistroX64 AplicarOperacionBinariaEntera(string operador, RegistroX64 regIzq, RegistroX64 regDer, RegistroX64? registroForzado, string contexto, ResultadoCodigoObjeto resultado)
        {
            if (operador == "/")
            {
                // idiv requiere dividendo en RAX, cqo (RDX:RAX), divisor en otro registro distinto de RAX/RDX (ej. R10)
                if (regDer == RegistroX64.RAX || regDer == RegistroX64.RDX)
                {
                    _ensambladorBinario.EmitirMovRegReg(RegistroX64.R10, regDer, $"Mueve divisor a R10 para liberar RAX/RDX");
                    regDer = RegistroX64.R10;
                }
                if (regIzq != RegistroX64.RAX)
                {
                    _ensambladorBinario.EmitirMovRegReg(RegistroX64.RAX, regIzq, $"Carga dividendo en RAX para idiv");
                }
                _ensambladorBinario.EmitirCqo("Extiende signo de RAX a RDX:RAX (requerido en 64 bits)");
                _ensambladorBinario.EmitirUnariaReg("idiv", regDer, $"Divide RDX:RAX entre {regDer} (cociente en RAX)");
                if (registroForzado.HasValue && registroForzado.Value != RegistroX64.RAX)
                {
                    _ensambladorBinario.EmitirMovRegReg(registroForzado.Value, RegistroX64.RAX, $"Mueve cociente a {registroForzado.Value}");
                    return registroForzado.Value;
                }
                return RegistroX64.RAX;
            }

            if (operador == "^" || operador == "ALA")
            {
                // Bucle entero de potencia: resultado en RAX = 1, base en R10, exponente en RCX
                int idPot = ++_contadorEtiquetasInternas;
                string etqLoop = $"L_POT_LOOP_{idPot}";
                string etqFin = $"L_POT_FIN_{idPot}";

                if (regDer == RegistroX64.R10)
                {
                    _ensambladorBinario.EmitirMovRegReg(RegistroX64.R11, regDer, "Mueve exponente a R11");
                    regDer = RegistroX64.R11;
                }
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.R10, regIzq, "Base de potencia en R10");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RCX, regDer, "Exponente de potencia en RCX");
                _ensambladorBinario.EmitirMovRegInmediato(RegistroX64.RAX, 1, "Acumulador de potencia RAX = 1");
                _ensambladorBinario.DefinirEtiqueta(etqLoop);
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", RegistroX64.RCX, 0, "Verifica si quedan multiplicaciones");
                _ensambladorBinario.EmitirSaltoCondicional("jle", etqFin, "Si exponente <= 0 termina potencia");
                _ensambladorBinario.EmitirOperacionAluRegReg("imul", RegistroX64.RAX, RegistroX64.R10, "RAX = RAX * base");
                _ensambladorBinario.EmitirUnariaReg("dec", RegistroX64.RCX, "Decrementa exponente");
                _ensambladorBinario.EmitirSaltoIncondicional(etqLoop, "Siguiente iteracion de potencia");
                _ensambladorBinario.DefinirEtiqueta(etqFin);

                if (registroForzado.HasValue && registroForzado.Value != RegistroX64.RAX)
                {
                    _ensambladorBinario.EmitirMovRegReg(registroForzado.Value, RegistroX64.RAX, $"Mueve potencia a {registroForzado.Value}");
                    return registroForzado.Value;
                }
                return RegistroX64.RAX;
            }

            switch (operador)
            {
                case "+":
                    _ensambladorBinario.EmitirOperacionAluRegReg("add", regIzq, regDer, $"Suma {regIzq} = {regIzq} + {regDer}");
                    break;
                case "-":
                    _ensambladorBinario.EmitirOperacionAluRegReg("sub", regIzq, regDer, $"Resta {regIzq} = {regIzq} - {regDer}");
                    break;
                case "*":
                    _ensambladorBinario.EmitirOperacionAluRegReg("imul", regIzq, regDer, $"Multiplica {regIzq} = {regIzq} * {regDer}");
                    break;
                case "TMB":
                    _ensambladorBinario.EmitirOperacionAluRegReg("and", regIzq, regDer, $"Conjuncion logica TMB ({regIzq} AND {regDer})");
                    break;
                case "OLO":
                    _ensambladorBinario.EmitirOperacionAluRegReg("or", regIzq, regDer, $"Disyuncion logica OLO ({regIzq} OR {regDer})");
                    break;
                case ">":
                case ">=":
                case "<":
                case "<=":
                case "==":
                case "><":
                    string setCc = ObtenerSetCcEntero(operador);
                    _ensambladorBinario.EmitirOperacionAluRegReg("cmp", regIzq, regDer, $"Compara {regIzq} {operador} {regDer}");
                    _ensambladorBinario.EmitirSetCcYExtender(setCc, regIzq, $"Coloca 1 (LEG) si se cumple '{operador}', 0 (MENT) si no", $"Extiende resultado logico a 64 bits en {regIzq}");
                    break;
            }

            if (registroForzado.HasValue && registroForzado.Value != regIzq)
            {
                _ensambladorBinario.EmitirMovRegReg(registroForzado.Value, regIzq, $"Mueve resultado a registro requerido {registroForzado.Value}");
                LiberarRegistroEspecifico(regIzq);
                return registroForzado.Value;
            }
            return regIzq;
        }

        private void EvaluarExpresionFlotanteEnXmm0(ExpresionAst expr, string contexto, ResultadoCodigoObjeto resultado)
        {
            if (expr is ExpresionLiteralFlotante litFlot)
            {
                string etq = RegistrarConstanteFlotanteEnData(litFlot.Valor);
                _ensambladorBinario.EmitirMovsdDesdeDatoGlobal(RegistroFlotanteX64.XMM0, etq, $"Carga constante flotante {litFlot.Valor} en XMM0");
                RegistrarUsoFlotante("XMM0", litFlot.Valor.ToString(CultureInfo.InvariantCulture), contexto, resultado);
                return;
            }

            if (expr is ExpresionLiteralEntero litEnt)
            {
                _ensambladorBinario.EmitirMovRegInmediato(RegistroX64.RAX, litEnt.Valor, $"Carga entero {litEnt.Valor} para convertir a FLOT");
                _ensambladorBinario.EmitirCvtsi2sd(RegistroFlotanteX64.XMM0, RegistroX64.RAX, "Convierte entero de 64 bits a flotante SSE2 en XMM0");
                RegistrarUsoFlotante("XMM0", litEnt.Valor.ToString(), contexto, resultado);
                return;
            }

            if (expr is ExpresionVariable varExpr)
            {
                string tipoVar = _mapaTiposVariables.TryGetValue(varExpr.NombreVariable, out string tv) ? tv : "COMP";
                EmitirCargarVariableEnRegistro(RegistroX64.RAX, varExpr.NombreVariable, $"Carga variable '{varExpr.NombreVariable}' en RAX");
                if (tipoVar == "FLOT")
                {
                    _ensambladorBinario.EmitirMovqXmmDesdeReg(RegistroFlotanteX64.XMM0, RegistroX64.RAX, $"Transfiere bits flotantes de '{varExpr.NombreVariable}' a XMM0");
                }
                else
                {
                    _ensambladorBinario.EmitirCvtsi2sd(RegistroFlotanteX64.XMM0, RegistroX64.RAX, $"Convierte variable entera '{varExpr.NombreVariable}' a FLOT en XMM0");
                }
                RegistrarUsoFlotante("XMM0", varExpr.NombreVariable, contexto, resultado);
                return;
            }

            if (expr is ExpresionLlamadaFuncion call)
            {
                EmitirInvocacionFuncion(call.NombreFuncion, call.Argumentos, resultado);
                string tipoRet = _mapaTipoRetornoFunciones.TryGetValue(call.NombreFuncion, out string tr) ? tr : "COMP";
                if (tipoRet != "FLOT")
                {
                    _ensambladorBinario.EmitirCvtsi2sd(RegistroFlotanteX64.XMM0, RegistroX64.RAX, "Convierte retorno entero a FLOT en XMM0");
                }
                RegistrarUsoFlotante("XMM0", call.NombreFuncion + "(...)", contexto, resultado);
                return;
            }

            if (expr is ExpresionBinaria bin)
            {
                EvaluarExpresionFlotanteEnXmm0(bin.Izquierda, contexto, resultado);
                _ensambladorBinario.EmitirMovqRegDesdeXmm(RegistroX64.RAX, RegistroFlotanteX64.XMM0, "Respalda operando izquierdo flotante");
                _ensambladorBinario.EmitirPush(RegistroX64.RAX, "Empuja operando izquierdo flotante en pila");
                _ensambladorBinario.EmitirPush(RegistroX64.RAX, "Mantiene alineacion a 16 bytes");

                EvaluarExpresionFlotanteEnXmm0(bin.Derecha, contexto, resultado);
                _ensambladorBinario.EmitirMovqRegDesdeXmm(RegistroX64.RDX, RegistroFlotanteX64.XMM0, "Mueve operando derecho flotante a RDX");
                _ensambladorBinario.EmitirMovqXmmDesdeReg(RegistroFlotanteX64.XMM1, RegistroX64.RDX, "Coloca operando derecho en XMM1");
                RegistrarUsoFlotante("XMM1", "op_der_flot", contexto, resultado);

                _ensambladorBinario.EmitirPop(RegistroX64.RAX, "Libera relleno de alineacion");
                _ensambladorBinario.EmitirPop(RegistroX64.RAX, "Recupera operando izquierdo flotante");
                _ensambladorBinario.EmitirMovqXmmDesdeReg(RegistroFlotanteX64.XMM0, RegistroX64.RAX, "Restaura operando izquierdo en XMM0");

                string mnem = bin.Operador == "+" ? "addsd" : bin.Operador == "-" ? "subsd" : bin.Operador == "*" ? "mulsd" : "divsd";
                _ensambladorBinario.EmitirOperacionSse2(mnem, RegistroFlotanteX64.XMM0, RegistroFlotanteX64.XMM1, $"Operacion flotante SSE2: XMM0 = XMM0 {bin.Operador} XMM1");
                return;
            }

            // Respaldo: evaluar como entero y convertir
            RegistroX64 reg = EvaluarExpresionEnteraEnRegistro(expr, RegistroX64.RAX, contexto, resultado);
            _ensambladorBinario.EmitirCvtsi2sd(RegistroFlotanteX64.XMM0, reg, "Convierte resultado a flotante en XMM0");
        }

        private void EmitirInvocacionFuncion(string nombreFuncion, List<ExpresionAst> argumentos, ResultadoCodigoObjeto resultado)
        {
            int cantidadArgs = Math.Min(argumentos.Count, RegistrosParametrosAbiWindowsX64.Length);

            // Evaluar cada argumento y empujarlo en pila primero para evitar sobreescribir RCX/RDX/R8/R9 al evaluar argumentos compuestos
            int pushesNecesarios = cantidadArgs;
            bool rellenoImpar = (pushesNecesarios % 2) != 0;
            if (rellenoImpar)
            {
                _ensambladorBinario.EmitirPush(RegistroX64.RAX, "Relleno de alineacion a 16 bytes antes de argumentos");
            }

            for (int i = cantidadArgs - 1; i >= 0; i--)
            {
                string tipoArg = InferirTipoExpresion(argumentos[i]);
                if (tipoArg == "FLOT")
                {
                    EvaluarExpresionFlotanteEnXmm0(argumentos[i], $"Arg #{i + 1} de {nombreFuncion}", resultado);
                    _ensambladorBinario.EmitirMovqRegDesdeXmm(RegistroX64.RAX, RegistroFlotanteX64.XMM0, $"Prepara argumento flotante #{i + 1}");
                    _ensambladorBinario.EmitirPush(RegistroX64.RAX, $"Respalda argumento #{i + 1} en pila");
                }
                else
                {
                    RegistroX64 regArg = EvaluarExpresionEnteraEnRegistro(argumentos[i], RegistroX64.RAX, $"Arg #{i + 1} de {nombreFuncion}", resultado);
                    _ensambladorBinario.EmitirPush(regArg, $"Respalda argumento #{i + 1} en pila");
                }
            }

            // Desapilar en los registros oficiales Microsoft x64 ABI: RCX, RDX, R8, R9
            for (int i = 0; i < cantidadArgs; i++)
            {
                RegistroX64 regParam = RegistrosParametrosAbiWindowsX64[i];
                _ensambladorBinario.EmitirPop(regParam, $"Coloca argumento #{i + 1} en {regParam} (Microsoft x64 ABI)");
            }
            if (rellenoImpar)
            {
                _ensambladorBinario.EmitirPop(RegistroX64.R10, "Libera relleno de alineacion de argumentos");
            }

            SincronizarRegistrosAlFinDeBloque($"Llamada a {nombreFuncion}", resultado);
            _ensambladorBinario.EmitirLlamadaProcedimiento(NombreAsmFuncion(nombreFuncion), $"Invoca funcion ACTIV '{nombreFuncion}' (retorno en RAX)");
        }

        private void EmitirCargarVariableEnRegistro(RegistroX64 destino, string nombreVariable, string comentario)
        {
            if (_offsetsLocalesRbp != null && _offsetsLocalesRbp.TryGetValue(nombreVariable, out int offRbp))
            {
                _ensambladorBinario.EmitirMovRegDesdePilaRbp(destino, offRbp, comentario + " (Stack Frame)");
            }
            else
            {
                AsegurarVariableGlobalEnData(nombreVariable, null);
                _ensambladorBinario.EmitirMovRegDesdeDatoGlobal(destino, NombreAsmVariableGlobal(nombreVariable), comentario + " (.data)");
            }
        }

        private void EmitirGuardarRegistroEnVariable(string nombreVariable, RegistroX64 fuente, string comentario)
        {
            if (_offsetsLocalesRbp != null && _offsetsLocalesRbp.TryGetValue(nombreVariable, out int offRbp))
            {
                _ensambladorBinario.EmitirMovPilaRbpDesdeReg(offRbp, fuente, comentario + " (Stack Frame)");
            }
            else
            {
                AsegurarVariableGlobalEnData(nombreVariable, null);
                _ensambladorBinario.EmitirMovDatoGlobalDesdeReg(NombreAsmVariableGlobal(nombreVariable), fuente, comentario + " (.data)");
            }
        }

        private string ObtenerUbicacionMemoriaLegible(string nombreVariable)
        {
            if (_offsetsLocalesRbp != null && _offsetsLocalesRbp.TryGetValue(nombreVariable, out int offRbp))
                return $"Stack Frame [rbp - {Math.Abs(offRbp)}]";
            return $"Memoria .data [{NombreAsmVariableGlobal(nombreVariable)}]";
        }

        private void MarcarRegistroComoTemporal(RegistroX64 reg, string etiquetaTemporal)
        {
            var desc = _bancoRegistros.FirstOrDefault(r => r.Nombre == reg.ToString() && !r.EsReservado);
            if (desc != null)
            {
                desc.VariableAlojada = etiquetaTemporal;
                desc.Estado = "Ocupado";
            }
        }

        // =====================================================================
        // RUTINAS AUXILIARES DE CONSOLA WINDOWS 11 x64 (kernel32.dll: WriteFile / ReadFile)
        // =====================================================================
        private void EmitirRutinasAuxiliaresConsolaWindowsX64()
        {
            // 1. _imprimir_cadena(RCX = puntero a cadena terminada en 0)
            _ensambladorBinario.DefinirEtiqueta("_imprimir_cadena");
            _ensambladorBinario.EmitirPush(RegistroX64.RBP, "Prologo _imprimir_cadena");
            _ensambladorBinario.EmitirMovRegReg(RegistroX64.RBP, RegistroX64.RSP, "Establece marco de pila");
            _ensambladorBinario.EmitirPush(RegistroX64.RSI, "Guarda RSI (no volatil) para preservar puntero a texto");
            _ensambladorBinario.EmitirPush(RegistroX64.RDI, "Guarda RDI (no volatil) para longitud de texto");
            _ensambladorBinario.EmitirOperacionAluRegInmediato("sub", RegistroX64.RSP, 48, "Shadow Space (32 B) + 5to arg + alineacion 16 B");
            _ensambladorBinario.EmitirMovRegReg(RegistroX64.RSI, RegistroX64.RCX, "RSI = puntero a la cadena");
            _ensambladorBinario.EmitirMovRegReg(RegistroX64.RDX, RegistroX64.RSI, "RDX = cursor para medir longitud");
            _ensambladorBinario.EmitirOperacionAluRegReg("xor", RegistroX64.RDI, RegistroX64.RDI, "RDI = 0 (contador de longitud)");
            _ensambladorBinario.DefinirEtiqueta("L_CAD_LEN");
            _ensambladorBinario.EmitirCmpBytePtrRegInmediato(RegistroX64.RDX, 0, "Fin de cadena (byte 0)?");
            _ensambladorBinario.EmitirSaltoCondicional("je", "L_CAD_WRITE", "Si es 0, pasa a escribir en consola");
            _ensambladorBinario.EmitirUnariaReg("inc", RegistroX64.RDX, "Avanza cursor");
            _ensambladorBinario.EmitirUnariaReg("inc", RegistroX64.RDI, "Incrementa longitud");
            _ensambladorBinario.EmitirSaltoIncondicional("L_CAD_LEN", "Repite conteo");
            _ensambladorBinario.DefinirEtiqueta("L_CAD_WRITE");
            _ensambladorBinario.EmitirMovRegInmediato(RegistroX64.RCX, -11, "STD_OUTPUT_HANDLE = -11");
            _ensambladorBinario.EmitirLlamadaApiWindows("GetStdHandle", "Obtiene handle de salida estandar de Windows");
            _ensambladorBinario.EmitirMovRegReg(RegistroX64.RCX, RegistroX64.RAX, "1er arg: hFile (handle de salida)");
            _ensambladorBinario.EmitirMovRegReg(RegistroX64.RDX, RegistroX64.RSI, "2do arg: lpBuffer (puntero al texto)");
            _ensambladorBinario.EmitirMovRegReg(RegistroX64.R8, RegistroX64.RDI, "3er arg: nNumberOfBytesToWrite (longitud)");
            _ensambladorBinario.EmitirLeaRegDesdeDatoGlobal(RegistroX64.R9, "_bytesIO", "4to arg: lpNumberOfBytesWritten");
            _ensambladorBinario.EmitirMovPilaRspCero(32, "5to arg en pila: lpOverlapped = NULL");
            _ensambladorBinario.EmitirLlamadaApiWindows("WriteFile", "Escribe texto en salida estandar (consola o archivo)");
            _ensambladorBinario.EmitirOperacionAluRegInmediato("add", RegistroX64.RSP, 48, "Libera Shadow Space y espacio de pila");
            _ensambladorBinario.EmitirPop(RegistroX64.RDI, "Restaura RDI");
            _ensambladorBinario.EmitirPop(RegistroX64.RSI, "Restaura RSI");
            _ensambladorBinario.EmitirPop(RegistroX64.RBP, "Restaura RBP");
            _ensambladorBinario.EmitirRet("Fin _imprimir_cadena");

            // 2. _imprimir_entero(RCX = entero con signo de 64 bits)
            _ensambladorBinario.DefinirEtiqueta("_imprimir_entero");
            _ensambladorBinario.EmitirPush(RegistroX64.RBP, "Prologo _imprimir_entero");
            _ensambladorBinario.EmitirMovRegReg(RegistroX64.RBP, RegistroX64.RSP, "Establece marco de pila");
            _ensambladorBinario.EmitirPush(RegistroX64.RBX, "Guarda RBX (no volatil)");
            _ensambladorBinario.EmitirPush(RegistroX64.RSI, "Guarda RSI (bandera de signo negativo)");
            _ensambladorBinario.EmitirOperacionAluRegInmediato("sub", RegistroX64.RSP, 32, "Shadow Space (32 B, alineado a 16 B)");
            _ensambladorBinario.EmitirMovRegReg(RegistroX64.RAX, RegistroX64.RCX, "Carga entero a imprimir en RAX");
            _ensambladorBinario.EmitirOperacionAluRegReg("xor", RegistroX64.RSI, RegistroX64.RSI, "RSI = 0 (asume positivo)");
            _ensambladorBinario.EmitirOperacionAluRegReg("test", RegistroX64.RAX, RegistroX64.RAX, "Verifica signo de RAX");
            _ensambladorBinario.EmitirSaltoCondicional("jns", "L_ENT_POS", "Si es >= 0, salta conversion de signo");
            _ensambladorBinario.EmitirMovRegInmediato(RegistroX64.RSI, 1, "Marca bandera de negativo (RSI = 1)");
            _ensambladorBinario.EmitirUnariaReg("neg", RegistroX64.RAX, "Convierte RAX a valor absoluto");
            _ensambladorBinario.DefinirEtiqueta("L_ENT_POS");
            _ensambladorBinario.EmitirLeaRegDesdeDatoGlobal(RegistroX64.R8, "_bufferSalida", "Carga base de _bufferSalida en R8");
            _ensambladorBinario.EmitirOperacionAluRegInmediato("add", RegistroX64.R8, 60, "Situa cursor al final del buffer");
            _ensambladorBinario.EmitirMovBytePtrRegInmediato(RegistroX64.R8, 0, "Terminador nulo");
            _ensambladorBinario.EmitirUnariaReg("dec", RegistroX64.R8, "Retrocede 1 byte");
            _ensambladorBinario.EmitirMovBytePtrRegInmediato(RegistroX64.R8, 10, "Salto de linea LF");
            _ensambladorBinario.EmitirUnariaReg("dec", RegistroX64.R8, "Retrocede 1 byte");
            _ensambladorBinario.EmitirMovBytePtrRegInmediato(RegistroX64.R8, 13, "Retorno de carro CR");
            _ensambladorBinario.EmitirMovRegInmediato(RegistroX64.R9, 10, "Base decimal 10 en R9");
            _ensambladorBinario.DefinirEtiqueta("L_ENT_DIG");
            _ensambladorBinario.EmitirOperacionAluRegReg("xor", RegistroX64.RDX, RegistroX64.RDX, "Limpia RDX antes de dividir");
            _ensambladorBinario.EmitirUnariaReg("div", RegistroX64.R9, "RAX = RAX / 10, RDX = digito actual");
            _ensambladorBinario.EmitirAddDlInmediato(48, "Convierte digito 0..9 a ASCII ('0'..'9')");
            _ensambladorBinario.EmitirUnariaReg("dec", RegistroX64.R8, "Retrocede cursor del buffer");
            _ensambladorBinario.EmitirMovBytePtrRegDesdeDl(RegistroX64.R8, "Escribe caracter ASCII del digito");
            _ensambladorBinario.EmitirOperacionAluRegReg("test", RegistroX64.RAX, RegistroX64.RAX, "Quedan mas digitos?");
            _ensambladorBinario.EmitirSaltoCondicional("jnz", "L_ENT_DIG", "Repite hasta agotar digitos");
            _ensambladorBinario.EmitirOperacionAluRegReg("test", RegistroX64.RSI, RegistroX64.RSI, "Era numero negativo?");
            _ensambladorBinario.EmitirSaltoCondicional("jz", "L_ENT_IMP", "Si era positivo, imprime directo");
            _ensambladorBinario.EmitirUnariaReg("dec", RegistroX64.R8, "Retrocede cursor para signo '-'");
            _ensambladorBinario.EmitirMovBytePtrRegInmediato(RegistroX64.R8, 45, "Escribe signo '-' (ASCII 45)");
            _ensambladorBinario.DefinirEtiqueta("L_ENT_IMP");
            _ensambladorBinario.EmitirMovRegReg(RegistroX64.RCX, RegistroX64.R8, "Pasa inicio del numero formateado en RCX");
            _ensambladorBinario.EmitirLlamadaProcedimiento("_imprimir_cadena", "Imprime cadena numerica en consola");
            _ensambladorBinario.EmitirOperacionAluRegInmediato("add", RegistroX64.RSP, 32, "Libera Shadow Space");
            _ensambladorBinario.EmitirPop(RegistroX64.RSI, "Restaura RSI");
            _ensambladorBinario.EmitirPop(RegistroX64.RBX, "Restaura RBX");
            _ensambladorBinario.EmitirPop(RegistroX64.RBP, "Restaura RBP");
            _ensambladorBinario.EmitirRet("Fin _imprimir_entero");

            // 3. _imprimir_booleano(RCX = 0 MENT o 1 LEG)
            if (_programaUsaBooleanos)
            {
                _ensambladorBinario.DefinirEtiqueta("_imprimir_booleano");
                _ensambladorBinario.EmitirPush(RegistroX64.RBP, "Prologo _imprimir_booleano");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RBP, RegistroX64.RSP, "Establece marco de pila");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("sub", RegistroX64.RSP, 32, "Shadow Space (32 B)");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", RegistroX64.RCX, 0, "Comprueba si valor logico es 0 (MENT)");
                _ensambladorBinario.EmitirSaltoCondicional("je", "L_BOOL_MENT", "Si es 0, imprime MENT");
                _ensambladorBinario.EmitirLeaRegDesdeDatoGlobal(RegistroX64.RCX, "_textoLeg", "Carga texto 'LEG'");
                _ensambladorBinario.EmitirLlamadaProcedimiento("_imprimir_cadena", "Imprime LEG");
                _ensambladorBinario.EmitirSaltoIncondicional("L_BOOL_FIN", "Fin rutina booleana");
                _ensambladorBinario.DefinirEtiqueta("L_BOOL_MENT");
                _ensambladorBinario.EmitirLeaRegDesdeDatoGlobal(RegistroX64.RCX, "_textoMent", "Carga texto 'MENT'");
                _ensambladorBinario.EmitirLlamadaProcedimiento("_imprimir_cadena", "Imprime MENT");
                _ensambladorBinario.DefinirEtiqueta("L_BOOL_FIN");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("add", RegistroX64.RSP, 32, "Libera Shadow Space");
                _ensambladorBinario.EmitirPop(RegistroX64.RBP, "Restaura RBP");
                _ensambladorBinario.EmitirRet("Fin _imprimir_booleano");
            }

            // 4. _imprimir_flotante(XMM0 = double IEEE-754 de 64 bits, imprime con 2 decimales redondeados)
            if (_programaUsaFlotantes)
            {
                _ensambladorBinario.DefinirEtiqueta("_imprimir_flotante");
                _ensambladorBinario.EmitirPush(RegistroX64.RBP, "Prologo _imprimir_flotante");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RBP, RegistroX64.RSP, "Establece marco de pila");
                _ensambladorBinario.EmitirPush(RegistroX64.RBX, "Guarda RBX");
                _ensambladorBinario.EmitirPush(RegistroX64.RSI, "Guarda RSI (bandera signo negativo)");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("sub", RegistroX64.RSP, 32, "Shadow Space (32 B)");
                _ensambladorBinario.EmitirOperacionAluRegReg("xor", RegistroX64.RSI, RegistroX64.RSI, "Asume positivo");
                _ensambladorBinario.EmitirMovsdDesdeDatoGlobal(RegistroFlotanteX64.XMM1, "_constCeroFlot", "Carga 0.0 en XMM1");
                _ensambladorBinario.EmitirUcomisd(RegistroFlotanteX64.XMM0, RegistroFlotanteX64.XMM1, "Compara XMM0 con 0.0");
                _ensambladorBinario.EmitirSaltoCondicional("jae", "L_FLT_POS_SIGN", "Si >= 0.0 mantiene signo (CF = 0)");
                _ensambladorBinario.EmitirMovRegInmediato(RegistroX64.RSI, 1, "Marca bandera de negativo");
                _ensambladorBinario.EmitirMovsdDesdeDatoGlobal(RegistroFlotanteX64.XMM1, "_constMenosUnoFlot", "Carga -1.0 en XMM1");
                _ensambladorBinario.EmitirOperacionSse2("mulsd", RegistroFlotanteX64.XMM0, RegistroFlotanteX64.XMM1, "Convierte XMM0 a valor absoluto");
                _ensambladorBinario.DefinirEtiqueta("L_FLT_POS_SIGN");
                _ensambladorBinario.EmitirMovsdDesdeDatoGlobal(RegistroFlotanteX64.XMM1, "_constCienFlot", "Carga 100.0 en XMM1");
                _ensambladorBinario.EmitirOperacionSse2("mulsd", RegistroFlotanteX64.XMM0, RegistroFlotanteX64.XMM1, "Escala XMM0 * 100 para 2 decimales");
                _ensambladorBinario.EmitirMovsdDesdeDatoGlobal(RegistroFlotanteX64.XMM1, "_constMedioFlot", "Carga 0.5 para redondeo correcto");
                _ensambladorBinario.EmitirOperacionSse2("addsd", RegistroFlotanteX64.XMM0, RegistroFlotanteX64.XMM1, "Redondea al entero escalado mas cercano");
                _ensambladorBinario.EmitirCvttsd2si(RegistroX64.RAX, RegistroFlotanteX64.XMM0, "Convierte valor escalado a entero en RAX");
                _ensambladorBinario.EmitirLeaRegDesdeDatoGlobal(RegistroX64.R8, "_bufferSalida", "Cursor al final de _bufferSalida");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("add", RegistroX64.R8, 60, "Desplaza al final");
                _ensambladorBinario.EmitirMovBytePtrRegInmediato(RegistroX64.R8, 0, "Terminador nulo");
                _ensambladorBinario.EmitirUnariaReg("dec", RegistroX64.R8, "Retrocede");
                _ensambladorBinario.EmitirMovBytePtrRegInmediato(RegistroX64.R8, 10, "LF");
                _ensambladorBinario.EmitirUnariaReg("dec", RegistroX64.R8, "Retrocede");
                _ensambladorBinario.EmitirMovBytePtrRegInmediato(RegistroX64.R8, 13, "CR");
                _ensambladorBinario.EmitirMovRegInmediato(RegistroX64.R9, 10, "Divisor 10");
                // Segundo decimal
                _ensambladorBinario.EmitirOperacionAluRegReg("xor", RegistroX64.RDX, RegistroX64.RDX, "Limpia RDX");
                _ensambladorBinario.EmitirUnariaReg("div", RegistroX64.R9, "Extrae centesimas");
                _ensambladorBinario.EmitirAddDlInmediato(48, "ASCII");
                _ensambladorBinario.EmitirUnariaReg("dec", RegistroX64.R8, "Retrocede");
                _ensambladorBinario.EmitirMovBytePtrRegDesdeDl(RegistroX64.R8, "Escribe 2do decimal");
                // Primer decimal
                _ensambladorBinario.EmitirOperacionAluRegReg("xor", RegistroX64.RDX, RegistroX64.RDX, "Limpia RDX");
                _ensambladorBinario.EmitirUnariaReg("div", RegistroX64.R9, "Extrae decimas");
                _ensambladorBinario.EmitirAddDlInmediato(48, "ASCII");
                _ensambladorBinario.EmitirUnariaReg("dec", RegistroX64.R8, "Retrocede");
                _ensambladorBinario.EmitirMovBytePtrRegDesdeDl(RegistroX64.R8, "Escribe 1er decimal");
                // Punto decimal '.'
                _ensambladorBinario.EmitirUnariaReg("dec", RegistroX64.R8, "Retrocede para punto decimal");
                _ensambladorBinario.EmitirMovBytePtrRegInmediato(RegistroX64.R8, 46, "Escribe '.' (ASCII 46)");
                // Parte entera
                _ensambladorBinario.DefinirEtiqueta("L_FLT_DIG");
                _ensambladorBinario.EmitirOperacionAluRegReg("xor", RegistroX64.RDX, RegistroX64.RDX, "Limpia RDX");
                _ensambladorBinario.EmitirUnariaReg("div", RegistroX64.R9, "Extrae digito entero");
                _ensambladorBinario.EmitirAddDlInmediato(48, "ASCII");
                _ensambladorBinario.EmitirUnariaReg("dec", RegistroX64.R8, "Retrocede");
                _ensambladorBinario.EmitirMovBytePtrRegDesdeDl(RegistroX64.R8, "Escribe digito");
                _ensambladorBinario.EmitirOperacionAluRegReg("test", RegistroX64.RAX, RegistroX64.RAX, "Quedan digitos?");
                _ensambladorBinario.EmitirSaltoCondicional("jnz", "L_FLT_DIG", "Repite");
                _ensambladorBinario.EmitirOperacionAluRegReg("test", RegistroX64.RSI, RegistroX64.RSI, "Era negativo?");
                _ensambladorBinario.EmitirSaltoCondicional("jz", "L_FLT_IMP", "Si positivo, imprime");
                _ensambladorBinario.EmitirUnariaReg("dec", RegistroX64.R8, "Retrocede");
                _ensambladorBinario.EmitirMovBytePtrRegInmediato(RegistroX64.R8, 45, "Signo '-'");
                _ensambladorBinario.DefinirEtiqueta("L_FLT_IMP");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RCX, RegistroX64.R8, "Puntero al flotante formateado");
                _ensambladorBinario.EmitirLlamadaProcedimiento("_imprimir_cadena", "Imprime numero flotante");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("add", RegistroX64.RSP, 32, "Libera Shadow Space");
                _ensambladorBinario.EmitirPop(RegistroX64.RSI, "Restaura RSI");
                _ensambladorBinario.EmitirPop(RegistroX64.RBX, "Restaura RBX");
                _ensambladorBinario.EmitirPop(RegistroX64.RBP, "Restaura RBP");
                _ensambladorBinario.EmitirRet("Fin _imprimir_flotante");
            }

            // 5. _leer_cadena(RCX = puntero a buffer destino de 128 bytes) -> devuelve puntero en RAX
            if (_programaUsaEntradaCadena || _programaUsaEntradaCaracter || _programaUsaEntradaFlotante || _programaUsaEntradaBooleano)
            {
                _ensambladorBinario.DefinirEtiqueta("_leer_cadena");
                _ensambladorBinario.EmitirPush(RegistroX64.RBP, "Prologo _leer_cadena");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RBP, RegistroX64.RSP, "Establece marco de pila");
                _ensambladorBinario.EmitirPush(RegistroX64.RSI, "Guarda RSI (puntero a buffer destino)");
                _ensambladorBinario.EmitirPush(RegistroX64.RDI, "Guarda RDI (cursor final de cadena)");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("sub", RegistroX64.RSP, 48, "Shadow Space (32 B) + 5to arg + alineacion 16 B");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RSI, RegistroX64.RCX, "RSI = buffer destino dedicado");
                _ensambladorBinario.EmitirOperacionAluRegReg("xor", RegistroX64.RAX, RegistroX64.RAX, "Limpia RAX");
                _ensambladorBinario.EmitirMovDatoGlobalDesdeReg("_bytesIO", RegistroX64.RAX, "Reinicia los 8 bytes de _bytesIO a 0");
                _ensambladorBinario.EmitirMovRegInmediato(RegistroX64.RCX, -10, "STD_INPUT_HANDLE = -10");
                _ensambladorBinario.EmitirLlamadaApiWindows("GetStdHandle", "Obtiene handle de entrada estandar (stdin)");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RCX, RegistroX64.RAX, "1er arg: hFile (stdin)");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RDX, RegistroX64.RSI, "2do arg: lpBuffer (buffer destino)");
                _ensambladorBinario.EmitirMovRegInmediato(RegistroX64.R8, 124, "3er arg: maximo de bytes a leer");
                _ensambladorBinario.EmitirLeaRegDesdeDatoGlobal(RegistroX64.R9, "_bytesIO", "4to arg: lpNumberOfBytesRead");
                _ensambladorBinario.EmitirMovPilaRspCero(32, "5to arg: lpOverlapped = NULL");
                _ensambladorBinario.EmitirLlamadaApiWindows("ReadFile", "Lee linea de texto escrita por el usuario");
                _ensambladorBinario.EmitirMovRegDesdeDatoGlobal(RegistroX64.R10, "_bytesIO", "R10 = cantidad exacta de bytes leidos");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RDI, RegistroX64.RSI, "RDI = inicio del buffer");
                _ensambladorBinario.EmitirOperacionAluRegReg("add", RegistroX64.RDI, RegistroX64.R10, "RDI = fin de los bytes leidos");
                _ensambladorBinario.EmitirMovBytePtrRegInmediato(RegistroX64.RDI, 0, "Coloca terminador nulo al final de la cadena");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RAX, RegistroX64.RSI, "Devuelve puntero a la cadena leida en RAX");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("add", RegistroX64.RSP, 48, "Libera Shadow Space");
                _ensambladorBinario.EmitirPop(RegistroX64.RDI, "Restaura RDI");
                _ensambladorBinario.EmitirPop(RegistroX64.RSI, "Restaura RSI");
                _ensambladorBinario.EmitirPop(RegistroX64.RBP, "Restaura RBP");
                _ensambladorBinario.EmitirRet("Fin _leer_cadena");
            }

            // 6. _leer_caracter(RCX = puntero a buffer destino) -> conserva solo el 1er caracter + CRLF + 0
            if (_programaUsaEntradaCaracter)
            {
                _ensambladorBinario.DefinirEtiqueta("_leer_caracter");
                _ensambladorBinario.EmitirPush(RegistroX64.RBP, "Prologo _leer_caracter");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RBP, RegistroX64.RSP, "Establece marco de pila");
                _ensambladorBinario.EmitirPush(RegistroX64.RSI, "Guarda RSI");
                _ensambladorBinario.EmitirPush(RegistroX64.RDI, "Guarda RDI");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("sub", RegistroX64.RSP, 32, "Shadow Space (32 B)");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RSI, RegistroX64.RCX, "Respalda puntero destino en RSI");
                _ensambladorBinario.EmitirLlamadaProcedimiento("_leer_cadena", "Lee linea desde teclado");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RDI, RegistroX64.RSI, "RDI = inicio");
                _ensambladorBinario.EmitirUnariaReg("inc", RegistroX64.RDI, "Posiciona despues del primer caracter");
                _ensambladorBinario.EmitirMovBytePtrRegInmediato(RegistroX64.RDI, 13, "CR");
                _ensambladorBinario.EmitirUnariaReg("inc", RegistroX64.RDI, "Avanza");
                _ensambladorBinario.EmitirMovBytePtrRegInmediato(RegistroX64.RDI, 10, "LF");
                _ensambladorBinario.EmitirUnariaReg("inc", RegistroX64.RDI, "Avanza");
                _ensambladorBinario.EmitirMovBytePtrRegInmediato(RegistroX64.RDI, 0, "Terminador nulo");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RAX, RegistroX64.RSI, "Devuelve puntero al caracter en RAX");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("add", RegistroX64.RSP, 32, "Libera Shadow Space");
                _ensambladorBinario.EmitirPop(RegistroX64.RDI, "Restaura RDI");
                _ensambladorBinario.EmitirPop(RegistroX64.RSI, "Restaura RSI");
                _ensambladorBinario.EmitirPop(RegistroX64.RBP, "Restaura RBP");
                _ensambladorBinario.EmitirRet("Fin _leer_caracter");
            }

            // 7. _leer_booleano() -> acepta LEG/leg/1/V/T como 1 (LEG), otro texto como 0 (MENT)
            if (_programaUsaEntradaBooleano)
            {
                _ensambladorBinario.DefinirEtiqueta("_leer_booleano");
                _ensambladorBinario.EmitirPush(RegistroX64.RBP, "Prologo _leer_booleano");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RBP, RegistroX64.RSP, "Establece marco de pila");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("sub", RegistroX64.RSP, 32, "Shadow Space (32 B)");
                _ensambladorBinario.EmitirLeaRegDesdeDatoGlobal(RegistroX64.RCX, "_bufferEntrada", "Buffer temporal para leer booleano");
                _ensambladorBinario.EmitirLlamadaProcedimiento("_leer_cadena", "Lee texto desde teclado");
                _ensambladorBinario.EmitirLeaRegDesdeDatoGlobal(RegistroX64.R10, "_bufferEntrada", "Cursor al primer caracter");
                _ensambladorBinario.EmitirMovzxRegDesdeBytePtrReg(RegistroX64.R11, RegistroX64.R10, "Lee primer caracter");
                _ensambladorBinario.EmitirMovRegInmediato(RegistroX64.RAX, 1, "Prepara 1 (LEG)");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", RegistroX64.R11, 76, "Es 'L' (LEG)?");
                _ensambladorBinario.EmitirSaltoCondicional("je", "L_LBOOL_FIN", "Retorna 1");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", RegistroX64.R11, 108, "Es 'l' (leg)?");
                _ensambladorBinario.EmitirSaltoCondicional("je", "L_LBOOL_FIN", "Retorna 1");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", RegistroX64.R11, 49, "Es '1'?");
                _ensambladorBinario.EmitirSaltoCondicional("je", "L_LBOOL_FIN", "Retorna 1");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", RegistroX64.R11, 86, "Es 'V'?");
                _ensambladorBinario.EmitirSaltoCondicional("je", "L_LBOOL_FIN", "Retorna 1");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", RegistroX64.R11, 84, "Es 'T'?");
                _ensambladorBinario.EmitirSaltoCondicional("je", "L_LBOOL_FIN", "Retorna 1");
                _ensambladorBinario.EmitirOperacionAluRegReg("xor", RegistroX64.RAX, RegistroX64.RAX, "Si no coincide, retorna 0 (MENT)");
                _ensambladorBinario.DefinirEtiqueta("L_LBOOL_FIN");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("add", RegistroX64.RSP, 32, "Libera Shadow Space");
                _ensambladorBinario.EmitirPop(RegistroX64.RBP, "Restaura RBP");
                _ensambladorBinario.EmitirRet("Fin _leer_booleano");
            }

            // 8. _leer_flotante() -> devuelve double IEEE-754 en XMM0 y sus 64 bits en RAX
            if (_programaUsaEntradaFlotante)
            {
                _ensambladorBinario.DefinirEtiqueta("_leer_flotante");
                _ensambladorBinario.EmitirPush(RegistroX64.RBP, "Prologo _leer_flotante");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RBP, RegistroX64.RSP, "Establece marco de pila");
                _ensambladorBinario.EmitirPush(RegistroX64.RBX, "Guarda RBX (escala decimal)");
                _ensambladorBinario.EmitirPush(RegistroX64.RSI, "Guarda RSI (bandera signo negativo)");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("sub", RegistroX64.RSP, 32, "Shadow Space (32 B)");
                _ensambladorBinario.EmitirLeaRegDesdeDatoGlobal(RegistroX64.RCX, "_bufferEntrada", "Buffer temporal para leer flotante");
                _ensambladorBinario.EmitirLlamadaProcedimiento("_leer_cadena", "Lee texto decimal desde teclado");
                _ensambladorBinario.EmitirOperacionAluRegReg("xor", RegistroX64.RAX, RegistroX64.RAX, "Parte entera RAX = 0");
                _ensambladorBinario.EmitirOperacionAluRegReg("xor", RegistroX64.RSI, RegistroX64.RSI, "Signo RSI = 0");
                _ensambladorBinario.EmitirLeaRegDesdeDatoGlobal(RegistroX64.R10, "_bufferEntrada", "Cursor R10 al texto leido");
                _ensambladorBinario.EmitirMovzxRegDesdeBytePtrReg(RegistroX64.R11, RegistroX64.R10, "Lee primer byte");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", RegistroX64.R11, 45, "Es '-'?");
                _ensambladorBinario.EmitirSaltoCondicional("jne", "L_ATOF_ENT", "Si no es '-', lee parte entera");
                _ensambladorBinario.EmitirMovRegInmediato(RegistroX64.RSI, 1, "Marca negativo");
                _ensambladorBinario.EmitirUnariaReg("inc", RegistroX64.R10, "Avanza despues de '-'");
                _ensambladorBinario.DefinirEtiqueta("L_ATOF_ENT");
                _ensambladorBinario.EmitirMovzxRegDesdeBytePtrReg(RegistroX64.R11, RegistroX64.R10, "Lee digito entero");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", RegistroX64.R11, 48, "Menor que '0'?");
                _ensambladorBinario.EmitirSaltoCondicional("jb", "L_ATOF_PUNTO", "Fin parte entera");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", RegistroX64.R11, 57, "Mayor que '9'?");
                _ensambladorBinario.EmitirSaltoCondicional("ja", "L_ATOF_PUNTO", "Fin parte entera");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("imul", RegistroX64.RAX, 10, "RAX = RAX * 10");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("sub", RegistroX64.R11, 48, "ASCII -> 0..9");
                _ensambladorBinario.EmitirOperacionAluRegReg("add", RegistroX64.RAX, RegistroX64.R11, "Suma digito");
                _ensambladorBinario.EmitirUnariaReg("inc", RegistroX64.R10, "Avanza cursor");
                _ensambladorBinario.EmitirSaltoIncondicional("L_ATOF_ENT", "Siguiente digito entero");
                _ensambladorBinario.DefinirEtiqueta("L_ATOF_PUNTO");
                _ensambladorBinario.EmitirCvtsi2sd(RegistroFlotanteX64.XMM0, RegistroX64.RAX, "Convierte parte entera a double en XMM0");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", RegistroX64.R11, 46, "Hay punto decimal '.'?");
                _ensambladorBinario.EmitirSaltoCondicional("jne", "L_ATOF_SIGNO", "Si no hay punto, aplica signo");
                _ensambladorBinario.EmitirUnariaReg("inc", RegistroX64.R10, "Salta el '.'");
                _ensambladorBinario.EmitirOperacionAluRegReg("xor", RegistroX64.RAX, RegistroX64.RAX, "Parte fraccionaria RAX = 0");
                _ensambladorBinario.EmitirMovRegInmediato(RegistroX64.RBX, 1, "Escala decimal RBX = 1");
                _ensambladorBinario.DefinirEtiqueta("L_ATOF_DEC");
                _ensambladorBinario.EmitirMovzxRegDesdeBytePtrReg(RegistroX64.R11, RegistroX64.R10, "Lee digito decimal");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", RegistroX64.R11, 48, "Menor que '0'?");
                _ensambladorBinario.EmitirSaltoCondicional("jb", "L_ATOF_SUMAR", "Fin decimales");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", RegistroX64.R11, 57, "Mayor que '9'?");
                _ensambladorBinario.EmitirSaltoCondicional("ja", "L_ATOF_SUMAR", "Fin decimales");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("imul", RegistroX64.RAX, 10, "RAX = RAX * 10");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("sub", RegistroX64.R11, 48, "ASCII -> 0..9");
                _ensambladorBinario.EmitirOperacionAluRegReg("add", RegistroX64.RAX, RegistroX64.R11, "Suma digito fraccionario");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("imul", RegistroX64.RBX, 10, "Escala = Escala * 10");
                _ensambladorBinario.EmitirUnariaReg("inc", RegistroX64.R10, "Siguiente digito");
                _ensambladorBinario.EmitirSaltoIncondicional("L_ATOF_DEC", "Continua leyendo decimales");
                _ensambladorBinario.DefinirEtiqueta("L_ATOF_SUMAR");
                _ensambladorBinario.EmitirMovsdADatoGlobal("_tmpFlotAcum", RegistroFlotanteX64.XMM0, "Respalda parte entera en _tmpFlotAcum");
                _ensambladorBinario.EmitirCvtsi2sd(RegistroFlotanteX64.XMM1, RegistroX64.RAX, "XMM1 = parte fraccionaria");
                _ensambladorBinario.EmitirCvtsi2sd(RegistroFlotanteX64.XMM0, RegistroX64.RBX, "XMM0 = escala (10^k)");
                _ensambladorBinario.EmitirOperacionSse2("divsd", RegistroFlotanteX64.XMM1, RegistroFlotanteX64.XMM0, "XMM1 = fraccion / 10^k");
                _ensambladorBinario.EmitirMovsdDesdeDatoGlobal(RegistroFlotanteX64.XMM0, "_tmpFlotAcum", "Restaura parte entera en XMM0");
                _ensambladorBinario.EmitirOperacionSse2("addsd", RegistroFlotanteX64.XMM0, RegistroFlotanteX64.XMM1, "XMM0 = entero + fraccion");
                _ensambladorBinario.DefinirEtiqueta("L_ATOF_SIGNO");
                _ensambladorBinario.EmitirOperacionAluRegReg("test", RegistroX64.RSI, RegistroX64.RSI, "Era negativo?");
                _ensambladorBinario.EmitirSaltoCondicional("jz", "L_ATOF_RET", "Si positivo, retorna");
                _ensambladorBinario.EmitirMovsdDesdeDatoGlobal(RegistroFlotanteX64.XMM1, "_constMenosUnoFlot", "Carga -1.0");
                _ensambladorBinario.EmitirOperacionSse2("mulsd", RegistroFlotanteX64.XMM0, RegistroFlotanteX64.XMM1, "Aplica signo negativo");
                _ensambladorBinario.DefinirEtiqueta("L_ATOF_RET");
                _ensambladorBinario.EmitirMovqRegDesdeXmm(RegistroX64.RAX, RegistroFlotanteX64.XMM0, "Copia bits IEEE-754 de XMM0 a RAX");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("add", RegistroX64.RSP, 32, "Libera Shadow Space");
                _ensambladorBinario.EmitirPop(RegistroX64.RSI, "Restaura RSI");
                _ensambladorBinario.EmitirPop(RegistroX64.RBX, "Restaura RBX");
                _ensambladorBinario.EmitirPop(RegistroX64.RBP, "Restaura RBP");
                _ensambladorBinario.EmitirRet("Fin _leer_flotante");
            }

            // 9. _leer_entero() -> devuelve entero con signo de 64 bits en RAX
            if (_programaUsaEntradaEntero)
            {
                _ensambladorBinario.DefinirEtiqueta("_leer_entero");
                _ensambladorBinario.EmitirPush(RegistroX64.RBP, "Prologo _leer_entero");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RBP, RegistroX64.RSP, "Establece marco de pila");
                _ensambladorBinario.EmitirPush(RegistroX64.RSI, "Guarda RSI (bandera de signo negativo)");
                _ensambladorBinario.EmitirPush(RegistroX64.RDI, "Guarda RDI");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("sub", RegistroX64.RSP, 48, "Shadow Space (32 B) + 5to arg + alineacion 16 B");
                _ensambladorBinario.EmitirMovRegInmediato(RegistroX64.RCX, -10, "STD_INPUT_HANDLE = -10");
                _ensambladorBinario.EmitirLlamadaApiWindows("GetStdHandle", "Obtiene handle de teclado (stdin)");
                _ensambladorBinario.EmitirMovRegReg(RegistroX64.RCX, RegistroX64.RAX, "1er arg: handle de entrada");
                _ensambladorBinario.EmitirLeaRegDesdeDatoGlobal(RegistroX64.RDX, "_bufferEntrada", "2do arg: buffer de lectura");
                _ensambladorBinario.EmitirMovRegInmediato(RegistroX64.R8, 60, "3er arg: maximo de bytes a leer");
                _ensambladorBinario.EmitirLeaRegDesdeDatoGlobal(RegistroX64.R9, "_bytesIO", "4to arg: bytes leidos");
                _ensambladorBinario.EmitirMovPilaRspCero(32, "5to arg: lpOverlapped = NULL");
                _ensambladorBinario.EmitirLlamadaApiWindows("ReadFile", "Lee linea escrita por el usuario");
                _ensambladorBinario.EmitirOperacionAluRegReg("xor", RegistroX64.RAX, RegistroX64.RAX, "Acumulador RAX = 0");
                _ensambladorBinario.EmitirOperacionAluRegReg("xor", RegistroX64.RSI, RegistroX64.RSI, "Bandera signo RSI = 0");
                _ensambladorBinario.EmitirLeaRegDesdeDatoGlobal(RegistroX64.R10, "_bufferEntrada", "Cursor R10 al inicio del texto leido");
                _ensambladorBinario.EmitirMovzxRegDesdeBytePtrReg(RegistroX64.R11, RegistroX64.R10, "Lee primer caracter");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", RegistroX64.R11, 45, "Es signo '-'?");
                _ensambladorBinario.EmitirSaltoCondicional("jne", "L_ATOI_LOOP", "Si no es '-', inicia lectura de digitos");
                _ensambladorBinario.EmitirMovRegInmediato(RegistroX64.RSI, 1, "Marca numero negativo");
                _ensambladorBinario.EmitirUnariaReg("inc", RegistroX64.R10, "Avanza despues de '-'");
                _ensambladorBinario.DefinirEtiqueta("L_ATOI_LOOP");
                _ensambladorBinario.EmitirMovzxRegDesdeBytePtrReg(RegistroX64.R11, RegistroX64.R10, "Lee siguiente byte");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", RegistroX64.R11, 48, "Menor que '0'?");
                _ensambladorBinario.EmitirSaltoCondicional("jb", "L_ATOI_FIN", "Fin de digitos");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("cmp", RegistroX64.R11, 57, "Mayor que '9'?");
                _ensambladorBinario.EmitirSaltoCondicional("ja", "L_ATOI_FIN", "Fin de digitos");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("imul", RegistroX64.RAX, 10, "RAX = RAX * 10");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("sub", RegistroX64.R11, 48, "Convierte ASCII a valor 0..9");
                _ensambladorBinario.EmitirOperacionAluRegReg("add", RegistroX64.RAX, RegistroX64.R11, "Suma digito a RAX");
                _ensambladorBinario.EmitirUnariaReg("inc", RegistroX64.R10, "Siguiente caracter");
                _ensambladorBinario.EmitirSaltoIncondicional("L_ATOI_LOOP", "Continua conversion ASCII -> entero");
                _ensambladorBinario.DefinirEtiqueta("L_ATOI_FIN");
                _ensambladorBinario.EmitirOperacionAluRegReg("test", RegistroX64.RSI, RegistroX64.RSI, "Era negativo?");
                _ensambladorBinario.EmitirSaltoCondicional("jz", "L_ATOI_RET", "Si positivo, retorna");
                _ensambladorBinario.EmitirUnariaReg("neg", RegistroX64.RAX, "Aplica signo negativo a RAX");
                _ensambladorBinario.DefinirEtiqueta("L_ATOI_RET");
                _ensambladorBinario.EmitirOperacionAluRegInmediato("add", RegistroX64.RSP, 48, "Libera Shadow Space");
                _ensambladorBinario.EmitirPop(RegistroX64.RDI, "Restaura RDI");
                _ensambladorBinario.EmitirPop(RegistroX64.RSI, "Restaura RSI");
                _ensambladorBinario.EmitirPop(RegistroX64.RBP, "Restaura RBP");
                _ensambladorBinario.EmitirRet("Retorna entero leido en RAX");
            }
        }

        // =====================================================================
        // FORMATEO DEL ENSAMBLADOR COMPLETO Y REPORTES DE REGISTROS / MEMORIA
        // =====================================================================
        private void CompletarDireccionesVirtualesEnAsignacionesMemoria()
        {
            var mapaEntradas = _ensambladorBinario.EntradasDatos.ToDictionary(e => e.EtiquetaSimbolica, e => e, StringComparer.Ordinal);
            foreach (var asig in _asignacionesMemoria)
            {
                if (asig.Segmento == ".data")
                {
                    string etq = asig.UbicacionEnsamblador.Trim('[', ']');
                    if (mapaEntradas.TryGetValue(etq, out var entrada))
                    {
                        asig.DireccionVirtualOOffset = $"0x{entrada.DireccionVirtual:X16} (+0x{entrada.DesplazamientoEnData:X2})";
                        if (_descriptorDirecciones.ContainsKey(asig.NombreSimbolo))
                        {
                            _descriptorDirecciones[asig.NombreSimbolo] = $"Memoria .data [{etq}] (0x{entrada.DireccionVirtual:X16})";
                        }
                    }
                }
            }

            // Agregar literales de cadena y constantes flotantes a la tabla de memoria
            foreach (var entrada in _ensambladorBinario.EntradasDatos)
            {
                if (entrada.TipoDato == "CADENA" || entrada.EtiquetaSimbolica.StartsWith("flt_") || entrada.TipoDato == "BUFFER")
                {
                    _asignacionesMemoria.Add(new AsignacionMemoriaVariable
                    {
                        NombreSimbolo = entrada.EtiquetaSimbolica,
                        TipoDato = entrada.TipoDato,
                        Ambito = "Constante / Sistema",
                        Segmento = ".data",
                        UbicacionEnsamblador = $"[{entrada.EtiquetaSimbolica}]",
                        DireccionVirtualOOffset = $"0x{entrada.DireccionVirtual:X16} (+0x{entrada.DesplazamientoEnData:X2})",
                        TamanoBytes = entrada.BytesIniciales.Length,
                        AlineacionBytes = entrada.AlineacionBytes,
                        Detalle = entrada.Comentario
                    });
                }
            }
        }

        private string ConstruirTextoEnsambladorCompleto(ProgramaAst programa)
        {
            var sb = new StringBuilder();
            sb.AppendLine("; ============================================================================");
            sb.AppendLine("; CODIGO ENSAMBLADOR x86-64 PARA WINDOWS 11 (64 BITS - SINTAXIS INTEL / MASM64)");
            sb.AppendLine("; Convencion de llamadas: Microsoft x64 ABI (RCX, RDX, R8, R9 | Retorno: RAX)");
            sb.AppendLine("; Direccionamiento: RIP-relativo compatible con ASLR (PE32+ nativo)");
            sb.AppendLine("; ============================================================================");
            sb.AppendLine("OPTION CASEMAP:NONE");
            sb.AppendLine();
            sb.AppendLine("; Funciones nativas importadas de Windows 11 (kernel32.dll via IAT en .rdata)");
            sb.AppendLine("EXTERN ExitProcess  : PROC");
            sb.AppendLine("EXTERN GetStdHandle : PROC");
            sb.AppendLine("EXTERN WriteFile    : PROC");
            sb.AppendLine("EXTERN ReadFile     : PROC");
            sb.AppendLine();
            sb.AppendLine(".data");
            foreach (var entrada in _ensambladorBinario.EntradasDatos)
            {
                sb.AppendLine($"    {entrada.DeclaracionEnsamblador,-44} ; {entrada.Comentario} (VA 0x{entrada.DireccionVirtual:X16})");
            }
            sb.AppendLine();
            sb.AppendLine(".code");

            string procedimientoAbierto = null;
            foreach (var inst in _ensambladorBinario.InstruccionesMaquina)
            {
                if (!string.IsNullOrEmpty(inst.Etiqueta))
                {
                    foreach (var etqRaw in inst.Etiqueta.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        string etqLimpia = etqRaw.TrimEnd(':');
                        bool esInicioProc = etqLimpia == "main" || etqLimpia.StartsWith("fn_") || etqLimpia.StartsWith("_imprimir_") || etqLimpia.StartsWith("_leer_");
                        if (esInicioProc)
                        {
                            if (procedimientoAbierto != null)
                            {
                                sb.AppendLine($"{procedimientoAbierto} ENDP");
                                sb.AppendLine();
                            }
                            sb.AppendLine($"{etqLimpia} PROC");
                            procedimientoAbierto = etqLimpia;
                        }
                        else
                        {
                            sb.AppendLine($"{etqLimpia}:");
                        }
                    }
                }
                sb.AppendLine($"    {inst.InstruccionEnsamblador,-42} ; {inst.Comentario}");
            }

            if (procedimientoAbierto != null)
            {
                sb.AppendLine($"{procedimientoAbierto} ENDP");
            }

            sb.AppendLine("END");
            return sb.ToString();
        }

        private List<LineaEnsambladorX64> ConstruirLineasEnsambladorDesdeBinario()
        {
            var lineas = new List<LineaEnsambladorX64>();
            int num = 0;
            foreach (var d in _ensambladorBinario.EntradasDatos)
            {
                lineas.Add(new LineaEnsambladorX64 { Numero = ++num, Seccion = ".data", Etiqueta = d.EtiquetaSimbolica, Instruccion = d.DeclaracionEnsamblador, Comentario = d.Comentario });
            }
            foreach (var i in _ensambladorBinario.InstruccionesMaquina)
            {
                lineas.Add(new LineaEnsambladorX64 { Numero = ++num, Seccion = ".text", Etiqueta = i.Etiqueta, Instruccion = i.InstruccionEnsamblador, Comentario = i.Comentario });
            }
            return lineas;
        }

        private string ConstruirResumenRegistros(ResultadoCodigoObjeto resultado)
        {
            var sb = new StringBuilder();
            sb.AppendLine("============================================================");
            sb.AppendLine("RESUMEN DE GENERACION DE CODIGO OBJETO (x86-64 WINDOWS 11)");
            sb.AppendLine("============================================================");
            sb.AppendLine($"Arquitectura destino      : {resultado.Arquitectura}");
            sb.AppendLine($"Instrucciones maquina x64 : {resultado.InstruccionesMaquina.Count}");
            sb.AppendLine($"Tamano ejecutable PE32+   : {resultado.BytesEjecutablePE64.Length} bytes");
            sb.AppendLine($"Reutilizaciones de reg.   : {resultado.TotalReutilizaciones}");
            sb.AppendLine($"Desalojos (Spills LRU)    : {resultado.TotalSpills}");
            sb.AppendLine();
            sb.AppendLine("--- DESCRIPTOR DE DIRECCIONES (DONDE VIVE CADA SIMBOLO) ---");
            foreach (var kv in resultado.DescriptorDirecciones)
            {
                sb.AppendLine($"  {kv.Key,-18} -> {kv.Value}");
            }
            return sb.ToString();
        }

        private string ConstruirResumenMemoria(ResultadoCodigoObjeto resultado)
        {
            var sb = new StringBuilder();
            sb.AppendLine("=====================================================================");
            sb.AppendLine("MAPA DE ADMINISTRACION DE MEMORIA (PROCESO NATIVO PE32+ WINDOWS 11)");
            sb.AppendLine("=====================================================================");
            sb.AppendLine("  Direccion Base de Imagen (ImageBase): 0x0000000140000000");
            sb.AppendLine("  Alineacion de Secciones en RAM      : 4096 bytes (0x1000 / 1 pagina)");
            sb.AppendLine("  Alineacion de Secciones en Disco    : 512 bytes  (0x0200)");
            sb.AppendLine("  Alineacion de Pila (Microsoft x64)  : 16 bytes + 32 bytes Shadow Space");
            sb.AppendLine();
            sb.AppendLine("--- DISTRIBUCION DE SEGMENTOS ---");
            foreach (var seg in resultado.SegmentosMemoria)
            {
                sb.AppendLine($"  {seg.NombreSegmento,-24} | {seg.DireccionInicioHex} .. {seg.DireccionFinHex} | Usado: {seg.TamanoUsadoBytes,5} B | {seg.Permisos}");
            }
            sb.AppendLine();
            sb.AppendLine("--- ANATOMIA DE MARCOS DE PILA (STACK FRAMES) ---");
            foreach (var marco in _registroMarcosDePilaResumen)
            {
                sb.AppendLine("  " + marco);
            }
            sb.AppendLine();
            sb.AppendLine("--- CONVENCION DE LLAMADAS MICROSOFT x64 ABI ---");
            sb.AppendLine("  Parametros 1..4 : RCX, RDX, R8, R9 (enteros/punteros)");
            sb.AppendLine("  Retorno         : RAX (enteros/punteros) | XMM0 (flotantes)");
            sb.AppendLine("  Volatiles       : RAX, RCX, RDX, R8, R9, R10, R11");
            sb.AppendLine("  No Volatiles    : RBX, RBP, RDI, RSI, RSP, R12..R15 (respaldados en pila)");
            return sb.ToString();
        }

        // =====================================================================
        // UTILIDADES DE TIPOS Y NOMBRES
        // =====================================================================
        private string InferirTipoExpresion(ExpresionAst expr)
        {
            if (expr is ExpresionLiteralCadena) return "MTX";
            if (expr is ExpresionLiteralFlotante) return "FLOT";
            if (expr is ExpresionLiteralBooleano) return "LOGI";
            if (expr is ExpresionLiteralEntero) return "COMP";
            if (expr is ExpresionVariable v)
                return _mapaTiposVariables.TryGetValue(v.NombreVariable, out string tv) ? tv : "COMP";
            if (expr is ExpresionLlamadaFuncion call)
                return _mapaTipoRetornoFunciones.TryGetValue(call.NombreFuncion, out string tr) ? tr : "COMP";
            if (expr is ExpresionUnaria un)
                return un.Operador == "NAH" ? "LOGI" : InferirTipoExpresion(un.Operando);
            if (expr is ExpresionBinaria bin)
            {
                if (EsOperadorRelacional(bin.Operador) || bin.Operador == "TMB" || bin.Operador == "OLO") return "LOGI";
                if (InferirTipoExpresion(bin.Izquierda) == "FLOT" || InferirTipoExpresion(bin.Derecha) == "FLOT") return "FLOT";
                return "COMP";
            }
            return "COMP";
        }

        private static bool EsOperadorRelacional(string op) =>
            op == ">" || op == ">=" || op == "<" || op == "<=" || op == "==" || op == "><";

        private static string ObtenerSetCcEntero(string op)
        {
            switch (op)
            {
                case ">":  return "setg";
                case ">=": return "setge";
                case "<":  return "setl";
                case "<=": return "setle";
                case "==": return "sete";
                case "><": return "setne";
                default:   return "sete";
            }
        }

        private static string ObtenerSetCcFlotante(string op)
        {
            switch (op)
            {
                case ">":  return "seta";
                case ">=": return "setae";
                case "<":  return "setb";
                case "<=": return "setbe";
                case "==": return "sete";
                case "><": return "setne";
                default:   return "sete";
            }
        }

        private static string NormalizarTipoDato(string tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo)) return "COMP";
            string t = tipo.Trim().ToUpperInvariant();
            if (t == "PTX" || t == "CAR") return "PTX";
            if (t == "CAD" || t == "MTX") return "MTX";
            if (t == "BOOL" || t == "LOGI") return "LOGI";
            if (t == "FLOT") return "FLOT";
            if (t == "NADA") return "NADA";
            return "COMP";
        }

        private static string ExtraerTipoRetornoDeSimbolo(string tipoSimbolo)
        {
            int i1 = tipoSimbolo.IndexOf('(');
            int i2 = tipoSimbolo.IndexOf(')');
            if (i1 >= 0 && i2 > i1)
            {
                return NormalizarTipoDato(tipoSimbolo.Substring(i1 + 1, i2 - i1 - 1));
            }
            return "COMP";
        }

        private static string NombreAsmVariableGlobal(string variable) => "var_" + (variable ?? "x").TrimStart('@');
        private static string NombreAsmFuncion(string funcion) => "fn_" + (funcion ?? "func").TrimStart('@');

        // =====================================================================
        // TOKENIZADOR Y ANALIZADOR SINTACTICO LIGERO DEL CODIGO FUENTE OPTIMIZADO
        // =====================================================================
        private class TokenSimple
        {
            public string Tipo { get; set; } // PALABRA, ID, NUM, CAD, OP, SIMB
            public string Valor { get; set; }
        }

        private static List<TokenSimple> TokenizarCodigoFuente(string codigo)
        {
            var lista = new List<TokenSimple>();
            if (string.IsNullOrWhiteSpace(codigo)) return lista;

            int i = 0;
            int n = codigo.Length;
            while (i < n)
            {
                char ch = codigo[i];
                if (char.IsWhiteSpace(ch)) { i++; continue; }

                // Comentario de linea //
                if (ch == '/' && i + 1 < n && codigo[i + 1] == '/')
                {
                    while (i < n && codigo[i] != '\n') i++;
                    continue;
                }

                // Cadena literal "..." o caracter '...'
                if (ch == '"' || ch == '\'')
                {
                    char comilla = ch;
                    int inicio = i++;
                    while (i < n && codigo[i] != comilla) i++;
                    if (i < n) i++;
                    lista.Add(new TokenSimple { Tipo = "CAD", Valor = codigo.Substring(inicio, i - inicio) });
                    continue;
                }

                // Identificador @nombre
                if (ch == '@')
                {
                    int inicio = i++;
                    while (i < n && (char.IsLetterOrDigit(codigo[i]) || codigo[i] == '_')) i++;
                    lista.Add(new TokenSimple { Tipo = "ID", Valor = codigo.Substring(inicio, i - inicio) });
                    continue;
                }

                // Numero entero o flotante
                if (char.IsDigit(ch))
                {
                    int inicio = i++;
                    while (i < n && (char.IsDigit(codigo[i]) || codigo[i] == '.')) i++;
                    lista.Add(new TokenSimple { Tipo = "NUM", Valor = codigo.Substring(inicio, i - inicio) });
                    continue;
                }

                // Palabra reservada (letras)
                if (char.IsLetter(ch))
                {
                    int inicio = i++;
                    while (i < n && (char.IsLetterOrDigit(codigo[i]) || codigo[i] == '_')) i++;
                    lista.Add(new TokenSimple { Tipo = "PALABRA", Valor = codigo.Substring(inicio, i - inicio).ToUpperInvariant() });
                    continue;
                }

                // Operadores de 2 caracteres
                if (i + 1 < n)
                {
                    string dos = codigo.Substring(i, 2);
                    if (dos == ">=" || dos == "<=" || dos == "==" || dos == "><" || dos == "!=")
                    {
                        lista.Add(new TokenSimple { Tipo = "OP", Valor = dos == "!=" ? "><" : dos });
                        i += 2;
                        continue;
                    }
                }

                // Operadores y simbolos de 1 caracter
                string uno = ch.ToString();
                if ("+-*/^=<>".Contains(uno))
                    lista.Add(new TokenSimple { Tipo = "OP", Valor = uno });
                else
                    lista.Add(new TokenSimple { Tipo = "SIMB", Valor = uno });
                i++;
            }
            return lista;
        }

        // Clases AST minimas y claras para traducir fielmente el codigo fuente optimizado
        private class ProgramaAst
        {
            public List<DeclaracionFuncionAst> Funciones { get; } = new List<DeclaracionFuncionAst>();
            public List<SentenciaAst> SentenciasPrincipales { get; } = new List<SentenciaAst>();
        }

        private class ParametroAst { public string TipoDato; public string NombreParametro; }
        private class DeclaracionFuncionAst
        {
            public string TipoRetorno;
            public string NombreFuncion;
            public List<ParametroAst> Parametros { get; } = new List<ParametroAst>();
            public List<SentenciaAst> Cuerpo { get; } = new List<SentenciaAst>();
        }

        private abstract class SentenciaAst { }
        private class SentenciaDeclaracion : SentenciaAst { public string TipoDato; public string NombreVariable; public ExpresionAst ExpresionInicial; }
        private class SentenciaAsignacion : SentenciaAst { public string NombreVariable; public ExpresionAst ExpresionValor; }
        private class SentenciaSalidaVa : SentenciaAst { public ExpresionAst ExpresionAMostrar; }
        private class SentenciaEntradaViene : SentenciaAst { public string NombreVariable; }
        private class SentenciaSi : SentenciaAst { public ExpresionAst Condicion; public List<SentenciaAst> BloqueVerdadero = new List<SentenciaAst>(); public List<SentenciaAst> BloqueSino = new List<SentenciaAst>(); }
        private class SentenciaCiclo : SentenciaAst { public SentenciaAst Inicializacion; public ExpresionAst Condicion; public SentenciaAst Incremento; public List<SentenciaAst> Cuerpo = new List<SentenciaAst>(); }
        private class SentenciaMientras : SentenciaAst { public ExpresionAst Condicion; public List<SentenciaAst> Cuerpo = new List<SentenciaAst>(); }
        private class SentenciaRetornoDevo : SentenciaAst { public ExpresionAst ExpresionRetorno; }
        private class SentenciaDeten : SentenciaAst { }
        private class SentenciaLlamadaSuelta : SentenciaAst { public string NombreFuncion; public List<ExpresionAst> Argumentos = new List<ExpresionAst>(); }

        private abstract class ExpresionAst { }
        private class ExpresionLiteralEntero : ExpresionAst { public long Valor; }
        private class ExpresionLiteralFlotante : ExpresionAst { public double Valor; }
        private class ExpresionLiteralBooleano : ExpresionAst { public bool Valor; }
        private class ExpresionLiteralCadena : ExpresionAst { public string ValorConComillas; }
        private class ExpresionVariable : ExpresionAst { public string NombreVariable; }
        private class ExpresionUnaria : ExpresionAst { public string Operador; public ExpresionAst Operando; }
        private class ExpresionBinaria : ExpresionAst { public string Operador; public ExpresionAst Izquierda; public ExpresionAst Derecha; }
        private class ExpresionLlamadaFuncion : ExpresionAst { public string NombreFuncion; public List<ExpresionAst> Argumentos = new List<ExpresionAst>(); }

        private class AnalizadorFuenteOptimizado
        {
            private readonly List<TokenSimple> _tokens;
            private int _pos;

            public AnalizadorFuenteOptimizado(List<TokenSimple> tokens) { _tokens = tokens; _pos = 0; }

            private TokenSimple Actual => _pos < _tokens.Count ? _tokens[_pos] : null;
            private TokenSimple Siguiente => (_pos + 1) < _tokens.Count ? _tokens[_pos + 1] : null;
            private bool Coincide(string val) { if (Actual != null && Actual.Valor == val) { _pos++; return true; } return false; }

            public ProgramaAst AnalizarPrograma()
            {
                var prog = new ProgramaAst();
                Coincide("INI");

                while (Actual != null && Actual.Valor != "FIN")
                {
                    if (Actual.Valor == "ACTIV")
                    {
                        prog.Funciones.Add(AnalizarFuncion());
                    }
                    else
                    {
                        var sent = AnalizarSentencia();
                        if (sent != null) prog.SentenciasPrincipales.Add(sent);
                        else _pos++;
                    }
                }
                Coincide("FIN");
                return prog;
            }

            private DeclaracionFuncionAst AnalizarFuncion()
            {
                Coincide("ACTIV");
                var fn = new DeclaracionFuncionAst();
                fn.TipoRetorno = Actual?.Valor ?? "NADA";
                _pos++;
                fn.NombreFuncion = Actual?.Valor ?? "@func";
                _pos++;

                if (Coincide("("))
                {
                    while (Actual != null && Actual.Valor != ")")
                    {
                        string tipoP = Actual.Valor;
                        _pos++;
                        string nomP = Actual?.Valor ?? "@p";
                        _pos++;
                        fn.Parametros.Add(new ParametroAst { TipoDato = tipoP, NombreParametro = nomP });
                        Coincide(",");
                    }
                    Coincide(")");
                }

                fn.Cuerpo.AddRange(AnalizarBloque());
                return fn;
            }

            private List<SentenciaAst> AnalizarBloque()
            {
                var lista = new List<SentenciaAst>();
                Coincide("{");
                while (Actual != null && Actual.Valor != "}" && Actual.Valor != "FIN")
                {
                    var s = AnalizarSentencia();
                    if (s != null) lista.Add(s);
                    else _pos++;
                }
                Coincide("}");
                return lista;
            }

            private SentenciaAst AnalizarSentencia()
            {
                if (Actual == null) return null;
                string v = Actual.Valor;

                // Declaracion de variable (opcionalmente precedida de NVO)
                if (v == "NVO") { _pos++; v = Actual?.Valor ?? ""; }
                if (v == "COMP" || v == "FLOT" || v == "MTX" || v == "PTX" || v == "LOGI")
                {
                    string tipo = v;
                    _pos++;
                    string nombre = Actual?.Valor ?? "@var";
                    _pos++;
                    ExpresionAst expr = null;
                    if (Coincide("=")) expr = AnalizarExpresion();
                    Coincide("~");
                    return new SentenciaDeclaracion { TipoDato = tipo, NombreVariable = nombre, ExpresionInicial = expr };
                }

                // Salida VA ( expr ) ~
                if (v == "VA")
                {
                    _pos++;
                    Coincide("(");
                    var expr = AnalizarExpresion();
                    Coincide(")");
                    Coincide("~");
                    return new SentenciaSalidaVa { ExpresionAMostrar = expr };
                }

                // Entrada VIENE ( @var ) ~
                if (v == "VIENE")
                {
                    _pos++;
                    Coincide("(");
                    string varNom = Actual?.Valor ?? "@var";
                    _pos++;
                    Coincide(")");
                    Coincide("~");
                    return new SentenciaEntradaViene { NombreVariable = varNom };
                }

                // Condicional SI ( cond ) { ... } [SINO { ... }]
                if (v == "SI")
                {
                    _pos++;
                    Coincide("(");
                    var cond = AnalizarExpresion();
                    Coincide(")");
                    var blqTrue = AnalizarBloque();
                    var blqFalse = new List<SentenciaAst>();
                    if (Coincide("SINO"))
                    {
                        blqFalse = AnalizarBloque();
                    }
                    return new SentenciaSi { Condicion = cond, BloqueVerdadero = blqTrue, BloqueSino = blqFalse };
                }

                // Ciclo FOR: CICLO ( init ; cond ; inc ) { ... }
                if (v == "CICLO")
                {
                    _pos++;
                    Coincide("(");
                    SentenciaAst init = null;
                    if (Actual != null && Actual.Valor != ";") init = AnalizarSentenciaSinFinDeLinea();
                    Coincide(";");
                    ExpresionAst cond = null;
                    if (Actual != null && Actual.Valor != ";") cond = AnalizarExpresion();
                    Coincide(";");
                    SentenciaAst inc = null;
                    if (Actual != null && Actual.Valor != ")") inc = AnalizarSentenciaSinFinDeLinea();
                    Coincide(")");
                    var cuerpo = AnalizarBloque();
                    return new SentenciaCiclo { Inicializacion = init, Condicion = cond, Incremento = inc, Cuerpo = cuerpo };
                }

                // Ciclo WHILE: MTS ( cond ) { ... }
                if (v == "MTS")
                {
                    _pos++;
                    Coincide("(");
                    var cond = AnalizarExpresion();
                    Coincide(")");
                    var cuerpo = AnalizarBloque();
                    return new SentenciaMientras { Condicion = cond, Cuerpo = cuerpo };
                }

                // Retorno DEVO [expr] ~
                if (v == "DEVO")
                {
                    _pos++;
                    ExpresionAst expr = null;
                    if (Actual != null && Actual.Valor != "~" && Actual.Valor != "}")
                        expr = AnalizarExpresion();
                    Coincide("~");
                    return new SentenciaRetornoDevo { ExpresionRetorno = expr };
                }

                if (v == "DETEN")
                {
                    _pos++;
                    Coincide("~");
                    return new SentenciaDeten();
                }

                // Asignacion o llamada a funcion iniciada con @id
                if (Actual.Tipo == "ID")
                {
                    string id = Actual.Valor;
                    _pos++;
                    if (Coincide("="))
                    {
                        var expr = AnalizarExpresion();
                        Coincide("~");
                        return new SentenciaAsignacion { NombreVariable = id, ExpresionValor = expr };
                    }
                    if (Coincide("("))
                    {
                        var args = AnalizarListaArgumentos();
                        Coincide(")");
                        Coincide("~");
                        return new SentenciaLlamadaSuelta { NombreFuncion = id, Argumentos = args };
                    }
                }

                return null;
            }

            private SentenciaAst AnalizarSentenciaSinFinDeLinea()
            {
                if (Actual == null) return null;
                string v = Actual.Valor;
                if (v == "COMP" || v == "FLOT" || v == "MTX" || v == "PTX" || v == "LOGI")
                {
                    string tipo = v;
                    _pos++;
                    string nom = Actual?.Valor ?? "@i";
                    _pos++;
                    ExpresionAst expr = null;
                    if (Coincide("=")) expr = AnalizarExpresion();
                    return new SentenciaDeclaracion { TipoDato = tipo, NombreVariable = nom, ExpresionInicial = expr };
                }
                if (Actual.Tipo == "ID")
                {
                    string nom = Actual.Valor;
                    _pos++;
                    if (Coincide("="))
                    {
                        var expr = AnalizarExpresion();
                        return new SentenciaAsignacion { NombreVariable = nom, ExpresionValor = expr };
                    }
                }
                return null;
            }

            // Gramatica de expresiones con precedencia estandar:
            // OLO -> TMB -> Relacional -> Aditiva (+,-) -> Multiplicativa (*,/) -> Potencia (^/ALA) -> Unaria (-,NAH) -> Primaria
            private ExpresionAst AnalizarExpresion() => AnalizarOr();

            private ExpresionAst AnalizarOr()
            {
                var izq = AnalizarAnd();
                while (Actual != null && Actual.Valor == "OLO")
                {
                    _pos++;
                    izq = new ExpresionBinaria { Operador = "OLO", Izquierda = izq, Derecha = AnalizarAnd() };
                }
                return izq;
            }

            private ExpresionAst AnalizarAnd()
            {
                var izq = AnalizarRelacional();
                while (Actual != null && Actual.Valor == "TMB")
                {
                    _pos++;
                    izq = new ExpresionBinaria { Operador = "TMB", Izquierda = izq, Derecha = AnalizarRelacional() };
                }
                return izq;
            }

            private ExpresionAst AnalizarRelacional()
            {
                var izq = AnalizarAditiva();
                while (Actual != null && EsOperadorRelacional(Actual.Valor))
                {
                    string op = Actual.Valor;
                    _pos++;
                    izq = new ExpresionBinaria { Operador = op, Izquierda = izq, Derecha = AnalizarAditiva() };
                }
                return izq;
            }

            private ExpresionAst AnalizarAditiva()
            {
                var izq = AnalizarMultiplicativa();
                while (Actual != null && (Actual.Valor == "+" || Actual.Valor == "-"))
                {
                    string op = Actual.Valor;
                    _pos++;
                    izq = new ExpresionBinaria { Operador = op, Izquierda = izq, Derecha = AnalizarMultiplicativa() };
                }
                return izq;
            }

            private ExpresionAst AnalizarMultiplicativa()
            {
                var izq = AnalizarPotencia();
                while (Actual != null && (Actual.Valor == "*" || Actual.Valor == "/"))
                {
                    string op = Actual.Valor;
                    _pos++;
                    izq = new ExpresionBinaria { Operador = op, Izquierda = izq, Derecha = AnalizarPotencia() };
                }
                return izq;
            }

            private ExpresionAst AnalizarPotencia()
            {
                var izq = AnalizarUnaria();
                while (Actual != null && (Actual.Valor == "^" || Actual.Valor == "ALA"))
                {
                    _pos++;
                    izq = new ExpresionBinaria { Operador = "^", Izquierda = izq, Derecha = AnalizarUnaria() };
                }
                return izq;
            }

            private ExpresionAst AnalizarUnaria()
            {
                if (Actual != null && (Actual.Valor == "-" || Actual.Valor == "NAH"))
                {
                    string op = Actual.Valor;
                    _pos++;
                    return new ExpresionUnaria { Operador = op, Operando = AnalizarUnaria() };
                }
                return AnalizarPrimaria();
            }

            private ExpresionAst AnalizarPrimaria()
            {
                if (Actual == null) return new ExpresionLiteralEntero { Valor = 0 };

                if (Coincide("("))
                {
                    var interna = AnalizarExpresion();
                    Coincide(")");
                    return interna;
                }

                if (Actual.Tipo == "NUM")
                {
                    string textoNum = Actual.Valor;
                    _pos++;
                    if (textoNum.Contains("."))
                    {
                        double.TryParse(textoNum, NumberStyles.Any, CultureInfo.InvariantCulture, out double d);
                        return new ExpresionLiteralFlotante { Valor = d };
                    }
                    long.TryParse(textoNum, NumberStyles.Any, CultureInfo.InvariantCulture, out long l);
                    return new ExpresionLiteralEntero { Valor = l };
                }

                if (Actual.Tipo == "CAD")
                {
                    string cad = Actual.Valor;
                    _pos++;
                    return new ExpresionLiteralCadena { ValorConComillas = cad };
                }

                if (Actual.Valor == "LEG") { _pos++; return new ExpresionLiteralBooleano { Valor = true }; }
                if (Actual.Valor == "MENT") { _pos++; return new ExpresionLiteralBooleano { Valor = false }; }

                if (Actual.Tipo == "ID")
                {
                    string id = Actual.Valor;
                    _pos++;
                    if (Coincide("("))
                    {
                        var args = AnalizarListaArgumentos();
                        Coincide(")");
                        return new ExpresionLlamadaFuncion { NombreFuncion = id, Argumentos = args };
                    }
                    return new ExpresionVariable { NombreVariable = id };
                }

                _pos++;
                return new ExpresionLiteralEntero { Valor = 0 };
            }

            private List<ExpresionAst> AnalizarListaArgumentos()
            {
                var args = new List<ExpresionAst>();
                while (Actual != null && Actual.Valor != ")")
                {
                    args.Add(AnalizarExpresion());
                    Coincide(",");
                }
                return args;
            }
        }
    }
}
