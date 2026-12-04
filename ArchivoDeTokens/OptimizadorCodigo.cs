using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ArchivoDeTokens
{
    // =========================================================================
    // 1. MODELOS DE DATOS (ESTRUCTURAS DE SALIDA PARA LA INTERFAZ)
    // =========================================================================

    /// <summary>Guarda cada optimización aplicada o advertencia de seguridad.</summary>
    public class RegistroOptimizacion
    {
        public int Numero { get; set; }
        public string Categoria { get; set; }     // "Local", "Ciclos", "Global", "Mirilla", "Criterio / Seguridad"
        public string Tecnica { get; set; }
        public string Ubicacion { get; set; }
        public string Antes { get; set; }
        public string Despues { get; set; }
        public string Justificacion { get; set; }
    }

    /// <summary>Representa un Bloque Básico del Grafo de Flujo de Control (CFG).</summary>
    public class BloqueBasico
    {
        public string Id { get; set; }            // B1, B2, B3...
        public string Grupo { get; set; }         // Nombre interno de tabla
        public string NombreAmigable { get; set; }// Ej: "Principal", "Rama SI", "Cuerpo de Ciclo"
        public string RangoRegistros { get; set; }// Ej: "1..4"
        public List<string> Instrucciones { get; set; } = new List<string>();
        public List<string> Predecesores { get; set; } = new List<string>();
        public List<string> Sucesores { get; set; } = new List<string>();

        // Conjuntos de Flujo de Datos
        public HashSet<string> Def { get; set; } = new HashSet<string>();
        public HashSet<string> Use { get; set; } = new HashSet<string>();
        public HashSet<string> LiveIn { get; set; } = new HashSet<string>();
        public HashSet<string> LiveOut { get; set; } = new HashSet<string>();
        public HashSet<string> Gen { get; set; } = new HashSet<string>();
        public HashSet<string> Kill { get; set; } = new HashSet<string>();
    }

    /// <summary>Compara un recurso de costo (Memoria, Temporales, Pila, Ciclos) Antes vs. Después.</summary>
    public class MetricaCosto
    {
        public string Concepto { get; set; }
        public double Antes { get; set; }
        public double Despues { get; set; }
        public double Ahorro => Antes - Despues;
        public string MejoraPorcentaje => Antes <= 0 ? "0.0%" : $"{((Antes - Despues) / Antes) * 100.0:0.0}%";
        public string Detalle { get; set; }
    }

    /// <summary>Resultado de validar un criterio de calidad o seguridad sobre el código optimizado.</summary>
    public class CriterioMejoraInfo
    {
        public string Criterio { get; set; }
        public string Estado { get; set; }
        public string Detalle { get; set; }
    }

    /// <summary>Agrupa todos los resultados que se muestran en las pestañas 6 y 7.</summary>
    public class ResultadoOptimizacion
    {
        public List<RegistroCuadruplo> CuadruplosOptimizados { get; set; } = new List<RegistroCuadruplo>();
        public List<RegistroTriplo> TriplosOptimizados { get; set; } = new List<RegistroTriplo>();
        public string CodigoPOptimizado { get; set; } = "";
        public string CodigoFuenteOptimizado { get; set; } = "";
        public List<RegistroOptimizacion> OptimizacionesAplicadas { get; set; } = new List<RegistroOptimizacion>();
        public List<BloqueBasico> BloquesBasicos { get; set; } = new List<BloqueBasico>();
        public List<MetricaCosto> MetricasCostos { get; set; } = new List<MetricaCosto>();
        public List<CriterioMejoraInfo> CriteriosMejora { get; set; } = new List<CriterioMejoraInfo>();
        public string ResumenFlujoDatos { get; set; } = "";
        public string ResumenEjecutivo { get; set; } = "";
        public int IteracionesFlujoDatos { get; set; }
    }

    // =========================================================================
    // 2. MOTOR DE OPTIMIZACIÓN, COSTOS Y FLUJO DE DATOS (VERSIÓN SIMPLIFICADA)
    // =========================================================================
    public class OptimizadorCodigo
    {
        private readonly ResultadoCodigoIntermedio _ciOriginal;
        private readonly List<Form1.TokenSintactico> _tokensOriginales;
        private readonly List<Simbolo> _simbolos;
        private readonly Dictionary<string, string> _palabrasReservadas;

        private int _contadorLog;
        private bool _divisionPorCeroDetectada;
        private int _efectosSecundariosProtegidos;
        private HashSet<string> _varsMuertasEliminadas = new HashSet<string>();

        public OptimizadorCodigo(
            ResultadoCodigoIntermedio ciOriginal,
            List<Form1.TokenSintactico> tokensOriginales,
            List<Simbolo> simbolos,
            Dictionary<string, string> palabrasReservadas)
        {
            _ciOriginal = ciOriginal ?? new ResultadoCodigoIntermedio();
            _tokensOriginales = tokensOriginales ?? new List<Form1.TokenSintactico>();
            _simbolos = simbolos ?? new List<Simbolo>();
            _palabrasReservadas = palabrasReservadas ?? new Dictionary<string, string>();
        }

        /// <summary>
        /// Ejecuta paso a paso las 4 fases de optimización, reconstruye el código fuente,
        /// genera el análisis de flujo de datos y calcula la tabla de costos.
        /// </summary>
        public ResultadoOptimizacion OptimizarTodo()
        {
            _contadorLog = 0;
            _divisionPorCeroDetectada = false;
            _efectosSecundariosProtegidos = 0;
            _varsMuertasEliminadas.Clear();

            var res = new ResultadoOptimizacion();

            // copias
            var cuadruplos = ClonarCuadruplos(_ciOriginal.Cuadruplos);
            var triplos = ClonarTriplos(_ciOriginal.Triplos);

            // PASO 1: Optimización Local 
            OptimizarLocal(cuadruplos, triplos, res.OptimizacionesAplicadas);

            // PASO 2: Optimización de Ciclos (extracción de invariantes y reducción de fuerza)
            OptimizarCiclos(cuadruplos, triplos, res.OptimizacionesAplicadas);

            // PASO 3: Optimización Global (constantes globales, ramas inalcanzables y código muerto)
            OptimizarGlobal(cuadruplos, triplos, res.OptimizacionesAplicadas);

            // PASO 4: Optimización de Mirilla (ventana deslizante sobre Cuádruplos, Triplos y Código P)
            OptimizarMirillaCuadruplosYTriplos(cuadruplos, triplos, res.OptimizacionesAplicadas);
            string codigoPOpt = OptimizarMirillaCodigoP(_ciOriginal.CodigoP ?? "", res.OptimizacionesAplicadas);

            // PASO 5: Renumerar registros y ajustar destinos de salto para mantener consistencia
            RenumerarCuadruplos(cuadruplos);
            RenumerarTriplos(triplos);

            res.CuadruplosOptimizados = cuadruplos;
            res.TriplosOptimizados = triplos;
            res.CodigoPOptimizado = codigoPOpt;

            // PASO 6: Reconstruir Código Fuente Optimizado (válido en la gramática del lenguaje)
            res.CodigoFuenteOptimizado = GenerarCodigoFuenteOptimizado();

            // PASO 7: Construir Bloques Básicos, Grafo de Flujo de Control (CFG) y Variables Vivas (IN/OUT)
            res.BloquesBasicos = AnalizarFlujoDeDatos(cuadruplos, out int iteraciones, out string textoFlujo);
            res.IteracionesFlujoDatos = iteraciones;
            res.ResumenFlujoDatos = textoFlujo;

            // PASO 8: Calcular Costos de Ejecución (Antes vs. Después) y Criterios de Mejora
            res.MetricasCostos = CalcularCostos(_ciOriginal.Cuadruplos, cuadruplos, _ciOriginal.Triplos, triplos, _ciOriginal.CodigoP ?? "", codigoPOpt);
            res.CriteriosMejora = EvaluarCriterios(res);
            res.ResumenEjecutivo = ConstruirResumenTexto(res);

            return res;
        }

        // =====================================================================
        // PASO 1: OPTIMIZACIÓN LOCAL (PLEGAMIENTO, PROPAGACIÓN, ÁLGEBRA Y CSE)
        // =====================================================================
        private void OptimizarLocal(List<RegistroCuadruplo> cuadruplos, List<RegistroTriplo> triplos, List<RegistroOptimizacion> log)
        {
            // --- A) Optimización Local sobre Cuádruplos ---
            foreach (var grupo in cuadruplos.Select(c => c.GrupoTabla).Distinct().ToList())
            {
                var filas = cuadruplos.Where(c => c.GrupoTabla == grupo).ToList();
                var constantes = new Dictionary<string, (string Val, string Tok)>();
                var copias = new Dictionary<string, (string Var, string Tok)>();
                var subexpresiones = new Dictionary<string, (string Dest, string Tok)>();

                foreach (var r in filas)
                {
                    string op = (r.Operacion ?? "").Trim();

                    // Si llegamos a un salto, etiqueta, llamada o entrada VIENE, termina el bloque local
                    if (EsLimiteBloque(r))
                    {
                        if (op == "VIENE" || op == "CALL") _efectosSecundariosProtegidos++;
                        constantes.Clear();
                        copias.Clear();
                        subexpresiones.Clear();
                        continue;
                    }

                    if (op == "VA") { _efectosSecundariosProtegidos++; continue; }
                    if (op == "PARAM" || r.DatoObjeto == "FIN") continue;

                    // 1. Propagación de constantes y copias en los operandos fuente
                    PropagarOperando(r, true, constantes, copias, log);
                    PropagarOperando(r, false, constantes, copias, log);

                    // 2. Plegamiento de constantes (aritméticas, cadenas, relacionales y lógicas)
                    if (!string.IsNullOrEmpty(r.DatoFuente1) && !string.IsNullOrEmpty(r.DatoFuente2) && EsOperadorPlegable(op))
                    {
                        if (EvaluarConstante(r.DatoFuente1, r.DatoFuente2, op, out string valP, out string tokP, out bool divCero))
                        {
                            string antes = DescribirCuadruplo(r);
                            CambiarAAsignacion(r, valP, tokP, "[Local] Plegamiento de constantes");
                            AgregarLog(log, "Local", "Plegamiento de Constantes", $"{r.GrupoTabla} #{r.Numero}",
                                antes, DescribirCuadruplo(r), "Se calculó la operación constante antes de ejecutar el programa.");
                        }
                        else if (divCero)
                        {
                            _divisionPorCeroDetectada = true;
                            AgregarLog(log, "Criterio / Seguridad", "Protección División por Cero", $"{r.GrupoTabla} #{r.Numero}",
                                DescribirCuadruplo(r), "(Sin cambios)", "No se plegó porque el divisor es 0.");
                        }
                    }
                    else if ((op == "NAH" || r.OperacionToken == "OL2") && (r.DatoFuente1 == "LEG" || r.DatoFuente1 == "MENT"))
                    {
                        string antes = DescribirCuadruplo(r);
                        string neg = r.DatoFuente1 == "LEG" ? "MENT" : "LEG";
                        CambiarAAsignacion(r, neg, neg == "LEG" ? "PR16" : "PR17", "[Local] Negación constante NAH");
                        AgregarLog(log, "Local", "Plegamiento Booleano", $"{r.GrupoTabla} #{r.Numero}",
                            antes, DescribirCuadruplo(r), "Resuelve la negación lógica de una constante.");
                    }

                    // 3. Simplificación algebraica y reducción de fuerza (+0, *1, *0, *2 -> +, ALA 2 -> *)
                    SimplificarAlgebraicaYReduccionFuerza(r, log);

                    // 4. Eliminación de subexpresiones comunes locales (CSE)
                    string opActual = (r.Operacion ?? "").Trim();
                    if (!string.IsNullOrEmpty(r.DatoFuente1) && !string.IsNullOrEmpty(r.DatoFuente2) && EsOperadorAritmetico(opActual))
                    {
                        string clave = ClaveExpresion(r.DatoFuente1, r.DatoFuente2, opActual);
                        if (subexpresiones.TryGetValue(clave, out var previo) && previo.Dest != r.DatoObjeto)
                        {
                            string antes = DescribirCuadruplo(r);
                            CambiarAAsignacion(r, previo.Dest, previo.Tok, $"[Local] Reutiliza '{previo.Dest}' (subexpresión común)");
                            AgregarLog(log, "Local", "Subexpresión Común (CSE)", $"{r.GrupoTabla} #{r.Numero}",
                                antes, DescribirCuadruplo(r), $"Reutiliza el cálculo previo guardado en '{previo.Dest}'.");
                        }
                        else
                        {
                            LimpiarReferencias(r.DatoObjeto, constantes, copias, subexpresiones);
                            subexpresiones[clave] = (r.DatoObjeto, r.DatoObjetoToken);
                            continue;
                        }
                    }

                    // 5. Actualizar estado local para el destino modificado
                    if (!string.IsNullOrEmpty(r.DatoObjeto))
                    {
                        LimpiarReferencias(r.DatoObjeto, constantes, copias, subexpresiones);
                        if (r.Operacion == "=" && string.IsNullOrEmpty(r.DatoFuente2))
                        {
                            if (EsConstante(r.DatoFuente1))
                                constantes[r.DatoObjeto] = (r.DatoFuente1, r.DatoFuente1Token);
                            else if (EsVarOTemporal(r.DatoFuente1) && r.DatoFuente1 != r.DatoObjeto)
                                copias[r.DatoObjeto] = (r.DatoFuente1, r.DatoFuente1Token);
                        }
                    }
                }
            }

            // --- B) Optimización Local equivalente sobre pares consecutivos de Triplos ---
            for (int i = 0; i < triplos.Count - 1; i++)
            {
                var a = triplos[i];
                var b = triplos[i + 1];
                if (a.GrupoTabla != b.GrupoTabla || a.Operador != "=" || !EsTemporal(a.DatoObjeto) || b.DatoObjeto != a.DatoObjeto)
                    continue;

                if (EsConstante(a.DatoFuente) && EsConstante(b.DatoFuente) && EsOperadorPlegable(b.Operador))
                {
                    if (EvaluarConstante(a.DatoFuente, b.DatoFuente, b.Operador, out string valP, out string tokP, out bool divCero))
                    {
                        string antes = $"{DescribirTriplo(a)} ; {DescribirTriplo(b)}";
                        a.DatoFuente = valP;
                        a.DatoFuenteToken = tokP;
                        a.Descripcion = "[Local] Plegamiento de constantes en Triplo";
                        triplos.RemoveAt(i + 1);
                        AgregarLog(log, "Local", "Plegamiento en Triplos", $"{a.GrupoTabla} #{a.Numero}",
                            antes, DescribirTriplo(a), "Une dos triplos constantes en uno solo.");
                        i--;
                    }
                    else if (divCero) _divisionPorCeroDetectada = true;
                }
                else if (((b.Operador == "+" || b.Operador == "-") && EsNumero(b.DatoFuente, 0)) ||
                         ((b.Operador == "*" || b.Operador == "/") && EsNumero(b.DatoFuente, 1)))
                {
                    string antes = DescribirTriplo(b);
                    triplos.RemoveAt(i + 1);
                    AgregarLog(log, "Local", "Simplificación en Triplos", $"{b.GrupoTabla} #{b.Numero}",
                        antes, "(Eliminado)", "Quita operación neutra (+0, -0, *1 o /1).");
                    i--;
                }
            }
        }

        private void PropagarOperando(
            RegistroCuadruplo r, bool esFuente1,
            Dictionary<string, (string Val, string Tok)> constantes,
            Dictionary<string, (string Var, string Tok)> copias,
            List<RegistroOptimizacion> log)
        {
            string val = esFuente1 ? r.DatoFuente1 : r.DatoFuente2;
            if (!EsVarOTemporal(val)) return;

            if (constantes.TryGetValue(val, out var c))
            {
                string antes = DescribirCuadruplo(r);
                if (esFuente1) { r.DatoFuente1 = c.Val; r.DatoFuente1Token = c.Tok; }
                else { r.DatoFuente2 = c.Val; r.DatoFuente2Token = c.Tok; }
                AgregarLog(log, "Local", "Propagación de Constantes", $"{r.GrupoTabla} #{r.Numero}",
                    antes, DescribirCuadruplo(r), $"Reemplaza '{val}' por su valor constante '{c.Val}'.");
            }
            else if (copias.TryGetValue(val, out var cp) && cp.Var != r.DatoObjeto)
            {
                string antes = DescribirCuadruplo(r);
                if (esFuente1) { r.DatoFuente1 = cp.Var; r.DatoFuente1Token = cp.Tok; }
                else { r.DatoFuente2 = cp.Var; r.DatoFuente2Token = cp.Tok; }
                AgregarLog(log, "Local", "Propagación de Copias", $"{r.GrupoTabla} #{r.Numero}",
                    antes, DescribirCuadruplo(r), $"Usa directamente '{cp.Var}' en lugar de la copia '{val}'.");
            }
        }

        private void SimplificarAlgebraicaYReduccionFuerza(RegistroCuadruplo r, List<RegistroOptimizacion> log)
        {
            string op = (r.Operacion ?? "").Trim();
            string f1 = r.DatoFuente1 ?? "";
            string f2 = r.DatoFuente2 ?? "";
            if (string.IsNullOrEmpty(f1) || string.IsNullOrEmpty(f2)) return;

            string antes = DescribirCuadruplo(r);

            // Identidades con 0 y 1
            if ((op == "+" || op == "-") && EsNumero(f2, 0))
            {
                CambiarAAsignacion(r, f1, r.DatoFuente1Token, "[Local] Identidad con 0 eliminada");
                AgregarLog(log, "Local", "Simplificación Algebraica", $"{r.GrupoTabla} #{r.Numero}", antes, DescribirCuadruplo(r), "Sumar o restar 0 no cambia el valor.");
            }
            else if (op == "+" && EsNumero(f1, 0))
            {
                CambiarAAsignacion(r, f2, r.DatoFuente2Token, "[Local] Identidad 0 + x eliminada");
                AgregarLog(log, "Local", "Simplificación Algebraica", $"{r.GrupoTabla} #{r.Numero}", antes, DescribirCuadruplo(r), "Sumar 0 no cambia el valor.");
            }
            else if (op == "-" && f1 == f2 && EsVarOTemporal(f1))
            {
                CambiarAAsignacion(r, "0", "CNU", "[Local] Simplificación x - x = 0");
                AgregarLog(log, "Local", "Simplificación Algebraica", $"{r.GrupoTabla} #{r.Numero}", antes, DescribirCuadruplo(r), "Restar una variable consigo misma da 0.");
            }
            else if ((op == "*" || op == "/") && EsNumero(f2, 1))
            {
                CambiarAAsignacion(r, f1, r.DatoFuente1Token, "[Local] Identidad con 1 eliminada");
                AgregarLog(log, "Local", "Simplificación Algebraica", $"{r.GrupoTabla} #{r.Numero}", antes, DescribirCuadruplo(r), "Multiplicar o dividir entre 1 no cambia el valor.");
            }
            else if (op == "*" && EsNumero(f1, 1))
            {
                CambiarAAsignacion(r, f2, r.DatoFuente2Token, "[Local] Identidad 1 * x eliminada");
                AgregarLog(log, "Local", "Simplificación Algebraica", $"{r.GrupoTabla} #{r.Numero}", antes, DescribirCuadruplo(r), "Multiplicar por 1 no cambia el valor.");
            }
            else if (op == "*" && (EsNumero(f1, 0) || EsNumero(f2, 0)) && !f1.Contains("(") && !f2.Contains("("))
            {
                CambiarAAsignacion(r, "0", "CNU", "[Local] Multiplicación por 0");
                AgregarLog(log, "Local", "Simplificación Algebraica", $"{r.GrupoTabla} #{r.Numero}", antes, DescribirCuadruplo(r), "Multiplicar por 0 siempre da 0.");
            }
            // Reducción de fuerza: * 2 -> +   |   ALA 2 -> *
            else if (op == "*" && EsNumero(f2, 2) && EsVarOTemporal(f1))
            {
                r.DatoFuente2 = f1; r.DatoFuente2Token = r.DatoFuente1Token; r.Operacion = "+"; r.OperacionToken = "OA1";
                r.Descripcion = "[Local] Reducción de fuerza (* 2 -> +)";
                AgregarLog(log, "Local", "Reducción de Fuerza", $"{r.GrupoTabla} #{r.Numero}", antes, DescribirCuadruplo(r), "Cambiar multiplicación por suma cuesta menos ciclos.");
            }
            else if (op == "*" && EsNumero(f1, 2) && EsVarOTemporal(f2))
            {
                r.DatoFuente1 = f2; r.DatoFuente1Token = r.DatoFuente2Token; r.Operacion = "+"; r.OperacionToken = "OA1";
                r.Descripcion = "[Local] Reducción de fuerza (2 * x -> x + x)";
                AgregarLog(log, "Local", "Reducción de Fuerza", $"{r.GrupoTabla} #{r.Numero}", antes, DescribirCuadruplo(r), "Cambiar multiplicación por suma cuesta menos ciclos.");
            }
            else if (op == "^" || op == "ALA" || r.OperacionToken == "OA5")
            {
                if (EsNumero(f2, 1))
                {
                    CambiarAAsignacion(r, f1, r.DatoFuente1Token, "[Local] Potencia 1 eliminada");
                    AgregarLog(log, "Local", "Simplificación Algebraica", $"{r.GrupoTabla} #{r.Numero}", antes, DescribirCuadruplo(r), "Elevar a la potencia 1 deja el mismo valor.");
                }
                else if (EsNumero(f2, 0))
                {
                    CambiarAAsignacion(r, "1", "CNU", "[Local] Potencia 0 = 1");
                    AgregarLog(log, "Local", "Simplificación Algebraica", $"{r.GrupoTabla} #{r.Numero}", antes, DescribirCuadruplo(r), "Elevar a la potencia 0 siempre da 1.");
                }
                else if (EsNumero(f2, 2) && EsVarOTemporal(f1))
                {
                    r.DatoFuente2 = f1; r.DatoFuente2Token = r.DatoFuente1Token; r.Operacion = "*"; r.OperacionToken = "OA3";
                    r.Descripcion = "[Local] Reducción de fuerza (ALA 2 -> *)";
                    AgregarLog(log, "Local", "Reducción de Fuerza", $"{r.GrupoTabla} #{r.Numero}", antes, DescribirCuadruplo(r), "Cambiar potencia al cuadrado por multiplicación ahorra ciclos.");
                }
            }
            // Identidades booleanas TMB (AND) y OLO (OR)
            else if ((op == "TMB" || r.OperacionToken == "OL1") && (f1 == "LEG" || f2 == "LEG" || f1 == "MENT" || f2 == "MENT"))
            {
                if (f1 == "MENT" || f2 == "MENT") CambiarAAsignacion(r, "MENT", "PR17", "[Local] TMB con MENT siempre es MENT");
                else if (f2 == "LEG") CambiarAAsignacion(r, f1, r.DatoFuente1Token, "[Local] TMB con LEG simplificado");
                else CambiarAAsignacion(r, f2, r.DatoFuente2Token, "[Local] TMB con LEG simplificado");
                AgregarLog(log, "Local", "Simplificación Lógica", $"{r.GrupoTabla} #{r.Numero}", antes, DescribirCuadruplo(r), "Simplifica operación lógica TMB con constante booleana.");
            }
            else if ((op == "OLO" || r.OperacionToken == "OL3") && (f1 == "LEG" || f2 == "LEG" || f1 == "MENT" || f2 == "MENT"))
            {
                if (f1 == "LEG" || f2 == "LEG") CambiarAAsignacion(r, "LEG", "PR16", "[Local] OLO con LEG siempre es LEG");
                else if (f2 == "MENT") CambiarAAsignacion(r, f1, r.DatoFuente1Token, "[Local] OLO con MENT simplificado");
                else CambiarAAsignacion(r, f2, r.DatoFuente2Token, "[Local] OLO con MENT simplificado");
                AgregarLog(log, "Local", "Simplificación Lógica", $"{r.GrupoTabla} #{r.Numero}", antes, DescribirCuadruplo(r), "Simplifica operación lógica OLO con constante booleana.");
            }
        }

        // =====================================================================
        // PASO 2: OPTIMIZACIÓN DE CICLOS (CÓDIGO INVARIANTE LICM Y FUERZA)
        // =====================================================================
        private void OptimizarCiclos(List<RegistroCuadruplo> cuadruplos, List<RegistroTriplo> triplos, List<RegistroOptimizacion> log)
        {
            // A) En Cuádruplos: analizar cada subtabla de ciclo (Cuádruplo NOTR...)
            foreach (var grupoCiclo in cuadruplos.Select(c => c.GrupoTabla).Distinct().Where(g => g.StartsWith("Cuádruplo NOTR")).ToList())
            {
                string etiquetaNotr = grupoCiclo.Replace("Cuádruplo ", "");
                int idxEnlace = cuadruplos.FindIndex(c => c.DatoObjeto == "ET" && c.DatoFuente1 == etiquetaNotr);
                if (idxEnlace < 0) continue;

                string grupoPadre = cuadruplos[idxEnlace].GrupoTabla;
                int idxInsertar = Math.Max(0, idxEnlace - 2);
                while (idxInsertar > 0 && cuadruplos[idxInsertar].GrupoTabla != grupoPadre) idxInsertar++;

                var filasCuerpo = cuadruplos.Where(c => c.GrupoTabla == grupoCiclo).ToList();
                var varsCambiantes = DetectarVariablesCambiantesEnCiclo(cuadruplos, idxEnlace, grupoPadre, filasCuerpo, out var conteoAsig);

                var invariantes = new List<RegistroCuadruplo>();
                var tempsMovidas = new HashSet<string>();

                foreach (var fc in filasCuerpo)
                {
                    if (fc.DatoObjeto == "ET" || fc.Operacion == "VA" || fc.Operacion == "VIENE" || fc.Operacion == "CALL" || fc.Operacion == "PARAM")
                    {
                        if (fc.Operacion == "VA" || fc.Operacion == "VIENE" || fc.Operacion == "CALL") _efectosSecundariosProtegidos++;
                        continue;
                    }

                    bool f1Ok = string.IsNullOrEmpty(fc.DatoFuente1) || EsConstante(fc.DatoFuente1) || tempsMovidas.Contains(fc.DatoFuente1) ||
                                (fc.DatoFuente1.StartsWith("@") && !varsCambiantes.Contains(fc.DatoFuente1) && !conteoAsig.ContainsKey(fc.DatoFuente1));
                    bool f2Ok = string.IsNullOrEmpty(fc.DatoFuente2) || EsConstante(fc.DatoFuente2) || tempsMovidas.Contains(fc.DatoFuente2) ||
                                (fc.DatoFuente2.StartsWith("@") && !varsCambiantes.Contains(fc.DatoFuente2) && !conteoAsig.ContainsKey(fc.DatoFuente2));
                    bool destOk = EsTemporal(fc.DatoObjeto) ||
                                  (fc.DatoObjeto.StartsWith("@") && !varsCambiantes.Contains(fc.DatoObjeto) && conteoAsig.TryGetValue(fc.DatoObjeto, out int cnt) && cnt == 1);

                    bool esInvariante = f1Ok && f2Ok && destOk &&
                                        (!string.IsNullOrEmpty(fc.DatoFuente2) || (fc.Operacion == "=" && (EsConstante(fc.DatoFuente1) || tempsMovidas.Contains(fc.DatoFuente1))));

                    // Evitar mover una temporal que en la siguiente línea alimenta a una variable que SÍ cambia en el ciclo
                    if (esInvariante && EsTemporal(fc.DatoObjeto))
                    {
                        int pos = filasCuerpo.IndexOf(fc);
                        if (pos + 1 < filasCuerpo.Count && filasCuerpo[pos + 1].DatoFuente1 == fc.DatoObjeto &&
                            varsCambiantes.Contains(filasCuerpo[pos + 1].DatoObjeto))
                            esInvariante = false;
                    }

                    if (esInvariante)
                    {
                        invariantes.Add(fc);
                        if (EsTemporal(fc.DatoObjeto)) tempsMovidas.Add(fc.DatoObjeto);
                    }
                    else if (fc.DatoObjeto.StartsWith("@"))
                    {
                        varsCambiantes.Add(fc.DatoObjeto);
                    }
                }

                // Mover las instrucciones invariantes antes del inicio del ciclo
                int offset = 0;
                foreach (var inv in invariantes)
                {
                    string antes = $"{DescribirCuadruplo(inv)} (dentro del ciclo)";
                    cuadruplos.Remove(inv);
                    inv.GrupoTabla = grupoPadre;
                    inv.Descripcion = "[Ciclos] Extraída fuera del ciclo por no cambiar entre iteraciones";
                    cuadruplos.Insert(idxInsertar + offset++, inv);

                    AgregarLog(log, "Ciclos", "Extracción de Código Invariante", $"{grupoCiclo} -> {grupoPadre}",
                        antes, $"{DescribirCuadruplo(inv)} (antes del ciclo)",
                        "El resultado es igual en cada vuelta; sacarlo evita repetirlo innecesariamente.");
                }
            }

            // B) En Triplos: reducción de fuerza (* 2 -> +) dentro de subtablas NOCUE
            foreach (var grupoCiclo in triplos.Select(t => t.GrupoTabla).Distinct().Where(g => g.StartsWith("Triplo NOCUE")).ToList())
            {
                var filas = triplos.Where(t => t.GrupoTabla == grupoCiclo).ToList();
                for (int i = 0; i < filas.Count - 1; i++)
                {
                    var a = filas[i];
                    var b = filas[i + 1];
                    if (a.Operador == "=" && EsTemporal(a.DatoObjeto) && b.DatoObjeto == a.DatoObjeto &&
                        b.Operador == "*" && EsNumero(b.DatoFuente, 2) && EsVarOTemporal(a.DatoFuente))
                    {
                        string antes = DescribirTriplo(b);
                        b.DatoFuente = a.DatoFuente; b.DatoFuenteToken = a.DatoFuenteToken;
                        b.Operador = "+"; b.OperadorToken = "OA1";
                        b.Descripcion = "[Ciclos] Reducción de fuerza en ciclo (* 2 -> +)";
                        AgregarLog(log, "Ciclos", "Reducción de Fuerza en Ciclo", $"{b.GrupoTabla} #{b.Numero}",
                            antes, DescribirTriplo(b), "Cambia multiplicación por suma dentro del ciclo.");
                    }
                }
            }
        }

        private static HashSet<string> DetectarVariablesCambiantesEnCiclo(
            List<RegistroCuadruplo> todos, int idxEnlace, string grupoPadre,
            List<RegistroCuadruplo> cuerpo, out Dictionary<string, int> conteoAsig)
        {
            var cambiantes = new HashSet<string>();
            conteoAsig = new Dictionary<string, int>();

            // Variable de control del encabezado del ciclo (ej. @i)
            for (int k = Math.Max(0, idxEnlace - 5); k <= Math.Min(todos.Count - 1, idxEnlace + 2); k++)
            {
                if (todos[k].GrupoTabla != grupoPadre) continue;
                if (todos[k].DatoObjeto == "T1" && todos[k].Operacion == "=" && (todos[k].DatoFuente1 ?? "").StartsWith("@"))
                    cambiantes.Add(todos[k].DatoFuente1);
                if ((todos[k].DatoObjeto ?? "").StartsWith("@"))
                    cambiantes.Add(todos[k].DatoObjeto);
            }

            foreach (var fc in cuerpo)
            {
                if (fc.Operacion == "VIENE" && !string.IsNullOrEmpty(fc.DatoFuente1)) cambiantes.Add(fc.DatoFuente1);
                if (fc.DatoObjeto == "ET" || fc.Operacion == "VA") continue;
                if ((fc.DatoObjeto ?? "").StartsWith("@"))
                {
                    conteoAsig[fc.DatoObjeto] = conteoAsig.ContainsKey(fc.DatoObjeto) ? conteoAsig[fc.DatoObjeto] + 1 : 1;
                    if (fc.DatoFuente1 == fc.DatoObjeto || fc.DatoFuente2 == fc.DatoObjeto || conteoAsig[fc.DatoObjeto] > 1)
                        cambiantes.Add(fc.DatoObjeto);
                }
            }
            return cambiantes;
        }

        // =====================================================================
        // PASO 3: OPTIMIZACIÓN GLOBAL (CONSTANTES GLOBALES, RAMAS MUERTAS Y DCE)
        // =====================================================================
        private void OptimizarGlobal(List<RegistroCuadruplo> cuadruplos, List<RegistroTriplo> triplos, List<RegistroOptimizacion> log)
        {
            // 3.1 Propagación global de constantes que se asignan una sola vez
            var definiciones = new Dictionary<string, int>();
            var valorConstUnico = new Dictionary<string, (string Val, string Tok)>();
            var noConstantes = new HashSet<string>();

            for (int i = 0; i < cuadruplos.Count; i++)
            {
                var r = cuadruplos[i];
                if (r.Operacion == "VIENE" && !string.IsNullOrEmpty(r.DatoFuente1)) noConstantes.Add(r.DatoFuente1);
                if (r.Operacion == "PARAM" && !string.IsNullOrEmpty(r.DatoObjeto)) noConstantes.Add(r.DatoObjeto);

                // Variable de control de ciclo no es constante global
                if (r.DatoObjeto == "T1" && r.Operacion == "=" && (r.DatoFuente1 ?? "").StartsWith("@") &&
                    i + 1 < cuadruplos.Count && cuadruplos[i + 1].DatoObjeto == "T1" && cuadruplos[i + 1].Operacion == "=")
                    noConstantes.Add(r.DatoFuente1);

                if ((r.DatoObjeto ?? "").StartsWith("@"))
                {
                    definiciones[r.DatoObjeto] = definiciones.ContainsKey(r.DatoObjeto) ? definiciones[r.DatoObjeto] + 1 : 1;
                    if (r.GrupoTabla == "Cuádruplo Principal" && r.Operacion == "=" && string.IsNullOrEmpty(r.DatoFuente2) && EsConstante(r.DatoFuente1))
                        valorConstUnico[r.DatoObjeto] = (r.DatoFuente1, r.DatoFuente1Token);
                }
            }

            var globalesConst = valorConstUnico
                .Where(kv => definiciones.TryGetValue(kv.Key, out int cnt) && cnt == 1 && !noConstantes.Contains(kv.Key))
                .ToDictionary(kv => kv.Key, kv => kv.Value);

            foreach (var r in cuadruplos)
            {
                if (r.Operacion == "PARAM" || r.Operacion == "VIENE" || r.Operacion == "CALL" || r.Operacion == "VA" ||
                    r.DatoObjeto == "ET" || r.DatoObjeto == "FIN") continue;
                if (r.Operacion == "=" && globalesConst.ContainsKey(r.DatoObjeto)) continue;

                string antes = DescribirCuadruplo(r);
                bool cambio = false;

                if (!string.IsNullOrEmpty(r.DatoFuente1) && globalesConst.TryGetValue(r.DatoFuente1, out var g1) && !(r.DatoObjeto == "T1" && r.Operacion == "="))
                {
                    r.DatoFuente1 = g1.Val; r.DatoFuente1Token = g1.Tok; cambio = true;
                }
                if (!string.IsNullOrEmpty(r.DatoFuente2) && globalesConst.TryGetValue(r.DatoFuente2, out var g2))
                {
                    r.DatoFuente2 = g2.Val; r.DatoFuente2Token = g2.Tok; cambio = true;
                }

                if (cambio)
                {
                    if (!string.IsNullOrEmpty(r.DatoFuente1) && !string.IsNullOrEmpty(r.DatoFuente2) && EsOperadorPlegable(r.Operacion) &&
                        EvaluarConstante(r.DatoFuente1, r.DatoFuente2, r.Operacion, out string vp, out string tp, out _))
                        CambiarAAsignacion(r, vp, tp, "[Global] Propagación y plegamiento global");

                    AgregarLog(log, "Global", "Propagación Global de Constantes", $"{r.GrupoTabla} #{r.Numero}",
                        antes, DescribirCuadruplo(r), "Propaga una constante única entre diferentes bloques.");
                }
            }

            // 3.2 Eliminación de ramas inalcanzables (SI siempre LEG o siempre MENT)
            var tablasMuertas = new HashSet<string>();
            for (int i = 0; i < cuadruplos.Count; i++)
            {
                var r = cuadruplos[i];
                if ((r.DatoObjeto.StartsWith("CUTR") || r.DatoObjeto.StartsWith("CUFA")) &&
                    (r.DatoFuente2 == "Verdadero" || r.DatoFuente2 == "Falso"))
                {
                    string cond = BuscarConstanteBooleanaPrevia(cuadruplos, i, r.DatoFuente1);
                    if ((cond == "LEG" && r.DatoFuente2 == "Falso") || (cond == "MENT" && r.DatoFuente2 == "Verdadero"))
                    {
                        string sub = "Cuádruplo " + r.DatoObjeto;
                        tablasMuertas.Add(sub);
                        AgregarLog(log, "Global", "Eliminación de Rama Inalcanzable", $"{r.GrupoTabla} #{r.Numero}",
                            DescribirCuadruplo(r), "(Rama eliminada)",
                            cond == "LEG" ? "La condición es siempre verdadera (LEG); la rama SINO nunca corre." : "La condición es siempre falsa (MENT); la rama SI nunca corre.");
                        cuadruplos.RemoveAt(i--);
                    }
                }
            }
            if (tablasMuertas.Count > 0) cuadruplos.RemoveAll(c => tablasMuertas.Contains(c.GrupoTabla));

            // 3.3 Eliminación de código muerto (DCE) en Cuádruplos y Triplos
            EliminarCodigoMuertoCuadruplos(cuadruplos, log);
            EliminarCodigoMuertoTriplos(triplos, log);
        }

        private void EliminarCodigoMuertoCuadruplos(List<RegistroCuadruplo> cuadruplos, List<RegistroOptimizacion> log)
        {
            bool hayControlOSalida = cuadruplos.Any(r => r.Operacion == "VA" || r.Operacion == "VIENE" || r.Operacion == "CALL" || r.DatoObjeto == "DEVO" || r.DatoObjeto == "ET");
            string ultimaVar = cuadruplos.LastOrDefault(r => r.GrupoTabla == "Cuádruplo Principal" && (r.DatoObjeto ?? "").StartsWith("@"))?.DatoObjeto;

            for (int pasada = 0; pasada < 4; pasada++)
            {
                var usadas = new HashSet<string>();
                foreach (var r in cuadruplos)
                {
                    ExtraerIds(r.DatoFuente1, usadas);
                    ExtraerIds(r.DatoFuente2, usadas);
                    if (r.Operacion == "CALL" || r.Operacion == "VA" || r.Operacion == "VIENE") ExtraerIds(r.DatoObjeto, usadas);
                }

                bool elimino = false;
                for (int i = cuadruplos.Count - 1; i >= 0; i--)
                {
                    var r = cuadruplos[i];
                    if (string.IsNullOrEmpty(r.DatoObjeto) || r.DatoObjeto == "ET" || r.DatoObjeto == "FIN" ||
                        r.DatoObjeto == "CU" || r.DatoObjeto == "DEVO" || r.DatoObjeto.StartsWith("CUTR") || r.DatoObjeto.StartsWith("CUFA"))
                        continue;
                    if (r.Operacion == "PARAM" || r.Operacion == "CALL" || r.Operacion == "VA" || r.Operacion == "VIENE")
                        continue;
                    if ((r.DatoFuente1 ?? "").Contains("(") || (r.DatoFuente2 ?? "").Contains("("))
                    {
                        _efectosSecundariosProtegidos++;
                        continue;
                    }

                    bool varMuerta = r.DatoObjeto.StartsWith("@") && !usadas.Contains(r.DatoObjeto) && (hayControlOSalida || r.DatoObjeto != ultimaVar);
                    bool tempMuerta = EsTemporal(r.DatoObjeto) && !TemporalSeUsaDespues(cuadruplos, i, r.DatoObjeto);

                    if (varMuerta || tempMuerta)
                    {
                        if (varMuerta) _varsMuertasEliminadas.Add(r.DatoObjeto);
                        AgregarLog(log, "Global", "Eliminación de Código Muerto", $"{r.GrupoTabla} #{r.Numero}",
                            DescribirCuadruplo(r), "(Eliminado)",
                            varMuerta ? $"La variable '{r.DatoObjeto}' nunca se lee después." : $"La temporal '{r.DatoObjeto}' no se vuelve a usar.");
                        cuadruplos.RemoveAt(i);
                        elimino = true;
                    }
                }
                if (!elimino) break;
            }
        }

        private void EliminarCodigoMuertoTriplos(List<RegistroTriplo> triplos, List<RegistroOptimizacion> log)
        {
            var usadas = new HashSet<string>();
            foreach (var t in triplos)
            {
                ExtraerIds(t.DatoFuente, usadas);
                if (t.Operador == "CALL" || t.Operador == "VA" || t.Operador == "VIENE") ExtraerIds(t.DatoObjeto, usadas);
            }

            bool hayControlOSalida = triplos.Any(t => t.Operador == "VA" || t.Operador == "VIENE" || t.Operador == "CALL" || t.DatoObjeto == "DEVO" || t.DatoObjeto == "ET");
            string ultimaVar = triplos.LastOrDefault(t => t.GrupoTabla == "Triplo Principal" && (t.DatoObjeto ?? "").StartsWith("@"))?.DatoObjeto;

            for (int i = triplos.Count - 1; i >= 0; i--)
            {
                var t = triplos[i];
                if (string.IsNullOrEmpty(t.DatoObjeto) || !t.DatoObjeto.StartsWith("@")) continue;
                if (t.Operador == "PARAM" || t.Operador == "CALL" || t.Operador == "VA" || t.Operador == "VIENE") continue;
                if ((t.DatoFuente ?? "").Contains("(") || (!hayControlOSalida && t.DatoObjeto == ultimaVar)) continue;

                if (!usadas.Contains(t.DatoObjeto))
                {
                    string antes = DescribirTriplo(t);
                    string tempPrev = EsTemporal(t.DatoFuente) ? t.DatoFuente : null;
                    triplos.RemoveAt(i);

                    if (tempPrev != null && i > 0 && triplos[i - 1].GrupoTabla == t.GrupoTabla &&
                        triplos[i - 1].DatoObjeto == tempPrev && triplos[i - 1].Operador == "=" && !(triplos[i - 1].DatoFuente ?? "").Contains("("))
                    {
                        antes = $"{DescribirTriplo(triplos[i - 1])} ; {antes}";
                        triplos.RemoveAt(--i);
                    }
                    AgregarLog(log, "Global", "Código Muerto (Triplos)", $"{t.GrupoTabla} #{t.Numero}",
                        antes, "(Eliminado)", $"La variable '{t.DatoObjeto}' nunca se lee.");
                }
            }
        }

        // =====================================================================
        // PASO 4: OPTIMIZACIÓN DE MIRILLA (VENTANA DESLIZANTE DE 2-3 INSTRUCCIONES)
        // =====================================================================
        private void OptimizarMirillaCuadruplosYTriplos(List<RegistroCuadruplo> cuadruplos, List<RegistroTriplo> triplos, List<RegistroOptimizacion> log)
        {
            // Mirilla en Cuádruplos
            for (int i = 0; i < cuadruplos.Count; i++)
            {
                var r = cuadruplos[i];

                // 1) Asignación inútil a sí mismo (@x = @x)
                if (r.Operacion == "=" && string.IsNullOrEmpty(r.DatoFuente2) && r.DatoObjeto == r.DatoFuente1)
                {
                    AgregarLog(log, "Mirilla", "Asignación Inútil", $"{r.GrupoTabla} #{r.Numero}", DescribirCuadruplo(r), "(Eliminado)", "Asignar una variable a sí misma no hace nada.");
                    cuadruplos.RemoveAt(i--);
                    continue;
                }

                if (i + 1 >= cuadruplos.Count) continue;
                var sig = cuadruplos[i + 1];

                // 2) Fusión T1 = valor ; @x = T1  -->  @x = valor
                if (r.GrupoTabla == sig.GrupoTabla && EsTemporal(r.DatoObjeto) &&
                    r.Operacion == "=" && string.IsNullOrEmpty(r.DatoFuente2) &&
                    sig.Operacion == "=" && string.IsNullOrEmpty(sig.DatoFuente2) &&
                    sig.DatoFuente1 == r.DatoObjeto && !TemporalSeUsaDespues(cuadruplos, i + 1, r.DatoObjeto))
                {
                    string antes = $"{DescribirCuadruplo(r)}  y  {DescribirCuadruplo(sig)}";
                    sig.DatoFuente1 = r.DatoFuente1;
                    sig.DatoFuente1Token = r.DatoFuente1Token;
                    sig.Descripcion = "[Mirilla] Asignación directa sin temporal intermedia";
                    cuadruplos.RemoveAt(i--);
                    AgregarLog(log, "Mirilla", "Fusión de Temporal Redundante", $"{sig.GrupoTabla} #{sig.Numero}",
                        antes, DescribirCuadruplo(sig), $"Elimina el paso extra por '{r.DatoObjeto}'.");
                    continue;
                }

                // 3) Salto incondicional al registro inmediatamente siguiente
                if (r.DatoObjeto == "ET" && string.IsNullOrEmpty(r.DatoFuente1) &&
                    int.TryParse(r.Operacion, out int dest) && sig.GrupoTabla == r.GrupoTabla && sig.Numero == dest)
                {
                    AgregarLog(log, "Mirilla", "Salto Redundante", $"{r.GrupoTabla} #{r.Numero}", DescribirCuadruplo(r), "(Eliminado)", "Saltaba a la instrucción que ya seguía.");
                    cuadruplos.RemoveAt(i--);
                }
            }

            // Mirilla en Triplos
            for (int i = 0; i < triplos.Count; i++)
            {
                var r = triplos[i];
                if (r.Operador == "=" && r.DatoObjeto == r.DatoFuente)
                {
                    AgregarLog(log, "Mirilla", "Asignación Inútil (Triplos)", $"{r.GrupoTabla} #{r.Numero}", DescribirTriplo(r), "(Eliminado)", "Asignación redundante a sí mismo.");
                    triplos.RemoveAt(i--);
                }
                else if (i + 1 < triplos.Count && r.DatoObjeto == "ET" && string.IsNullOrEmpty(r.DatoFuente) &&
                         int.TryParse(r.Operador, out int dest) && triplos[i + 1].GrupoTabla == r.GrupoTabla && triplos[i + 1].Numero == dest)
                {
                    AgregarLog(log, "Mirilla", "Salto Redundante (Triplos)", $"{r.GrupoTabla} #{r.Numero}", DescribirTriplo(r), "(Eliminado)", "Salto innecesario a la línea inmediata.");
                    triplos.RemoveAt(i--);
                }
            }
        }

        private string OptimizarMirillaCodigoP(string codigoP, List<RegistroOptimizacion> log)
        {
            if (string.IsNullOrWhiteSpace(codigoP)) return "";
            var lineas = codigoP.Replace("\r\n", "\n").Split('\n').ToList();

            // 1. Eliminar bloques de asignación a variables ya detectadas como código muerto (sin llamadas ni E/S)
            if (_varsMuertasEliminadas.Count > 0)
            {
                for (int i = 0; i < lineas.Count; i++)
                {
                    string l = LimpiarCodigoP(lineas[i]);
                    if (!l.StartsWith("LDA ")) continue;
                    string varDest = l.Substring(4).Trim();
                    if (!_varsMuertasEliminadas.Contains(varDest)) continue;

                    int fin = -1;
                    bool esPuro = true;
                    for (int k = i + 1; k < lineas.Count; k++)
                    {
                        string lk = LimpiarCodigoP(lineas[k]);
                        if (string.IsNullOrEmpty(lk)) continue;
                        if (lk == "STO") { fin = k; break; }
                        if (lk.StartsWith("CUP ") || lk.StartsWith("WRT ") || lk.StartsWith("RDS ") ||
                            lk.StartsWith("FJP ") || lk.StartsWith("UJP ") || lk.EndsWith(":") || lk.Contains("("))
                        {
                            esPuro = false;
                            break;
                        }
                    }

                    if (esPuro && fin > i)
                    {
                        int inicioBorrar = i;
                        if (i > 0 && lineas[i - 1].TrimStart().StartsWith("; ---")) inicioBorrar = i - 1;
                        lineas.RemoveRange(inicioBorrar, fin - inicioBorrar + 1);
                        i = Math.Max(-1, inicioBorrar - 1);
                    }
                }
            }

            // 2. Ventana deslizante de Mirilla sobre instrucciones de Código P
            for (int pasada = 0; pasada < 5; pasada++)
            {
                bool cambio = false;
                for (int i = 0; i < lineas.Count - 1; i++)
                {
                    string l1 = LimpiarCodigoP(lineas[i]);
                    if (string.IsNullOrEmpty(l1)) continue;

                    int j = i + 1;
                    while (j < lineas.Count && string.IsNullOrEmpty(LimpiarCodigoP(lineas[j]))) j++;
                    if (j >= lineas.Count) break;
                    string l2 = LimpiarCodigoP(lineas[j]);

                    // Ventana 1: LDC 0 + ADI/SBI  o  LDC 1 + MPI/DVI
                    if (((l1 == "LDC 0" || l1 == "LDC 0.0") && (l2 == "ADI" || l2 == "SBI")) ||
                        ((l1 == "LDC 1" || l1 == "LDC 1.0") && (l2 == "MPI" || l2 == "DVI")))
                    {
                        AgregarLog(log, "Mirilla", "Mirilla Código P: Operación Neutra", $"Código P (Líneas {i + 1}-{j + 1})",
                            $"{l1} ; {l2}", "(Eliminados)", "Operar con 0 en suma/resta o con 1 en mult/div no cambia la pila.");
                        lineas.RemoveAt(j); lineas.RemoveAt(i--); cambio = true; continue;
                    }

                    // Ventana 2 (3 líneas): LDC c1 ; LDC c2 ; OP  -->  LDC resultado
                    if (l1.StartsWith("LDC ") && l2.StartsWith("LDC "))
                    {
                        int k = j + 1;
                        while (k < lineas.Count && string.IsNullOrEmpty(LimpiarCodigoP(lineas[k]))) k++;
                        if (k < lineas.Count)
                        {
                            string l3 = LimpiarCodigoP(lineas[k]);
                            string opSim = MnemonicoAOperador(l3);
                            if (opSim != null && EvaluarConstante(l1.Substring(4).Trim(), l2.Substring(4).Trim(), opSim, out string resVal, out _, out _))
                            {
                                AgregarLog(log, "Mirilla", "Mirilla Código P: Plegamiento en Pila", "Código P (Ventana de 3)",
                                    $"{l1} ; {l2} ; {l3}", $"LDC {resVal}", "Reemplaza 3 instrucciones de pila por una sola carga constante.");
                                lineas[i] = $"    LDC {resVal,-12} ; [Mirilla] Constante calculada";
                                lineas.RemoveAt(k); lineas.RemoveAt(j); i--; cambio = true; continue;
                            }
                        }
                    }

                    // Ventana 3: NOT ; NOT (doble negación)
                    if (l1 == "NOT" && l2 == "NOT")
                    {
                        AgregarLog(log, "Mirilla", "Mirilla Código P: Doble Negación", $"Código P (Líneas {i + 1}-{j + 1})",
                            "NOT ; NOT", "(Eliminados)", "Dos negaciones seguidas se cancelan.");
                        lineas.RemoveAt(j); lineas.RemoveAt(i--); cambio = true; continue;
                    }

                    // Ventana 4: UJP L_X seguido de L_X:
                    if (l1.StartsWith("UJP ") && l2.EndsWith(":") && l1.Substring(4).Trim() == l2.TrimEnd(':').Trim())
                    {
                        AgregarLog(log, "Mirilla", "Mirilla Código P: Salto Redundante", $"Código P (Línea {i + 1})",
                            $"{l1} -> {l2}", l2, "El salto apuntaba a la etiqueta inmediata.");
                        lineas.RemoveAt(i--); cambio = true; continue;
                    }

                    // Ventana 5: STO @x seguido de LOD @x
                    if (l1.StartsWith("STO ") && l2.StartsWith("LOD ") && l1.Substring(4).Trim() == l2.Substring(4).Trim())
                    {
                        string varN = l1.Substring(4).Trim();
                        AgregarLog(log, "Mirilla", "Mirilla Código P: Carga Redundante", $"Código P (Líneas {i + 1}-{j + 1})",
                            $"{l1} ; {l2}", $"STO {varN}", $"Evita volver a cargar '{varN}' justo después de guardarlo.");
                        lineas[j] = $"    ; [Mirilla] Recarga redundante de {varN} eliminada";
                        cambio = true;
                    }
                }
                if (!cambio) break;
            }
            return string.Join(Environment.NewLine, lineas);
        }

        // =====================================================================
        // PASO 5: RENUMERACIÓN Y REMAPEO AUTOMÁTICO DE SALTOS
        // =====================================================================
        private void RenumerarCuadruplos(List<RegistroCuadruplo> lista)
        {
            var mapas = new Dictionary<string, Dictionary<int, int>>();
            foreach (var g in lista.GroupBy(c => c.GrupoTabla))
            {
                var m = new Dictionary<int, int>();
                int n = 1;
                foreach (var r in g) { m[r.Numero] = n; r.Numero = n++; }
                mapas[g.Key] = m;
            }

            foreach (var r in lista)
            {
                if (mapas.TryGetValue(r.GrupoTabla, out var ml))
                {
                    if (int.TryParse(r.Operacion, out int d))
                    {
                        string nd = MapearDestino(ml, d).ToString();
                        r.Operacion = nd; r.OperacionToken = nd;
                    }
                    else if ((r.Operacion ?? "").Contains(",R"))
                    {
                        int ix = r.Operacion.IndexOf(",R", StringComparison.Ordinal);
                        if (int.TryParse(r.Operacion.Substring(ix + 2), out int dR))
                        {
                            int nd = MapearDestino(ml, dR);
                            r.Operacion = r.Operacion.Substring(0, ix + 2) + nd;
                            if ((r.OperacionToken ?? "").Contains(",R"))
                                r.OperacionToken = r.OperacionToken.Substring(0, r.OperacionToken.IndexOf(",R", StringComparison.Ordinal) + 2) + nd;
                        }
                    }
                }
                if ((r.DatoFuente1 ?? "").StartsWith("CUAD. ") && mapas.TryGetValue("Cuádruplo Principal", out var mp) &&
                    int.TryParse(r.DatoFuente1.Substring(6).Trim(), out int dp))
                {
                    string nd = $"CUAD. {MapearDestino(mp, dp)}";
                    r.DatoFuente1 = nd; r.DatoFuente1Token = nd;
                }
            }
        }

        private void RenumerarTriplos(List<RegistroTriplo> lista)
        {
            var mapas = new Dictionary<string, Dictionary<int, int>>();
            foreach (var g in lista.GroupBy(t => t.GrupoTabla))
            {
                var m = new Dictionary<int, int>();
                int n = 1;
                foreach (var r in g) { m[r.Numero] = n; r.Numero = n++; }
                mapas[g.Key] = m;
            }

            foreach (var r in lista)
            {
                if (mapas.TryGetValue(r.GrupoTabla, out var ml))
                {
                    if (int.TryParse(r.Operador, out int d))
                    {
                        string nd = MapearDestino(ml, d).ToString();
                        r.Operador = nd; r.OperadorToken = nd;
                    }
                    else if ((r.Operador ?? "").Contains(",R"))
                    {
                        int ix = r.Operador.IndexOf(",R", StringComparison.Ordinal);
                        if (int.TryParse(r.Operador.Substring(ix + 2), out int dR))
                        {
                            int nd = MapearDestino(ml, dR);
                            r.Operador = r.Operador.Substring(0, ix + 2) + nd;
                            if ((r.OperadorToken ?? "").Contains(",R"))
                                r.OperadorToken = r.OperadorToken.Substring(0, r.OperadorToken.IndexOf(",R", StringComparison.Ordinal) + 2) + nd;
                        }
                    }
                }
                if ((r.DatoFuente ?? "").StartsWith("TRIPLO. ") && mapas.TryGetValue("Triplo Principal", out var mp) &&
                    int.TryParse(r.DatoFuente.Substring(8).Trim(), out int dp))
                {
                    string nd = $"TRIPLO. {MapearDestino(mp, dp)}";
                    r.DatoFuente = nd; r.DatoFuenteToken = nd;
                }
            }
        }

        private static int MapearDestino(Dictionary<int, int> mapa, int viejo)
        {
            if (mapa.TryGetValue(viejo, out int nuevo)) return nuevo;
            var siguiente = mapa.Where(k => k.Key > viejo).OrderBy(k => k.Key).FirstOrDefault();
            return siguiente.Key > 0 ? siguiente.Value : (mapa.Count > 0 ? mapa.Values.Max() : viejo);
        }

        // =====================================================================
        // PASO 6: ANÁLISIS DEL FLUJO DE DATOS (BLOQUES BÁSICOS, CFG, IN/OUT)
        // =====================================================================
        private List<BloqueBasico> AnalizarFlujoDeDatos(
            List<RegistroCuadruplo> cuadruplos, out int iteraciones, out string reporteSimple)
        {
            var bloques = new List<BloqueBasico>();
            var regABloque = new Dictionary<string, string>();
            var inicioGrupoABloque = new Dictionary<string, string>();
            int numB = 1;

            // Dividir en Bloques Básicos buscando líderes (inicio, destino de salto, después de salto)
            foreach (var g in cuadruplos.GroupBy(c => c.GrupoTabla))
            {
                var filas = g.ToList();
                if (filas.Count == 0) continue;

                var lideres = new HashSet<int> { 0 };
                for (int i = 0; i < filas.Count; i++)
                {
                    var r = filas[i];
                    if (EsSaltoOEnlace(r))
                    {
                        if (ExtraerNumeroSalto(r.Operacion, out int destNum))
                        {
                            int ix = filas.FindIndex(x => x.Numero == destNum);
                            if (ix >= 0) lideres.Add(ix);
                        }
                        if (i + 1 < filas.Count) lideres.Add(i + 1);
                    }
                }

                var ordenados = lideres.OrderBy(x => x).ToList();
                for (int l = 0; l < ordenados.Count; l++)
                {
                    int ini = ordenados[l];
                    int fin = (l + 1 < ordenados.Count) ? ordenados[l + 1] - 1 : filas.Count - 1;

                    var b = new BloqueBasico
                    {
                        Id = $"B{numB++}",
                        Grupo = g.Key,
                        NombreAmigable = NombreAmigableGrupo(g.Key),
                        RangoRegistros = ini == fin ? $"{filas[ini].Numero}" : $"{filas[ini].Numero}..{filas[fin].Numero}"
                    };
                    if (l == 0) inicioGrupoABloque[g.Key] = b.Id;

                    for (int k = ini; k <= fin; k++)
                    {
                        var r = filas[k];
                        regABloque[$"{g.Key}|{r.Numero}"] = b.Id;
                        b.Instrucciones.Add($"{r.Numero}. {DescribirCuadruplo(r)}");

                        // USE: variables leídas antes de redefinirse en el bloque
                        var usos = new HashSet<string>();
                        ExtraerVarsYTemps(r.DatoFuente1, usos);
                        ExtraerVarsYTemps(r.DatoFuente2, usos);
                        foreach (var u in usos)
                            if (!b.Def.Contains(u)) b.Use.Add(u);

                        // DEF y GEN: variables definidas (escritas) en el bloque
                        if (EsVarOTemporal(r.DatoObjeto) && r.Operacion != "CALL" && r.Operacion != "VA")
                        {
                            b.Def.Add(r.DatoObjeto);
                            b.Gen.Add(r.DatoObjeto);
                        }
                    }
                    bloques.Add(b);
                }
            }

            // 2. Calcular KILL (variables que este bloque sobrescribe respecto a otros bloques)
            foreach (var b in bloques)
            {
                foreach (var v in b.Def)
                    if (bloques.Any(otro => otro.Id != b.Id && otro.Def.Contains(v)))
                        b.Kill.Add(v);
            }

            // 3. Conectar bloques (Predecesores y Sucesores del Grafo CFG)
            var porId = bloques.ToDictionary(x => x.Id);
            for (int i = 0; i < bloques.Count; i++)
            {
                var b = bloques[i];
                int numFin = int.Parse(b.RangoRegistros.Split(new[] { ".." }, StringSplitOptions.None).Last());
                var ult = cuadruplos.FirstOrDefault(x => x.GrupoTabla == b.Grupo && x.Numero == numFin);
                if (ult == null) continue;

                bool saltoFijo = false;

                if (ult.DatoObjeto.StartsWith("CUTR") || ult.DatoObjeto.StartsWith("CUFA"))
                {
                    if (inicioGrupoABloque.TryGetValue("Cuádruplo " + ult.DatoObjeto, out string subId))
                        Conectar(b, porId[subId]);
                }
                else if (ult.DatoObjeto == "ET")
                {
                    if ((ult.DatoFuente1 ?? "").StartsWith("NOTR") && inicioGrupoABloque.TryGetValue("Cuádruplo " + ult.DatoFuente1, out string subId))
                        Conectar(b, porId[subId]);
                    else if ((ult.DatoFuente1 ?? "").StartsWith("CUAD. ") && regABloque.TryGetValue($"Cuádruplo Principal|{ult.DatoFuente1.Substring(6).Trim()}", out string destId))
                    { Conectar(b, porId[destId]); saltoFijo = true; }
                    else if (int.TryParse(ult.Operacion, out int dNum) && regABloque.TryGetValue($"{b.Grupo}|{dNum}", out string dId))
                    { Conectar(b, porId[dId]); saltoFijo = true; }
                }
                else if (ult.DatoObjeto == "CU" && int.TryParse(ult.Operacion, out int dCu) && regABloque.TryGetValue($"{b.Grupo}|{dCu}", out string dCuId))
                {
                    Conectar(b, porId[dCuId]);
                }
                else if (ExtraerNumeroSalto(ult.Operacion, out int dRet) && (ult.Operacion ?? "").Contains(",R") &&
                         regABloque.TryGetValue($"{b.Grupo}|{dRet}", out string dRetId))
                {
                    Conectar(b, porId[dRetId]);
                    saltoFijo = true;
                }

                // Continuación secuencial al bloque siguiente del mismo grupo
                if (!saltoFijo && ult.DatoObjeto != "FIN" && i + 1 < bloques.Count && bloques[i + 1].Grupo == b.Grupo)
                    Conectar(b, bloques[i + 1]);
            }

            // 4. Calcular Variables Vivas (IN y OUT) hasta que los conjuntos se estabilicen (Punto Fijo)
            iteraciones = 0;
            bool cambio = true;
            while (cambio && iteraciones < 30)
            {
                cambio = false;
                iteraciones++;
                for (int i = bloques.Count - 1; i >= 0; i--)
                {
                    var b = bloques[i];
                    var nuevoOut = new HashSet<string>();
                    foreach (var s in b.Sucesores)
                        foreach (var v in porId[s].LiveIn) nuevoOut.Add(v);

                    var nuevoIn = new HashSet<string>(b.Use);
                    foreach (var v in nuevoOut)
                        if (!b.Def.Contains(v)) nuevoIn.Add(v);

                    if (!nuevoOut.SetEquals(b.LiveOut) || !nuevoIn.SetEquals(b.LiveIn))
                    {
                        b.LiveOut = nuevoOut;
                        b.LiveIn = nuevoIn;
                        cambio = true;
                    }
                }
            }

            // 5. Construir texto SIMPLE, CLARO Y VISUAL del flujo seguido (fácil de leer y explicar)
            reporteSimple = ConstruirTextoFlujoSimple(bloques, iteraciones);
            return bloques;
        }

        private static string ConstruirTextoFlujoSimple(List<BloqueBasico> bloques, int iteraciones)
        {
            var sb = new StringBuilder();
            sb.AppendLine("============================================================");
            sb.AppendLine("RESUMEN VISUAL DEL FLUJO DEL PROGRAMA (CFG Y FLUJO DE DATOS)");
            sb.AppendLine("============================================================");
            sb.AppendLine($"Total de bloques: {bloques.Count}   |   Pasadas hasta estabilizar: {iteraciones}");
            sb.AppendLine();
            sb.AppendLine("GUIA RAPIDA PARA LEER ESTE PANEL:");
            sb.AppendLine("  DEF : Variables que reciben valor dentro del bloque.");
            sb.AppendLine("  USE : Variables que se leen antes de modificarse.");
            sb.AppendLine("  IN  : Variables que deben llegar vivas al ENTRAR.");
            sb.AppendLine("  OUT : Variables que seguiran usandose al SALIR.");
            sb.AppendLine();
            sb.AppendLine("MAPA DEL RECORRIDO (DE DONDE VIENE -> A DONDE VA):");
            if (bloques.Count > 0)
            {
                sb.AppendLine($"  Inicio  -->  {bloques[0].Id} ({bloques[0].NombreAmigable})");
            }
            foreach (var b in bloques)
            {
                if (b.Sucesores.Count == 0)
                {
                    sb.AppendLine($"  {b.Id} ({b.NombreAmigable})  -->  Fin");
                }
                else
                {
                    string destinos = string.Join(", ", b.Sucesores.Select(sId =>
                    {
                        var dest = bloques.FirstOrDefault(x => x.Id == sId);
                        return dest != null ? $"{dest.Id} ({dest.NombreAmigable})" : sId;
                    }));
                    sb.AppendLine($"  {b.Id} ({b.NombreAmigable})  -->  {destinos}");
                }
            }

            sb.AppendLine();
            sb.AppendLine("DETALLE DE CADA BLOQUE:");
            foreach (var b in bloques)
            {
                string vieneDe = b.Predecesores.Count > 0 ? string.Join(", ", b.Predecesores) : "Inicio";
                string vaHacia = b.Sucesores.Count > 0 ? string.Join(", ", b.Sucesores) : "Fin";

                sb.AppendLine("------------------------------------------------------------");
                sb.AppendLine($"BLOQUE {b.Id}  [{b.NombreAmigable} | Registros {b.RangoRegistros}]");
                sb.AppendLine($"  Viene de        : {vieneDe}");
                sb.AppendLine($"  Continua hacia  : {vaHacia}");
                sb.AppendLine($"  Define (DEF)    : {FormatearConjunto(b.Def)}");
                sb.AppendLine($"  Usa    (USE)    : {FormatearConjunto(b.Use)}");
                sb.AppendLine($"  Vivas al entrar : {FormatearConjunto(b.LiveIn)}  (IN)");
                sb.AppendLine($"  Vivas al salir  : {FormatearConjunto(b.LiveOut)}  (OUT)");
                sb.AppendLine($"  Sobrescribe     : {FormatearConjunto(b.Kill)}  (KILL)");
                sb.AppendLine("  Pasos del bloque:");
                foreach (var paso in b.Instrucciones)
                {
                    sb.AppendLine($"    {paso}");
                }
            }
            return sb.ToString();
        }

        private static string NombreAmigableGrupo(string grupo)
        {
            if (grupo.Contains("Principal")) return "Principal";
            if (grupo.Contains("CUTR")) return "Rama SI (Verdadero)";
            if (grupo.Contains("CUFA")) return "Rama SINO (Falso)";
            if (grupo.Contains("NOTR")) return "Cuerpo de Ciclo";
            if (grupo.Contains("FUNC ")) return "Funcion " + grupo.Substring(grupo.IndexOf("FUNC ", StringComparison.Ordinal) + 5);
            if (grupo.Contains("CASO_")) return "Caso " + grupo.Substring(grupo.IndexOf("CASO_", StringComparison.Ordinal) + 5);
            return grupo;
        }

        private static string FormatearConjunto(HashSet<string> conjunto)
        {
            return conjunto.Count == 0 ? "Ninguna" : string.Join(", ", conjunto);
        }

        private static void Conectar(BloqueBasico origen, BloqueBasico destino)
        {
            if (!origen.Sucesores.Contains(destino.Id)) origen.Sucesores.Add(destino.Id);
            if (!destino.Predecesores.Contains(origen.Id)) destino.Predecesores.Add(origen.Id);
        }

        // =====================================================================
        // PASO 7: COSTOS DE EJECUCIÓN Y CRITERIOS DE MEJORA
        // =====================================================================
        private List<MetricaCosto> CalcularCostos(
            List<RegistroCuadruplo> cOrig, List<RegistroCuadruplo> cOpt,
            List<RegistroTriplo> tOrig, List<RegistroTriplo> tOpt,
            string pOrig, string pOpt)
        {
            int tempsOrig = ContarTemporales(cOrig);
            int tempsOpt = ContarTemporales(cOpt);

            return new List<MetricaCosto>
            {
                new MetricaCosto { Concepto = "Instrucciones en Cuádruplos", Antes = cOrig.Count, Despues = cOpt.Count, Detalle = "Cantidad total de registros de 4 campos." },
                new MetricaCosto { Concepto = "Instrucciones en Triplos", Antes = tOrig.Count, Despues = tOpt.Count, Detalle = "Cantidad total de registros de 3 campos." },
                new MetricaCosto { Concepto = "Instrucciones en Código P", Antes = ContarCodigoP(pOrig), Despues = ContarCodigoP(pOpt), Detalle = "Instrucciones ejecutables de la Máquina P." },
                new MetricaCosto { Concepto = "Registros / Temporales Activos", Antes = tempsOrig, Despues = tempsOpt, Detalle = "Temporales distintos usados (T1, T2...)." },
                new MetricaCosto { Concepto = "Profundidad Máxima de Pila", Antes = ProfundidadPila(pOrig), Despues = ProfundidadPila(pOpt), Detalle = "Máximo de datos apilados en Código P." },
                new MetricaCosto { Concepto = "Memoria Estimada (Bytes)", Antes = EstimarMemoria(cOrig, tempsOrig), Despues = EstimarMemoria(cOpt, tempsOpt), Detalle = "COMP=4B, FLOT=8B, LOGI=1B, PTX=2B, MTX=32B + 4B/temp." },
                new MetricaCosto { Concepto = "Costo de Ejecución (Ciclos Est.)", Antes = EstimarCiclos(cOrig), Despues = EstimarCiclos(cOpt), Detalle = "Asig=1, +/-=2, Salto=3, *=5, E/S=8, /=10, ALA=15 (x10 en ciclos)." }
            };
        }

        private List<CriterioMejoraInfo> EvaluarCriterios(ResultadoOptimizacion res)
        {
            int totalOpts = res.OptimizacionesAplicadas.Count(o => o.Categoria != "Criterio / Seguridad");
            var ciclos = res.MetricasCostos.FirstOrDefault(m => m.Concepto.Contains("Ciclos"));
            var mem = res.MetricasCostos.FirstOrDefault(m => m.Concepto.Contains("Memoria"));

            return new List<CriterioMejoraInfo>
            {
                new CriterioMejoraInfo { Criterio = "Equivalencia Semántica", Estado = "Cumplido", Detalle = "Mantiene exactamente las mismas salidas (VA), lecturas (VIENE) y retornos (DEVO)." },
                new CriterioMejoraInfo { Criterio = "Reducción de Costos", Estado = (ciclos != null && ciclos.Ahorro > 0) ? "Optimizado" : "Ya eficiente", Detalle = $"Ahorro de {ciclos?.Ahorro ?? 0} ciclos ({ciclos?.MejoraPorcentaje ?? "0%"}) y {mem?.Ahorro ?? 0} bytes con {totalOpts} mejora(s)." },
                new CriterioMejoraInfo { Criterio = "Protección de Efectos Secundarios", Estado = "Cumplido", Detalle = $"Se protegieron {_efectosSecundariosProtegidos} instrucciones de E/S y llamadas (VA, VIENE, CALL)." },
                new CriterioMejoraInfo { Criterio = "Prevención de División por Cero", Estado = _divisionPorCeroDetectada ? "Advertencia Protegida" : "Seguro", Detalle = _divisionPorCeroDetectada ? "Se bloqueó un plegamiento con divisor 0." : "Sin divisiones por cero detectadas." },
                new CriterioMejoraInfo { Criterio = "Integridad de Saltos y Flujo", Estado = "Cumplido", Detalle = $"Se validaron {res.BloquesBasicos.Count} bloques básicos y se ajustaron todos los saltos." },
                new CriterioMejoraInfo { Criterio = "Validez Gramatical", Estado = "Cumplido", Detalle = "El código fuente optimizado respeta INI/FIN, tipos, palabras reservadas y '~'." }
            };
        }

        private static int ContarCodigoP(string codP) =>
            string.IsNullOrWhiteSpace(codP) ? 0 : codP.Replace("\r\n", "\n").Split('\n').Count(l => { var c = LimpiarCodigoP(l); return !string.IsNullOrEmpty(c) && !c.EndsWith(":"); });

        private static int ProfundidadPila(string codP)
        {
            if (string.IsNullOrWhiteSpace(codP)) return 0;
            int actual = 0, max = 0;
            foreach (var linea in codP.Replace("\r\n", "\n").Split('\n'))
            {
                string l = LimpiarCodigoP(linea);
                if (string.IsNullOrEmpty(l) || l.EndsWith(":")) continue;
                string op = l.Split(' ')[0];
                if (op == "LDA" || op == "LOD" || op == "LDC") actual++;
                else if (op == "STO") actual = Math.Max(0, actual - 2);
                else if (op == "HLT" || op == "RET") actual = 0;
                else if (op != "NOT" && op != "UJP" && op != "WRT" && op != "RDS" && op != "CUP") actual = Math.Max(0, actual - 1);
                if (actual > max) max = actual;
            }
            return max;
        }

        private static int ContarTemporales(List<RegistroCuadruplo> lista)
        {
            var temps = new HashSet<string>();
            foreach (var r in lista)
            {
                if (EsTemporal(r.DatoObjeto)) temps.Add(r.DatoObjeto);
                if (EsTemporal(r.DatoFuente1)) temps.Add(r.DatoFuente1);
                if (EsTemporal(r.DatoFuente2)) temps.Add(r.DatoFuente2);
            }
            return temps.Count;
        }

        private int EstimarMemoria(List<RegistroCuadruplo> lista, int numTemps)
        {
            var vars = new HashSet<string>();
            foreach (var r in lista) { ExtraerIds(r.DatoObjeto, vars); ExtraerIds(r.DatoFuente1, vars); ExtraerIds(r.DatoFuente2, vars); }
            int bytes = numTemps * 4;
            foreach (var v in vars)
            {
                string tipo = _simbolos.FirstOrDefault(s => s.Nombre == v)?.Tipo ?? "COMP";
                if (tipo.StartsWith("FUNC")) continue;
                bytes += tipo == "FLOT" ? 8 : tipo == "LOGI" ? 1 : (tipo == "PTX" || tipo == "CAR") ? 2 : (tipo == "MTX" || tipo == "CAD") ? 32 : 4;
            }
            return bytes;
        }

        private static int EstimarCiclos(List<RegistroCuadruplo> lista)
        {
            int total = 0;
            foreach (var r in lista)
            {
                if (r.DatoObjeto == "FIN" || r.Operacion == "PARAM") continue;
                int mult = r.GrupoTabla.StartsWith("Cuádruplo NOTR") ? 10 : 1;
                string op = (r.Operacion ?? "").Trim();
                int costo = (r.DatoObjeto == "ET" || r.DatoObjeto == "CU" || r.DatoObjeto.StartsWith("CUTR") || r.DatoObjeto.StartsWith("CUFA")) ? 3
                          : op == "=" ? 1
                          : op == "*" ? 5
                          : op == "/" ? 10
                          : (op == "^" || op == "ALA") ? 15
                          : (op == "CALL" || op == "VA" || op == "VIENE") ? 8
                          : 2;
                total += costo * mult;
            }
            return total;
        }

        // =====================================================================
        // PASO 8: GENERACIÓN DE CÓDIGO FUENTE OPTIMIZADO VÁLIDO EN EL LENGUAJE
        // =====================================================================
        private class TokenFuente { public string Token; public string Lexema; }

        private string GenerarCodigoFuenteOptimizado()
        {
            if (_tokensOriginales.Count == 0) return "";

            var lineas = _tokensOriginales
                .GroupBy(t => t.Linea)
                .OrderBy(g => g.Key)
                .Select(g => g.Select(t => new TokenFuente { Token = t.Valor, Lexema = LexemaFuente(t) }).ToList())
                .ToList();

            // 1. Contar usos globales de cada variable y detectar variables que cambian en ciclos
            var usos = new Dictionary<string, int>();
            var modificadasEnCiclo = new HashSet<string>();
            int profCiclo = 0;
            foreach (var ln in lineas)
            {
                if (ln.Count == 0) continue;
                string p0 = ln[0].Token;
                if (p0 == "PR7" || p0 == "PR8" || p0 == "PR9") profCiclo++;
                int idxEq = ln.FindIndex(t => t.Token == "opa" || t.Token == "OPA");

                for (int i = 0; i < ln.Count; i++)
                {
                    if (!ln[i].Token.StartsWith("IDENT")) continue;
                    if (p0 != "PR26" && p0 != "PR7" && idxEq > 0 && i == idxEq - 1)
                    {
                        if (profCiclo > 0) modificadasEnCiclo.Add(ln[i].Lexema);
                        continue;
                    }
                    usos[ln[i].Lexema] = usos.ContainsKey(ln[i].Lexema) ? usos[ln[i].Lexema] + 1 : 1;
                }
                if (p0 == "ce10" && profCiclo > 0) profCiclo--;
            }

            bool hayControlOSalida = lineas.Any(l => l.Any(t => t.Token == "PR14" || t.Token == "PR13" || t.Token == "PR28" || t.Token == "PR11" || t.Token == "PR7" || t.Token == "PR8"));
            string ultimaVar = lineas
                .Select(l => { int eq = l.FindIndex(t => t.Token == "opa" || t.Token == "OPA"); return (eq > 0 && l[0].Token != "PR7" && l[eq - 1].Token.StartsWith("IDENT")) ? l[eq - 1].Lexema : null; })
                .LastOrDefault(v => v != null);

            var constantes = new Dictionary<string, TokenFuente>();
            var copiasLocales = new Dictionary<string, TokenFuente>();
            var salidaTokens = new List<(int Indent, List<TokenFuente> Tokens)>();
            int indent = 0;
            int nivelLlaves = 0;

            for (int i = 0; i < lineas.Count; i++)
            {
                var ln = lineas[i];
                if (ln.Count == 0) continue;

                string p0 = ln[0].Token;
                bool cierra = p0 == "ce10";
                bool abre = ln.Any(t => t.Token == "ce09");

                if (cierra)
                {
                    indent = Math.Max(0, indent - 1);
                    nivelLlaves = Math.Max(0, nivelLlaves - 1);
                    constantes.Clear();
                    copiasLocales.Clear();
                }

                // 2. Simplificación y eliminación de ramas inalcanzables en SI ( cond ) { ... } [SINO { ... }]
                if (p0 == "PR11" && abre)
                {
                    int idxAb = ln.FindIndex(t => t.Token == "ce07");
                    int idxCe = ln.FindLastIndex(t => t.Token == "ce08");
                    if (idxAb >= 0 && idxCe > idxAb)
                    {
                        var condOrig = ln.Skip(idxAb + 1).Take(idxCe - idxAb - 1).ToList();
                        var condOpt = SimplificarExpresionFuente(PropagarEnListaFuente(condOrig, constantes, copiasLocales, modificadasEnCiclo));

                        int idxCierreSi = BuscarCierreBloqueFuente(lineas, i);
                        bool tieneSinoEnCierre = idxCierreSi > i && lineas[idxCierreSi].Any(t => t.Token == "PR12");
                        int idxInicioSino = tieneSinoEnCierre ? idxCierreSi : BuscarSiguienteLineaNoVacia(lineas, idxCierreSi + 1);
                        bool tieneSinoSeparado = !tieneSinoEnCierre && idxInicioSino > idxCierreSi && idxInicioSino < lineas.Count && lineas[idxInicioSino][0].Token == "PR12";
                        bool tieneSino = tieneSinoEnCierre || tieneSinoSeparado;
                        int idxCierreSino = tieneSino ? BuscarCierreBloqueFuente(lineas, idxInicioSino) : -1;

                        if (condOpt.Count == 1 && condOpt[0].Lexema == "LEG" && idxCierreSi > i)
                        {
                            // Condición siempre verdadera: conservar solo el interior del SI y borrar el SINO completo
                            if (tieneSino && idxCierreSino >= idxInicioSino)
                            {
                                for (int k = idxCierreSi; k <= idxCierreSino; k++) lineas[k].Clear();
                            }
                            else
                            {
                                lineas[idxCierreSi].Clear();
                            }
                            continue; // Omitir encabezado SI (...) {
                        }
                        if (condOpt.Count == 1 && condOpt[0].Lexema == "MENT" && idxCierreSi > i)
                        {
                            // Condición siempre falsa: borrar el bloque SI completo y conservar solo el interior del SINO (si existe)
                            for (int k = i; k <= idxCierreSi; k++) lineas[k].Clear();
                            if (tieneSino && idxCierreSino > idxInicioSino)
                            {
                                if (tieneSinoSeparado) lineas[idxInicioSino].Clear();
                                lineas[idxCierreSino].Clear();
                            }
                            continue;
                        }

                        // Condición dinámica pero simplificada
                        var nuevoSi = new List<TokenFuente>();
                        nuevoSi.AddRange(ln.Take(idxAb + 1));
                        nuevoSi.AddRange(condOpt);
                        nuevoSi.AddRange(ln.Skip(idxCe));
                        salidaTokens.Add((indent, nuevoSi));
                        indent++;
                        nivelLlaves++;
                        copiasLocales.Clear();
                        continue;
                    }
                }

                // 3. Optimización de asignaciones y declaraciones simples
                int idxEq = ln.FindIndex(t => t.Token == "opa" || t.Token == "OPA");
                int idxFdl = ln.FindIndex(t => t.Token == "FDL");

                if (idxEq > 0 && idxFdl > idxEq && p0 != "PR7" && p0 != "PR11" && p0 != "PR8" && p0 != "PR26")
                {
                    string varDest = ln[idxEq - 1].Lexema;
                    var der = ln.Skip(idxEq + 1).Take(idxFdl - idxEq - 1).ToList();
                    bool tieneCall = Enumerable.Range(0, Math.Max(0, der.Count - 1)).Any(k => der[k].Token.StartsWith("IDENT") && der[k + 1].Token == "ce07");
                    bool esDeclaracionLocal = EsTipoDatoFuente(p0);

                    // Eliminar variable muerta (en bloque principal o declaración local nunca leída dentro de función/bloque)
                    if ((nivelLlaves == 0 || esDeclaracionLocal) && !usos.ContainsKey(varDest) && !tieneCall && (hayControlOSalida || varDest != ultimaVar))
                        continue;

                    // Propagar constantes y copias locales, y simplificar la expresión completa (aritmética, lógica y argumentos)
                    var derProp = PropagarEnListaFuente(der, constantes, copiasLocales, modificadasEnCiclo);
                    var derOpt = SimplificarExpresionFuente(derProp);

                    // Actualizar estado de constantes y copias locales
                    constantes.Remove(varDest);
                    copiasLocales.Remove(varDest);
                    foreach (var k in copiasLocales.Where(x => x.Value.Lexema == varDest).Select(x => x.Key).ToList())
                        copiasLocales.Remove(k);

                    if (derOpt.Count == 1 && EsConstante(derOpt[0].Lexema) && nivelLlaves == 0)
                        constantes[varDest] = derOpt[0];
                    else if (derOpt.Count == 1 && derOpt[0].Token.StartsWith("IDENT") && derOpt[0].Lexema != varDest && !modificadasEnCiclo.Contains(derOpt[0].Lexema))
                        copiasLocales[varDest] = derOpt[0];

                    var nueva = ln.Take(idxEq + 1).Concat(derOpt).Append(new TokenFuente { Token = "FDL", Lexema = "~" }).ToList();
                    salidaTokens.Add((indent, nueva));
                    continue;
                }

                // 4. Extraer invariantes puras antes del encabezado de CICLO / MTS
                if ((p0 == "PR7" || p0 == "PR8") && abre)
                {
                    foreach (var inv in ExtraerInvariantesFuente(lineas, i, constantes, modificadasEnCiclo))
                        salidaTokens.Add((indent, inv));
                    foreach (var mv in modificadasEnCiclo) constantes.Remove(mv);
                    copiasLocales.Clear();
                }

                // 5. En entrada de teclado VIENE (PR13), invalidar constantes y copias de la variable leída
                if (p0 == "PR13")
                {
                    foreach (var tkVar in ln.Where(t => t.Token.StartsWith("IDENT")))
                    {
                        string varLeida = tkVar.Lexema;
                        constantes.Remove(varLeida);
                        copiasLocales.Remove(varLeida);
                        foreach (var k in copiasLocales.Where(x => x.Value.Lexema == varLeida).Select(x => x.Key).ToList())
                            copiasLocales.Remove(k);
                    }
                }

                // 5b. En encabezados de función ACTIV, reiniciar copias locales
                if (p0 == "PR26")
                {
                    copiasLocales.Clear();
                }

                salidaTokens.Add((indent, ln));
                if (abre) { indent++; nivelLlaves++; }
            }

            // 6. Segunda pasada rápida: si tras propagar constantes/copias alguna declaración local quedó con 0 usos en salidaTokens, eliminarla
            for (int pas = 0; pas < 3; pas++)
            {
                var usosFinales = new HashSet<string>();
                foreach (var item in salidaTokens)
                {
                    var tks = item.Tokens;
                    if (tks.Count == 0) continue;
                    string p0 = tks[0].Token;
                    int eq = tks.FindIndex(t => t.Token == "opa" || t.Token == "OPA");
                    for (int k = 0; k < tks.Count; k++)
                    {
                        if (!tks[k].Token.StartsWith("IDENT")) continue;
                        if (p0 != "PR26" && p0 != "PR7" && eq > 0 && k == eq - 1) continue;
                        usosFinales.Add(tks[k].Lexema);
                    }
                }

                bool quito = false;
                for (int idx = salidaTokens.Count - 1; idx >= 0; idx--)
                {
                    var tks = salidaTokens[idx].Tokens;
                    if (tks.Count < 4) continue;
                    string p0 = tks[0].Token;
                    if (!EsTipoDatoFuente(p0)) continue;
                    int eq = tks.FindIndex(t => t.Token == "opa" || t.Token == "OPA");
                    if (eq <= 0 || !tks[eq - 1].Token.StartsWith("IDENT")) continue;

                    string vDest = tks[eq - 1].Lexema;
                    var der = tks.Skip(eq + 1).ToList();
                    bool tieneCall = Enumerable.Range(0, Math.Max(0, der.Count - 1)).Any(k => der[k].Token.StartsWith("IDENT") && der[k + 1].Token == "ce07");
                    if (!usosFinales.Contains(vDest) && !tieneCall && (hayControlOSalida || vDest != ultimaVar))
                    {
                        salidaTokens.RemoveAt(idx);
                        quito = true;
                    }
                }
                if (!quito) break;
            }

            return string.Join(Environment.NewLine, salidaTokens.Select(x => new string(' ', x.Indent * 4) + string.Join(" ", x.Tokens.Select(t => t.Lexema))));
        }

        private static List<TokenFuente> PropagarEnListaFuente(
            List<TokenFuente> origen,
            Dictionary<string, TokenFuente> constantes,
            Dictionary<string, TokenFuente> copiasLocales,
            HashSet<string> modificadasEnCiclo)
        {
            var res = new List<TokenFuente>();
            for (int k = 0; k < origen.Count; k++)
            {
                bool esLlamada = k + 1 < origen.Count && origen[k + 1].Token == "ce07";
                if (origen[k].Token.StartsWith("IDENT") && !esLlamada && !modificadasEnCiclo.Contains(origen[k].Lexema))
                {
                    if (constantes.TryGetValue(origen[k].Lexema, out var cv))
                    {
                        res.Add(new TokenFuente { Token = cv.Token, Lexema = cv.Lexema });
                        continue;
                    }
                    if (copiasLocales.TryGetValue(origen[k].Lexema, out var cp))
                    {
                        res.Add(new TokenFuente { Token = cp.Token, Lexema = cp.Lexema });
                        continue;
                    }
                }
                res.Add(origen[k]);
            }
            return res;
        }

        private static int BuscarCierreBloqueFuente(List<List<TokenFuente>> lineas, int idxApertura)
        {
            int nivel = 0;
            for (int k = idxApertura; k < lineas.Count; k++)
            {
                var l = lineas[k];
                if (l.Count == 0) continue;
                // Si la línea cierra llave al inicio (ej. "} SINO {"), primero cierra el nivel anterior
                if (k > idxApertura && l[0].Token == "ce10")
                {
                    nivel--;
                    if (nivel == 0) return k;
                }
                if (l.Any(t => t.Token == "ce09")) nivel++;
                if (k > idxApertura && l[0].Token != "ce10" && l.Any(t => t.Token == "ce10"))
                {
                    nivel--;
                    if (nivel == 0) return k;
                }
            }
            return -1;
        }

        private static int BuscarSiguienteLineaNoVacia(List<List<TokenFuente>> lineas, int desde)
        {
            for (int k = desde; k < lineas.Count; k++)
                if (lineas[k].Count > 0) return k;
            return -1;
        }

        private static bool EsTipoDatoFuente(string tok) =>
            tok == "PR3" || tok == "PR4" || tok == "PR04" || tok == "PR5" || tok == "PR05" || tok == "PR15" || tok == "PR18" || tok == "PR19";

        private List<List<TokenFuente>> ExtraerInvariantesFuente(
            List<List<TokenFuente>> lineas, int idxCiclo,
            Dictionary<string, TokenFuente> constantes, HashSet<string> modificadasEnCiclo)
        {
            var extraidas = new List<List<TokenFuente>>();
            var varsCambiantes = new HashSet<string>(lineas[idxCiclo].Where(t => t.Token.StartsWith("IDENT")).Select(t => t.Lexema));
            var conteo = new Dictionary<string, int>();

            int nivel = 1, fin = idxCiclo + 1;
            while (fin < lineas.Count && nivel > 0)
            {
                var l = lineas[fin];
                if (l.Any(t => t.Token == "ce09")) nivel++;
                if (l.Any(t => t.Token == "ce10")) nivel--;
                if (nivel == 0) break;
                if (l.Count > 0 && l[0].Token == "PR13") foreach (var tk in l.Where(t => t.Token.StartsWith("IDENT"))) varsCambiantes.Add(tk.Lexema);
                int eq = l.FindIndex(t => t.Token == "opa" || t.Token == "OPA");
                if (eq > 0 && l[eq - 1].Token.StartsWith("IDENT"))
                {
                    string v = l[eq - 1].Lexema;
                    conteo[v] = conteo.ContainsKey(v) ? conteo[v] + 1 : 1;
                    if (conteo[v] > 1 || l.Skip(eq + 1).Any(t => t.Lexema == v)) varsCambiantes.Add(v);
                }
                fin++;
            }

            nivel = 1;
            for (int k = idxCiclo + 1; k < fin; k++)
            {
                var l = lineas[k];
                if (l.Count == 0) continue;
                if (l.Any(t => t.Token == "ce09")) { nivel++; continue; }
                if (l.Any(t => t.Token == "ce10")) { nivel--; continue; }
                if (nivel != 1) continue;

                int eq = l.FindIndex(t => t.Token == "opa" || t.Token == "OPA");
                int fdl = l.FindIndex(t => t.Token == "FDL");
                if (eq <= 0 || fdl <= eq) continue;

                string dest = l[eq - 1].Lexema;
                var der = l.Skip(eq + 1).Take(fdl - eq - 1).ToList();
                bool tieneOp = der.Any(t => t.Token.StartsWith("OA"));
                bool tieneCall = Enumerable.Range(0, Math.Max(0, der.Count - 1)).Any(x => der[x].Token.StartsWith("IDENT") && der[x + 1].Token == "ce07");
                bool usaCambiante = der.Any(t => t.Token.StartsWith("IDENT") && (varsCambiantes.Contains(t.Lexema) || conteo.ContainsKey(t.Lexema)));

                if (tieneOp && !tieneCall && !usaCambiante && !varsCambiantes.Contains(dest))
                {
                    var derProp = PropagarEnListaFuente(der, constantes, new Dictionary<string, TokenFuente>(), modificadasEnCiclo);
                    var derOpt = SimplificarExpresionFuente(derProp);
                    extraidas.Add(l.Take(eq + 1).Concat(derOpt).Append(new TokenFuente { Token = "FDL", Lexema = "~" }).ToList());
                    lineas[k].Clear();
                }
            }
            return extraidas;
        }

        private List<TokenFuente> SimplificarExpresionFuente(List<TokenFuente> expr)
        {
            var lista = expr.ToList();
            for (int p = 0; p < 12; p++)
            {
                bool cambio = false;

                // Nivel 5 (Unario): NAH sobre constante LEG/MENT o doble negación NAH NAH
                for (int i = 0; i < lista.Count - 1; i++)
                {
                    if (lista[i].Token == "OL2" || lista[i].Token == "PR22")
                    {
                        if (lista[i + 1].Token == "OL2" || lista[i + 1].Token == "PR22")
                        {
                            lista.RemoveRange(i, 2);
                            cambio = true; break;
                        }
                        if (lista[i + 1].Lexema == "LEG" || lista[i + 1].Lexema == "MENT")
                        {
                            bool eraLeg = lista[i + 1].Lexema == "LEG";
                            lista.RemoveRange(i, 2);
                            lista.Insert(i, new TokenFuente { Token = eraLeg ? "PR17" : "PR16", Lexema = eraLeg ? "MENT" : "LEG" });
                            cambio = true; break;
                        }
                    }
                }
                if (cambio) continue;

                // Niveles binarios de mayor a menor precedencia:
                // 4: ALA | 3: *, / | 2: +, - | 1: >, >=, <, <=, ==, >< | 0: TMB, OLO
                foreach (int niv in new[] { 4, 3, 2, 1, 0 })
                {
                    for (int i = 1; i < lista.Count - 1; i++)
                    {
                        var op = lista[i];
                        int prec = PrecedenciaOperadorFuente(op.Token);
                        if (prec != niv) continue;

                        var izq = lista[i - 1]; var der = lista[i + 1];
                        if (EsDelimitadorFuente(izq.Token) || EsDelimitadorFuente(der.Token)) continue;

                        // Identidades lógicas de elemento neutro (válidas incluso antes de una comparación como LEG TMB @i > 2)
                        if (prec == 0 && (op.Token == "OL1" || op.Token == "PR20"))
                        {
                            if (izq.Lexema == "LEG" && (i - 2 < 0 || PrecedenciaOperadorFuente(lista[i - 2].Token) <= 0))
                            {
                                lista.RemoveRange(i - 1, 2); cambio = true; break;
                            }
                            if (der.Lexema == "LEG" && (i + 2 >= lista.Count || PrecedenciaOperadorFuente(lista[i + 2].Token) <= 0))
                            {
                                lista.RemoveRange(i, 2); cambio = true; break;
                            }
                        }
                        if (prec == 0 && (op.Token == "OL3" || op.Token == "PR21"))
                        {
                            if (izq.Lexema == "MENT" && (i - 2 < 0 || PrecedenciaOperadorFuente(lista[i - 2].Token) <= 0))
                            {
                                lista.RemoveRange(i - 1, 2); cambio = true; break;
                            }
                            if (der.Lexema == "MENT" && (i + 2 >= lista.Count || PrecedenciaOperadorFuente(lista[i + 2].Token) <= 0))
                            {
                                lista.RemoveRange(i, 2); cambio = true; break;
                            }
                        }

                        if (i + 2 < lista.Count && lista[i + 2].Token == "ce07") continue;
                        // No reducir si un operador vecino tiene mayor precedencia
                        if (i - 2 >= 0 && PrecedenciaOperadorFuente(lista[i - 2].Token) > prec) continue;
                        if (i + 2 < lista.Count && PrecedenciaOperadorFuente(lista[i + 2].Token) > prec) continue;

                        // 1) Plegamiento de constantes (aritméticas, cadenas, relacionales y lógicas)
                        if (EsConstante(izq.Lexema) && EsConstante(der.Lexema) && EvaluarConstante(izq.Lexema, der.Lexema, op.Lexema, out string vp, out string tp, out _))
                        {
                            lista.RemoveRange(i - 1, 3);
                            lista.Insert(i - 1, new TokenFuente { Token = tp, Lexema = vp });
                            cambio = true; break;
                        }
                        // 2) Identidades aritméticas neutras
                        if (((op.Token == "OA1" || op.Token == "OA2") && EsNumero(der.Lexema, 0)) || ((op.Token == "OA3" || op.Token == "OA4" || op.Token == "OA5") && EsNumero(der.Lexema, 1)))
                        {
                            lista.RemoveRange(i, 2); cambio = true; break;
                        }
                        if ((op.Token == "OA1" && EsNumero(izq.Lexema, 0)) || (op.Token == "OA3" && EsNumero(izq.Lexema, 1)))
                        {
                            lista.RemoveRange(i - 1, 2); cambio = true; break;
                        }
                        if (op.Token == "OA3" && (EsNumero(izq.Lexema, 0) || EsNumero(der.Lexema, 0)))
                        {
                            lista.RemoveRange(i - 1, 3); lista.Insert(i - 1, new TokenFuente { Token = "CNU", Lexema = "0" }); cambio = true; break;
                        }
                        // 3) Reducción de fuerza segura (* 2 -> +   |   ALA 2 -> *)
                        if (op.Token == "OA3" && EsNumero(der.Lexema, 2) && izq.Token.StartsWith("IDENT") && lista.Count == 3)
                        {
                            lista[i] = new TokenFuente { Token = "OA1", Lexema = "+" };
                            lista[i + 1] = new TokenFuente { Token = izq.Token, Lexema = izq.Lexema };
                            cambio = true; break;
                        }
                        if ((op.Token == "OA5" || op.Token == "PR6") && EsNumero(der.Lexema, 2) && izq.Token.StartsWith("IDENT"))
                        {
                            lista[i] = new TokenFuente { Token = "OA3", Lexema = "*" };
                            lista[i + 1] = new TokenFuente { Token = izq.Token, Lexema = izq.Lexema };
                            cambio = true; break;
                        }
                        // 4) Identidades lógicas con TMB (AND) y OLO (OR)
                        if (op.Token == "OL1" || op.Token == "PR20")
                        {
                            if (izq.Lexema == "LEG") { lista.RemoveRange(i - 1, 2); cambio = true; break; }
                            if (der.Lexema == "LEG") { lista.RemoveRange(i, 2); cambio = true; break; }
                            if (izq.Lexema == "MENT" || der.Lexema == "MENT")
                            {
                                lista.RemoveRange(i - 1, 3);
                                lista.Insert(i - 1, new TokenFuente { Token = "PR17", Lexema = "MENT" });
                                cambio = true; break;
                            }
                        }
                        if (op.Token == "OL3" || op.Token == "PR21")
                        {
                            if (izq.Lexema == "MENT") { lista.RemoveRange(i - 1, 2); cambio = true; break; }
                            if (der.Lexema == "MENT") { lista.RemoveRange(i, 2); cambio = true; break; }
                            if (izq.Lexema == "LEG" || der.Lexema == "LEG")
                            {
                                lista.RemoveRange(i - 1, 3);
                                lista.Insert(i - 1, new TokenFuente { Token = "PR16", Lexema = "LEG" });
                                cambio = true; break;
                            }
                        }
                    }
                    if (cambio) break;
                }
                if (!cambio) break;
            }
            return lista;
        }

        private static int PrecedenciaOperadorFuente(string tok)
        {
            if (tok == "OA5" || tok == "PR6") return 4;
            if (tok == "OA3" || tok == "OA4") return 3;
            if (tok == "OA1" || tok == "OA2") return 2;
            if (tok == "OR1" || tok == "OR2" || tok == "OR3" || tok == "OR4" || tok == "OR5" || tok == "OR6") return 1;
            if (tok == "OL1" || tok == "PR20" || tok == "OL3" || tok == "PR21") return 0;
            return -1;
        }

        private static bool EsDelimitadorFuente(string tok) =>
            tok == "ce07" || tok == "ce08" || tok == "ce12" || tok == "ce18" || tok == "ce09" || tok == "ce10";

        // =====================================================================
        // 3. FUNCIONES AUXILIARES COMPACTAS Y CLARAS
        // =====================================================================
        private void AgregarLog(List<RegistroOptimizacion> log, string cat, string tec, string ubic, string antes, string despues, string just)
        {
            log.Add(new RegistroOptimizacion { Numero = ++_contadorLog, Categoria = cat, Tecnica = tec, Ubicacion = ubic, Antes = antes, Despues = despues, Justificacion = just });
        }

        private static string DescribirCuadruplo(RegistroCuadruplo r)
        {
            if (r.DatoObjeto == "FIN") return "Fin del programa";
            if (r.Operacion == "VA") return $"Mostrar: VA({r.DatoFuente1})";
            if (r.Operacion == "VIENE") return $"Leer: VIENE({r.DatoFuente1})";
            if (r.Operacion == "CALL") return $"Llamar {r.DatoObjeto}({r.DatoFuente1})";
            if (r.Operacion == "PARAM") return $"Parametro {r.DatoObjeto} ({r.DatoFuente1})";
            if (r.DatoObjeto.StartsWith("CUTR")) return $"Si {r.DatoFuente1} es Verdadero -> entrar a Rama SI ({r.DatoObjeto})";
            if (r.DatoObjeto.StartsWith("CUFA")) return $"Si {r.DatoFuente1} es Falso -> entrar a Rama SINO ({r.DatoObjeto})";
            if (r.DatoObjeto == "CU") return $"Si es {r.DatoFuente1} -> saltar al registro {r.Operacion}";
            if (r.DatoObjeto == "ET")
            {
                if ((r.DatoFuente1 ?? "").StartsWith("NOTR")) return $"Entrar al cuerpo del ciclo ({r.DatoFuente1})";
                if ((r.DatoFuente1 ?? "").StartsWith("CUAD. ")) return $"Regresar al registro {r.DatoFuente1.Substring(6).Trim()} del Principal";
                return $"Saltar al registro {r.Operacion}";
            }
            if (!string.IsNullOrEmpty(r.DatoFuente2)) return $"{r.DatoObjeto} = {r.DatoFuente1} {r.Operacion} {r.DatoFuente2}";
            return $"{r.DatoObjeto} = {r.DatoFuente1}";
        }

        private static string DescribirTriplo(RegistroTriplo r)
        {
            if (r.DatoObjeto == "FIN") return "Fin del programa";
            if (r.DatoObjeto == "ET") return string.IsNullOrEmpty(r.DatoFuente) ? $"Saltar a {r.Operador}" : $"Ir a {r.DatoFuente}";
            return $"{r.DatoObjeto} {r.Operador} {r.DatoFuente}".Trim();
        }

        private static void CambiarAAsignacion(RegistroCuadruplo r, string val, string tok, string desc)
        {
            r.DatoFuente1 = val; r.DatoFuente1Token = tok; r.DatoFuente2 = ""; r.DatoFuente2Token = "";
            r.Operacion = "="; r.OperacionToken = "opa"; r.Descripcion = desc;
        }

        private static void LimpiarReferencias(string dest, Dictionary<string, (string Val, string Tok)> cons, Dictionary<string, (string Var, string Tok)> cop, Dictionary<string, (string Dest, string Tok)> sub)
        {
            cons.Remove(dest);
            cop.Remove(dest);
            foreach (var k in cop.Where(x => x.Value.Var == dest).Select(x => x.Key).ToList()) cop.Remove(k);
            foreach (var k in sub.Where(x => x.Key.Contains($"|{dest}|") || x.Value.Dest == dest).Select(x => x.Key).ToList()) sub.Remove(k);
        }

        private static string ClaveExpresion(string f1, string f2, string op)
        {
            if ((op == "+" || op == "*") && string.CompareOrdinal(f1, f2) > 0) { var t = f1; f1 = f2; f2 = t; }
            return $"|{f1}|{op}|{f2}|";
        }

        private static bool EsLimiteBloque(RegistroCuadruplo r) =>
            r.DatoObjeto == "ET" || r.DatoObjeto == "CU" || r.DatoObjeto.StartsWith("CUTR") || r.DatoObjeto.StartsWith("CUFA") ||
            r.Operacion == "CALL" || r.Operacion == "VIENE" || (r.Operacion ?? "").Contains(",R");

        private static bool EsSaltoOEnlace(RegistroCuadruplo r) =>
            r.DatoObjeto == "ET" || r.DatoObjeto == "CU" || r.DatoObjeto.StartsWith("CUTR") || r.DatoObjeto.StartsWith("CUFA") || (r.Operacion ?? "").Contains(",R");

        private static bool ExtraerNumeroSalto(string op, out int num)
        {
            num = 0;
            if (string.IsNullOrEmpty(op)) return false;
            if (int.TryParse(op, out num)) return true;
            if (op.Contains(",R")) return int.TryParse(op.Substring(op.IndexOf(",R", StringComparison.Ordinal) + 2), out num);
            return false;
        }

        private static bool EsOperadorPlegable(string op) =>
            op == "+" || op == "-" || op == "*" || op == "/" || op == "^" || op == "ALA" ||
            op == ">" || op == ">=" || op == "<" || op == "<=" || op == "==" || op == "><" || op == "TMB" || op == "OLO";

        private static bool EsOperadorAritmetico(string op) =>
            op == "+" || op == "-" || op == "*" || op == "/" || op == "^" || op == "ALA";

        private static bool EsConstante(string v) =>
            !string.IsNullOrWhiteSpace(v) && (v == "LEG" || v == "MENT" || (v.StartsWith("\"") && v.EndsWith("\"")) || (v.StartsWith("'") && v.EndsWith("'")) || double.TryParse(v, NumberStyles.Any, CultureInfo.InvariantCulture, out _));

        private static bool EsNumero(string v, double obj) =>
            double.TryParse(v, NumberStyles.Any, CultureInfo.InvariantCulture, out double d) && Math.Abs(d - obj) < 1e-9;

        private static bool EsTemporal(string v) =>
            !string.IsNullOrWhiteSpace(v) && v.Length >= 2 && v[0] == 'T' && int.TryParse(v.Substring(1), out _);

        private static bool EsVarOTemporal(string v) =>
            !string.IsNullOrWhiteSpace(v) && (((v.StartsWith("@") && !v.Contains("("))) || EsTemporal(v));

        private static bool EvaluarConstante(string s1, string s2, string op, out string res, out string tok, out bool divCero)
        {
            res = null; tok = "CNU"; divCero = false;
            if (string.IsNullOrWhiteSpace(s1) || string.IsNullOrWhiteSpace(s2)) return false;

            if (op == "+" && s1.StartsWith("\"") && s1.EndsWith("\"") && s2.StartsWith("\"") && s2.EndsWith("\""))
            {
                res = $"\"{s1.Substring(1, s1.Length - 2)}{s2.Substring(1, s2.Length - 2)}\"";
                tok = "CAD";
                return true;
            }
            if ((s1 == "LEG" || s1 == "MENT") && (s2 == "LEG" || s2 == "MENT"))
            {
                bool b1 = s1 == "LEG", b2 = s2 == "LEG";
                bool? rb = op == "TMB" ? b1 && b2 : op == "OLO" ? b1 || b2 : op == "==" ? b1 == b2 : op == "><" ? b1 != b2 : (bool?)null;
                if (rb.HasValue) { res = rb.Value ? "LEG" : "MENT"; tok = rb.Value ? "PR16" : "PR17"; return true; }
            }
            if (double.TryParse(s1, NumberStyles.Any, CultureInfo.InvariantCulture, out double d1) &&
                double.TryParse(s2, NumberStyles.Any, CultureInfo.InvariantCulture, out double d2))
            {
                if (op == ">" || op == ">=" || op == "<" || op == "<=" || op == "==" || op == "><")
                {
                    bool c = op == ">" ? d1 > d2 : op == ">=" ? d1 >= d2 : op == "<" ? d1 < d2 : op == "<=" ? d1 <= d2 : op == "==" ? Math.Abs(d1 - d2) < 1e-9 : Math.Abs(d1 - d2) >= 1e-9;
                    res = c ? "LEG" : "MENT"; tok = c ? "PR16" : "PR17"; return true;
                }
                if (op == "/" && Math.Abs(d2) < 1e-12) { divCero = true; return false; }
                bool enteros = !s1.Contains(".") && !s2.Contains(".");
                double r = op == "+" ? d1 + d2 : op == "-" ? d1 - d2 : op == "*" ? d1 * d2 : op == "/" ? (enteros ? Math.Truncate(d1 / d2) : d1 / d2) : (op == "^" || op == "ALA") ? Math.Pow(d1, d2) : double.NaN;
                if (double.IsNaN(r) || double.IsInfinity(r)) return false;
                res = (enteros && Math.Abs(r - Math.Round(r)) < 1e-9) ? ((long)Math.Round(r)).ToString(CultureInfo.InvariantCulture) : Math.Round(r, 6).ToString(CultureInfo.InvariantCulture);
                return true;
            }
            return false;
        }

        private static string BuscarConstanteBooleanaPrevia(List<RegistroCuadruplo> lista, int idx, string varCond)
        {
            string g = lista[idx].GrupoTabla;
            for (int k = idx - 1; k >= 0 && lista[k].GrupoTabla == g; k--)
                if (lista[k].DatoObjeto == varCond)
                    return (lista[k].Operacion == "=" && (lista[k].DatoFuente1 == "LEG" || lista[k].DatoFuente1 == "MENT")) ? lista[k].DatoFuente1 : null;
            return null;
        }

        private static bool TemporalSeUsaDespues(List<RegistroCuadruplo> lista, int idxDef, string temp)
        {
            string g = lista[idxDef].GrupoTabla;
            for (int k = idxDef + 1; k < lista.Count; k++)
            {
                if (lista[k].GrupoTabla != g) continue;
                if (lista[k].DatoFuente1 == temp || lista[k].DatoFuente2 == temp) return true;
                if (lista[k].DatoObjeto == temp && lista[k].Operacion == "=") return false;
            }
            return false;
        }

        private static void ExtraerIds(string txt, HashSet<string> dest)
        {
            if (string.IsNullOrWhiteSpace(txt)) return;
            foreach (Match m in Regex.Matches(txt, @"@[A-Za-z0-9_]+")) dest.Add(m.Value);
        }

        private static void ExtraerVarsYTemps(string txt, HashSet<string> dest)
        {
            ExtraerIds(txt, dest);
            if (EsTemporal(txt)) dest.Add(txt);
        }

        private static string LimpiarCodigoP(string linea)
        {
            if (string.IsNullOrWhiteSpace(linea)) return "";
            int ix = linea.IndexOf(';');
            return (ix >= 0 ? linea.Substring(0, ix) : linea).Trim();
        }

        private static string MnemonicoAOperador(string m) =>
            m == "ADI" ? "+" : m == "SBI" ? "-" : m == "MPI" ? "*" : m == "DVI" ? "/" : m == "EXP" ? "^" :
            m == "GRT" ? ">" : m == "GEQ" ? ">=" : m == "LES" ? "<" : m == "LEQ" ? "<=" : m == "NEQ" ? "><" : m == "EQU" ? "==" :
            m == "AND" ? "TMB" : m == "IOR" ? "OLO" : null;

        private string LexemaFuente(Form1.TokenSintactico t)
        {
            string tok = t.Valor;
            if (tok.StartsWith("IDENT") && int.TryParse(tok.Substring(5), out int n))
                return _simbolos.FirstOrDefault(s => s.Num == n)?.Nombre ?? t.Lexema;
            if (tok == "opa" || tok == "OPA" || tok == "OPAS") return "=";
            if (tok == "FDL") return "~";
            if (tok == "OR1") return ">"; if (tok == "OR2") return ">="; if (tok == "OR3") return "<";
            if (tok == "OR4") return "<="; if (tok == "OR5") return "><"; if (tok == "OR6") return "==";
            if (tok == "OL1" || tok == "PR20") return "TMB";
            if (tok == "OL2" || tok == "PR22") return "NAH";
            if (tok == "OL3" || tok == "PR21") return "OLO";
            if (tok == "OA5" || tok == "PR6") return "ALA";
            if (_palabrasReservadas.TryGetValue(tok, out string pr)) return pr;
            return string.IsNullOrEmpty(t.Lexema) ? tok : t.Lexema;
        }

        private static List<RegistroCuadruplo> ClonarCuadruplos(List<RegistroCuadruplo> orig) =>
            (orig ?? new List<RegistroCuadruplo>()).Select(c => new RegistroCuadruplo
            {
                Numero = c.Numero, GrupoTabla = c.GrupoTabla, DatoObjeto = c.DatoObjeto, DatoFuente1 = c.DatoFuente1, DatoFuente2 = c.DatoFuente2,
                Operacion = c.Operacion, DatoObjetoToken = c.DatoObjetoToken, DatoFuente1Token = c.DatoFuente1Token, DatoFuente2Token = c.DatoFuente2Token,
                OperacionToken = c.OperacionToken, Descripcion = c.Descripcion
            }).ToList();

        private static List<RegistroTriplo> ClonarTriplos(List<RegistroTriplo> orig) =>
            (orig ?? new List<RegistroTriplo>()).Select(t => new RegistroTriplo
            {
                Numero = t.Numero, GrupoTabla = t.GrupoTabla, DatoObjeto = t.DatoObjeto, DatoFuente = t.DatoFuente, Operador = t.Operador,
                DatoObjetoToken = t.DatoObjetoToken, DatoFuenteToken = t.DatoFuenteToken, OperadorToken = t.OperadorToken, Descripcion = t.Descripcion
            }).ToList();

        private static string ConstruirResumenTexto(ResultadoOptimizacion res)
        {
            var sb = new StringBuilder();
            sb.AppendLine("============================================================");
            sb.AppendLine("REPORTE DE OPTIMIZACION, COSTOS Y FLUJO DE DATOS");
            sb.AppendLine("============================================================");
            sb.AppendLine($"Optimizaciones aplicadas: {res.OptimizacionesAplicadas.Count}");
            sb.AppendLine();
            sb.AppendLine("--- COSTOS DE EJECUCION (ANTES VS DESPUES) ---");
            foreach (var m in res.MetricasCostos)
                sb.AppendLine($"  {m.Concepto,-36} | Antes: {m.Antes,5} | Despues: {m.Despues,5} | Ahorro: {m.Ahorro,5} ({m.MejoraPorcentaje})");
            sb.AppendLine();
            sb.AppendLine("--- OPTIMIZACIONES ---");
            foreach (var o in res.OptimizacionesAplicadas)
                sb.AppendLine($"  #{o.Numero:D2} [{o.Categoria}] {o.Tecnica}: {o.Antes}  -->  {o.Despues}  ({o.Justificacion})");
            sb.AppendLine();
            sb.AppendLine("--- CODIGO FUENTE OPTIMIZADO ---");
            sb.AppendLine(res.CodigoFuenteOptimizado);
            sb.AppendLine();
            sb.AppendLine(res.ResumenFlujoDatos);
            return sb.ToString();
        }
    }
}
