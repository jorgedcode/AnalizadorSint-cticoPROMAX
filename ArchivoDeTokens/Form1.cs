using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ArchivoDeTokens
{
    public partial class Form1 : Form
    {
        private List<ErrorLexico> listaErrores = new List<ErrorLexico>();
        private List<Simbolo> listaSimbolos = new List<Simbolo>();
        private Dictionary<int, Dictionary<string, string>> matrizTransicion = new Dictionary<int, Dictionary<string, string>>();
        private int contadorSimbolos = 1;
        private int contadorLinea = 2;
        private int contE = 0;

        public Form1()
        {
            InitializeComponent();
            CargarMatrizEnMemoria();
            lblEquipo.Text = "Equipo\nHiram García Guerra. #23100161\nJorge Arturo Mata Camacho. #C21100514\nReynaldo Daniel Reyes Parra. #23100202\n\nVersión: 2.4.4 X86 64";
            rtxTokens.Text = "1\n";
            rtxLineasCodigo.Text = "1\n";

            // Validaciones para rtxtCodigo
            rtxtCodigo.KeyDown += RtxtCodigo_KeyDown;
            rtxtCodigo.KeyPress += RtxtCodigo_KeyPress;
        }

        private void CargarMatrizEnMemoria()
        {
            using (SqlConnection con = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT * FROM matriz";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int estadoFila = Convert.ToInt32(reader["ESTADO"]);

                            var filaActual = new Dictionary<string, string>();

                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                string nombreColumna = reader.GetName(i);

                                if (nombreColumna != "ESTADO")
                                {
                                    string valorCelda = reader[i].ToString();
                                    filaActual[nombreColumna] = valorCelda;
                                }
                            }

                            matrizTransicion[estadoFila] = filaActual;
                        }
                    }
                }
            }
            ConfigurarPalabrasReservadasFuncionesEnMatriz();
        }

        private void ConfigurarPalabrasReservadasFuncionesEnMatriz()
        {
            if (matrizTransicion.Count == 0 || !matrizTransicion.ContainsKey(4)) return;

            void AsegurarEstado(int estado, string colTransicion, string valTransicion, string fdcVal, string catVal)
            {
                var fila = new Dictionary<string, string>();
                foreach (var kvp in matrizTransicion[4])
                {
                    fila[kvp.Key] = "148";
                }
                fila["FDC"] = fdcVal;
                fila["CAT"] = catVal;
                if (!string.IsNullOrEmpty(colTransicion))
                {
                    fila[colTransicion] = valTransicion;
                }
                matrizTransicion[estado] = fila;
            }

            // ACTIV -> PR26 (Estado 1 -A-> 2 -C-> 158 -T-> 159 -I-> 160 -V-> 161 -FDC-> 162 [ACEPTA, PR26])
            if (matrizTransicion.ContainsKey(2)) matrizTransicion[2]["C"] = "158";
            AsegurarEstado(158, "T", "159", "149", "");
            AsegurarEstado(159, "I", "160", "149", "");
            AsegurarEstado(160, "V", "161", "149", "");
            AsegurarEstado(161, "", "", "162", "");
            AsegurarEstado(162, "", "", "ACEPTA", "PR26");

            // NADA -> PR27 (Estado 1 -N-> 59 -A-> 60 -D-> 163 -A-> 164 -FDC-> 165 [ACEPTA, PR27])
            if (matrizTransicion.ContainsKey(60)) matrizTransicion[60]["D"] = "163";
            AsegurarEstado(163, "A", "164", "149", "");
            AsegurarEstado(164, "", "", "165", "");
            AsegurarEstado(165, "", "", "ACEPTA", "PR27");

            // DEVO -> PR28 (Estado 1 -D-> 20 -E-> 21 -V-> 166 -O-> 167 -FDC-> 168 [ACEPTA, PR28])
            if (matrizTransicion.ContainsKey(21)) matrizTransicion[21]["V"] = "166";
            AsegurarEstado(166, "O", "167", "149", "");
            AsegurarEstado(167, "", "", "168", "");
            AsegurarEstado(168, "", "", "ACEPTA", "PR28");
        }


        #region ANALIZADOR SINTÁCTICO (TOP-DOWN)

        public class TokenSintactico
        {
            public string Valor { get; set; }
            public int Linea { get; set; }
            public string Lexema { get; set; }
        }

        public class ErrorSintactico
        {
            public int Linea { get; set; }
            public string Descripcion { get; set; }
        }

        public class ExcepcionSintactica : Exception
        {
            public ExcepcionSintactica(string msg) : base(msg) { }
        }

        internal class ParametroFuncion
        {
            public string TokenId { get; set; }
            public string Nombre { get; set; }
            public string Tipo { get; set; }
            public Simbolo SimboloRef { get; set; }
        }

        internal class PasoFuncion
        {
            public Simbolo SimboloDestino { get; set; }
            public NodoExpresion Expresion { get; set; }
            public bool EsRetorno { get; set; }
            public bool EsLlamadaVoid { get; set; }
        }

        internal class FuncionInfo
        {
            public string TokenId { get; set; }
            public string Nombre { get; set; }
            public string TipoRetorno { get; set; }
            public List<ParametroFuncion> Parametros { get; set; } = new List<ParametroFuncion>();
            public List<PasoFuncion> Pasos { get; set; } = new List<PasoFuncion>();
            public Simbolo SimboloFuncion { get; set; }
            public bool TieneRetorno { get; set; }
        }

        private int punteroSintactico = 0;
        private int _currentMemoryOffset = 0x1000;
        private string _ambitoActual = "Global";
        private Dictionary<string, FuncionInfo> _funcionesDeclaradas = new Dictionary<string, FuncionInfo>();
        private FuncionInfo _funcionActual = null;
        private List<TokenSintactico> tokensSintacticosObj = new List<TokenSintactico>();
        private List<ErrorSintactico> listaErroresSintacticos = new List<ErrorSintactico>();
        private StringBuilder traduccionSintactica = new StringBuilder();
        private StringBuilder trazaTopDown = new StringBuilder();
        private List<string> pasosTraza = new List<string>();
        private ResultadoCodigoIntermedio _ultimoCodigoIntermedio = null;
        private ResultadoOptimizacion _ultimaOptimizacion = null;
        private ResultadoCodigoObjeto _ultimoCodigoObjeto = null;

        private void AsignarMemoria(Simbolo sim)
        {
            if (sim == null || !string.IsNullOrEmpty(sim.Direccion)) return;
            sim.Ambito = _ambitoActual;
            sim.Direccion = "0x" + _currentMemoryOffset.ToString("X4");
            if (sim.Tipo == "COMP" || sim.Tipo == "FLOT") _currentMemoryOffset += 4;
            else if (sim.Tipo == "CAR") _currentMemoryOffset += 2;
            else if (sim.Tipo == "CAD") _currentMemoryOffset += 16;
            else if (sim.Tipo == "BOOL" || sim.Tipo == "LOGI") _currentMemoryOffset += 1;
            else if (sim.Tipo != null && sim.Tipo.StartsWith("FUNC")) _currentMemoryOffset += 8;
            else _currentMemoryOffset += 4;
        }
        private void RegistrarPasoTopDown(string paso)
        {
            pasosTraza.Add(paso);
        }
        private string ObtenerTokensConsumidos(int inicio, int fin)
        {
            List<string> consumidos = new List<string>();
            for (int i = inicio; i < fin && i < tokensSintacticosObj.Count; i++)
            {
                consumidos.Add(tokensSintacticosObj[i].Valor);
            }
            return string.Join(" ", consumidos);
        }
        Dictionary<string, string> palabrasReservadas = new Dictionary<string, string>
        {
            ["PR1"] = "INI",
            ["PR2"] = "FIN",
            ["PR3"] = "NVO",
            ["PR4"] = "COMP",
            ["PR5"] = "FLOT",
            ["OA1"] = "+",
            ["OA2"] = "-",
            ["OA3"] = "*",
            ["OA4"] = "/",
            ["OA5"] = "ALA",
            ["PR7"] = "CICLO",
            ["PR8"] = "MTS",
            ["PR9"] = "VE",
            ["PR10"] = "DETEN",
            ["PR11"] = "SI",
            ["PR12"] = "SINO",
            ["PR13"] = "VIENE",
            ["PR14"] = "VA",
            ["PR15"] = "LOGI",
            ["PR16"] = "LEG",
            ["PR17"] = "MENT",
            ["PR18"] = "MTX",
            ["PR19"] = "PTX",
            ["PR20"] = "TMB",
            ["PR21"] = "OLO",
            ["PR22"] = "NAH",
            ["PR23"] = "NINT",
            ["PR24"] = "CASO",
            ["PR25"] = "LVC",
            ["PR26"] = "ACTIV",
            ["PR27"] = "NADA",
            ["PR28"] = "DEVO",
            ["ce07"] = "(",
            ["ce08"] = ")",
            ["ce09"] = "{",
            ["ce10"] = "}",
            ["ce11"] = ":",
            ["ce12"] = ",",
            ["ce18"] = ";",
        };


        // Retorna el token en la posición actual
        private string TokenActual()
        {
            if (punteroSintactico < tokensSintacticosObj.Count)
                return tokensSintacticosObj[punteroSintactico].Valor;
            return "EOF";
        }

        // Retorna la línea del token actual
        private int LineaActual()
        {
            if (punteroSintactico < tokensSintacticosObj.Count)
                return tokensSintacticosObj[punteroSintactico].Linea;
            return tokensSintacticosObj.Count > 0 ? tokensSintacticosObj.Last().Linea : 0;
        }

        private string TokenSiguiente()
        {
            if (punteroSintactico + 1 < tokensSintacticosObj.Count)
                return tokensSintacticosObj[punteroSintactico + 1].Valor;
            return "EOF";
        }

        private void RegistrarTraduccion(string regla)
        {
            traduccionSintactica.AppendLine($"Línea {LineaActual()}: {regla}");
        }

        // Verifica y avanza el puntero
        private void Match(string esperado)
        {
            string actual = TokenActual();

            if (actual == "EOF")
                throw new ExcepcionSintactica($"Se llegó al final inesperadamente. Faltó: '{esperado}'");

            if (esperado == "ID" && actual.StartsWith("IDENT")) { punteroSintactico++; return; }
            if (esperado == "opa" && (actual == "opa" || actual == "OPA" || actual == "OPAS")) { punteroSintactico++; return; }
            if (esperado == "CNU" && (actual == "CNU" || actual == "CN")) { punteroSintactico++; return; }

            if (actual == esperado)
            {
                punteroSintactico++;
            }
            else
            {
                if (esperado.StartsWith("PR") || esperado.StartsWith("OA") || esperado.StartsWith("ce"))
                {
                    throw new ExcepcionSintactica($"Se esperaba '{palabrasReservadas[esperado]}', pero se encontró '{actual}'.");
                }
                else
                {
                    throw new ExcepcionSintactica($"Se esperaba '{esperado}', pero se encontró '{actual}'.");
                }
            }
        }


        private void ParsePrograma()
        {
            RegistrarTraduccion("INICIO_PROGRAMA -> PR1");
            Match("PR1"); // INI

            bool tieneLlavesPrograma = false;
            if (TokenActual() == "ce09")
            {
                Match("ce09");
                tieneLlavesPrograma = true;
            }

            ParseInstruccionesBloque(); // INSTRUCCIONES

            if (tieneLlavesPrograma && TokenActual() == "ce10")
            {
                Match("ce10");
            }

            RegistrarTraduccion("FIN_PROGRAMA -> PR2");
            Match("PR2"); // FIN
        }

        private void ParseInstruccionesBloque()
        {
            // Ejecuta instrucciones mientras no se llegue a cierres de bloque o fin de programa
            while (TokenActual() != "PR2" && TokenActual() != "ce10" && TokenActual() != "PR10" && TokenActual() != "EOF")
            {
                try
                {
                    ParseInstruccion();
                }
                catch (ExcepcionSintactica ex)
                {
                    // Acumular error y recuperar el parser (Modo Pánico)
                    listaErroresSintacticos.Add(new ErrorSintactico { Linea = LineaActual(), Descripcion = ex.Message });
                    RecuperarModoPanico();
                }
            }
        }

        private void RecuperarModoPanico()
        {
            while (TokenActual() != "FDL" && TokenActual() != "ce10" && TokenActual() != "ce09" && TokenActual() != "EOF")
            {
                punteroSintactico++;
            }

            if (TokenActual() == "FDL")
            {
                punteroSintactico++;
            }
            else if (TokenActual() == "ce09")
            {
                punteroSintactico++;
                ParseInstruccionesBloque();
                if (TokenActual() == "ce10")
                {
                    punteroSintactico++;
                }
            }
        }

        private void ParseInstruccion()
        {
            string t = TokenActual();

            // Ruteador Principal de Instrucciones
            if (t == "PR3" || t == "PR03") ParseIN01();
            else if (t == "PR4" || t == "PR04") ParseIN02();
            else if (t == "PR5" || t == "PR05") ParseIN03();
            else if (t == "PR07" || t == "PR7") ParseIN05();
            else if (t == "PR08" || t == "PR8") ParseIN06();
            else if (t == "PR13") ParseIN07();
            else if (t == "PR14") ParseIN08();
            else if (t == "PR15") ParseIN09();
            else if (t == "PR18") ParseIN10();
            else if (t == "PR19") ParseIN11();
            else if (t == "OL2") ParseIN14();
            else if (t == "PR11") ParseIN15();
            else if (t == "PR9" || t == "PR09") ParseIN16();
            else if (t == "PR23") ParseIN17();
            else if (t == "PR26") ParseIN18();
            else if (t == "PR28") ParseIN19();
            else if (t.StartsWith("IDENT") || t == "ID")
            {
                if (TokenSiguiente() == "ce07")
                {
                    ParseLlamadaFuncionInstruccion();
                }
                else
                {
                    ParseAsignacion();
                }
            }
            else if (t.StartsWith("IDENT") || t == "CNU" || t == "CN")
            {
                string next = TokenSiguiente();
                if (next == "OA5" || next == "OA05") ParseIN04();
                else if (next == "OL1") ParseIN12();
                else if (next == "OL3") ParseIN13();
                else throw new ExcepcionSintactica($"Estructura no reconocida comenzando con '{t}'");
            }
            else
            {
                throw new ExcepcionSintactica($"No se reconoce el inicio de la instrucción: '{t}'");
            }
        }

        private void ParseIN01()
        {
            RegistrarTraduccion("IN01 -> PR03 ID opa ARG1 FDL");
            Match(TokenActual());
            string tokenVar = TokenActual();
            Match("ID");
            Match("opa");
            NodoExpresion expr = ParseExpresion();
            string tipoExpr = InferirTipo(expr);
            if (tipoExpr == "NADA" || tipoExpr == "DESC")
            {
                throw new ExcepcionSintactica($"Error Semántico: No se puede inferir un tipo válido a partir de '{tipoExpr}'.");
            }
            Simbolo sim = ObtenerSimboloPorToken(tokenVar);
            if (sim != null)
            {
                if (!string.IsNullOrEmpty(sim.Tipo))
                    throw new ExcepcionSintactica($"Error Semántico: La variable '{sim.Nombre}' ya ha sido declarada previamente.");
                sim.Tipo = tipoExpr;
                AsignarMemoria(sim);
                sim.Valor = ResolverExpresion(expr);
                sim.Inicializada = true;
                if (_funcionActual != null)
                {
                    _funcionActual.Pasos.Add(new PasoFuncion { SimboloDestino = sim, Expresion = expr, EsRetorno = false });
                }
            }
            Match("FDL");
            ActualizarSimbolos();
        }

        private void ParseIN02()
        {
            string msg = "IN02 -> PR04 ID";
            Match(TokenActual()); 
            string tokenVar = TokenActual();
            Match("ID");
            
            Simbolo sim = ObtenerSimboloPorToken(tokenVar);
            if (sim != null) {
                if (!string.IsNullOrEmpty(sim.Tipo)) throw new ExcepcionSintactica($"Error Semántico: La variable '{sim.Nombre}' ya ha sido declarada previamente.");
                sim.Tipo = "COMP";
                AsignarMemoria(sim);
            }

            if (TokenActual().StartsWith("OPA") || TokenActual() == "opa") 
            { 
                Match(TokenActual()); 
                NodoExpresion expr = ParseOPAR(); 
                
                string tipoExpr = InferirTipo(expr);
                if (tipoExpr != "COMP" && tipoExpr != "DESC")
                {
                    throw new ExcepcionSintactica($"Error Semántico: No se puede asignar '{tipoExpr}' a la variable entera '{sim?.Nombre}'.");
                }
                
                if (sim != null) 
                {
                    sim.Valor = ResolverExpresion(expr);
                    sim.Inicializada = true;
                    if (_funcionActual != null)
                    {
                        _funcionActual.Pasos.Add(new PasoFuncion { SimboloDestino = sim, Expresion = expr, EsRetorno = false });
                    }
                }
                msg += " [OPA OPAR] FDL"; 
                RegistrarTraduccion(msg);
                traduccionSintactica.AppendLine("Árbol de Expresión:\r\n" + GenerarArbolTexto(expr));
            }
            else
            {
                msg += " FDL";
                RegistrarTraduccion(msg);
            }
            Match("FDL");
            ActualizarSimbolos();
        }

        private void ParseIN03()
        {
            string msg = "IN03 -> PR05 ID";
            Match(TokenActual()); 
            string tokenVar = TokenActual();
            Match("ID");

            Simbolo sim = ObtenerSimboloPorToken(tokenVar);
            if (sim != null) {
                if (!string.IsNullOrEmpty(sim.Tipo)) throw new ExcepcionSintactica($"Error Semántico: La variable '{sim.Nombre}' ya ha sido declarada previamente.");
                sim.Tipo = "FLOT";
                AsignarMemoria(sim);
            }

            if (TokenActual().StartsWith("OPA") || TokenActual() == "opa") 
            { 
                Match(TokenActual()); 
                NodoExpresion expr = ParseOPAR(); 
                
                string tipoExpr = InferirTipo(expr);
                if (tipoExpr == "CAD" || tipoExpr == "CAR" || tipoExpr == "BOOL" || tipoExpr == "LOGI" || tipoExpr == "NADA")
                {
                    throw new ExcepcionSintactica($"Error Semántico: No se puede asignar '{tipoExpr}' a la variable flotante '{sim?.Nombre}'.");
                }

                if (sim != null) 
                {
                    sim.Valor = ResolverExpresion(expr);
                    sim.Inicializada = true;
                    if (_funcionActual != null)
                    {
                        _funcionActual.Pasos.Add(new PasoFuncion { SimboloDestino = sim, Expresion = expr, EsRetorno = false });
                    }
                }
                msg += " [OPA OPAR] FDL"; 
                RegistrarTraduccion(msg);
                traduccionSintactica.AppendLine("Árbol de Expresión:\r\n" + GenerarArbolTexto(expr));
            }
            else
            {
                msg += " FDL";
                RegistrarTraduccion(msg);
            }
            Match("FDL");
            ActualizarSimbolos();
        }

        private void ParseIN04()
        {
            RegistrarTraduccion("IN04 -> ARG4 PR6 ARG4 FDL");
            ParseARG4();
            if (TokenActual() == "PR6" || TokenActual() == "PR06")
            {
                Match(TokenActual());
            }
            else
            {
                throw new ExcepcionSintactica($"Se esperaba PR6 (ALA) entre los argumentos, se encontró {TokenActual()}");
            }
            ParseARG4();
            Match("FDL");
        }

        private void ParseIN05()
        {
            RegistrarTraduccion("IN05 (PARA) -> PR07 ce07 PR4 ID opa ARG2 ce18 CONDIC ce18 INCRE ce08 ce09 INSTR ce10");
            Match(TokenActual()); Match("ce07");

            string ambitoPrevio = _ambitoActual;
            _ambitoActual = "Local (PARA)";

            if (TokenActual() == "PR4" || TokenActual() == "PR04")
            {
                Match(TokenActual());
            }
            string tokenVar = TokenActual();
            Match("ID");

            Simbolo sim = ObtenerSimboloPorToken(tokenVar);
            if (sim != null)
            {
                if (string.IsNullOrEmpty(sim.Tipo))
                {
                    sim.Tipo = "COMP";
                    AsignarMemoria(sim);
                }
            }

            Match("opa");
            NodoExpresion exprIni = ParseOPAR(); // ARG2
            string tipoIni = InferirTipo(exprIni);
            if (tipoIni != "COMP" && tipoIni != "DESC")
            {
                throw new ExcepcionSintactica($"Error Semántico: El valor inicial del ciclo CICLO debe ser entero (COMP), pero se obtuvo '{tipoIni}'.");
            }
            if (sim != null)
            {
                sim.Valor = ResolverExpresion(exprIni);
                sim.Inicializada = true;
            }
            ActualizarSimbolos();

            Match("ce18");
            NodoExpresion cond = ParseCONDIC();
            string tipoCond = InferirTipo(cond);
            if (tipoCond != "LOGI" && tipoCond != "BOOL")
            {
                throw new ExcepcionSintactica($"Error Semántico: La condición del ciclo CICLO debe ser booleana (LOGI), pero se obtuvo '{tipoCond}'.");
            }
            Match("ce18");

            string tokenVarInc = TokenActual();
            Match("ID");
            Match("opa");
            NodoExpresion exprInc = ParseOPAR(); // INCRE
            InferirTipo(exprInc);

            Match("ce08"); Match("ce09");
            try
            {
                ParseInstruccionesBloque();
            }
            finally
            {
                _ambitoActual = ambitoPrevio;
            }
            Match("ce10");
            ActualizarSimbolos();
        }

        private void ParseIN06()
        {
            RegistrarTraduccion("IN06 (MIENTRAS) -> PR08 ce07 CONDIC ce08 ce09 INSTR ce10");
            Match(TokenActual()); Match("ce07");
            NodoExpresion cond = ParseCONDIC();
            string tipoCond = InferirTipo(cond);
            if (tipoCond != "LOGI" && tipoCond != "BOOL")
                throw new ExcepcionSintactica($"Error Semántico: La condición del ciclo MTS debe ser booleana (LOGI), pero se obtuvo '{tipoCond}'.");
            Match("ce08"); Match("ce09");
            string ambitoPrevio = _ambitoActual;
            _ambitoActual = "Local (MIENTRAS)";
            ParseInstruccionesBloque(); 
            _ambitoActual = ambitoPrevio;
            Match("ce10");
        }

        private void ParseIN07()
        {
            RegistrarTraduccion("IN07 (ENTRADA) -> PR13 ce07 ID ce08 FDL");
            Match(TokenActual()); Match("ce07");
            string tokenVar = TokenActual();
            Match("ID");
            Simbolo sim = ObtenerSimboloPorToken(tokenVar);
            if (sim != null)
            {
                if (string.IsNullOrEmpty(sim.Tipo))
                    throw new ExcepcionSintactica($"Error Semántico: La variable '{sim.Nombre}' en VIENE no ha sido declarada.");
                if (string.IsNullOrEmpty(sim.Valor))
                    sim.Valor = ValorPorDefectoSegunTipo(sim.Tipo);
                sim.Inicializada = true;
                ActualizarSimbolos();
            }
            Match("ce08"); Match("FDL");
        }

        private void ParseIN08()
        {
            RegistrarTraduccion("IN08 (IMPRIMIR) -> PR14 ce07 ARG7 ce08 FDL");
            Match(TokenActual()); Match("ce07");
            string t = TokenActual();
            if (t.StartsWith("IDENT") || t == "ID" || t == "CNU" || t == "CN" || t == "CAD" || t == "CAR" || t == "PR16" || t == "PR17" || t == "OL2" || t == "ce07")
            {
                NodoExpresion expr = ParseExpresion();
                string tipo = InferirTipo(expr);
                if (tipo == "NADA")
                {
                    throw new ExcepcionSintactica("Error Semántico: No se puede imprimir el resultado de una función de tipo 'NADA' (void).");
                }
            }
            else throw new ExcepcionSintactica($"Argumento no válido para VA: {t}");
            Match("ce08"); Match("FDL");
        }

        private void ParseIN09()
        {
            string msg = "IN09 (LOGI) -> PR15 ID";
            
            Match(TokenActual()); 
            string tokenVar = TokenActual();
            Match("ID");

            Simbolo sim = ObtenerSimboloPorToken(tokenVar);
            if (sim != null) {
                if (!string.IsNullOrEmpty(sim.Tipo)) throw new ExcepcionSintactica($"Error Semántico: La variable '{sim.Nombre}' ya ha sido declarada previamente.");
                sim.Tipo = "LOGI";
                AsignarMemoria(sim);
            }

            if (TokenActual().StartsWith("OPA") || TokenActual() == "opa")
            {
                Match("opa");
                NodoExpresion expr = ParseCONDIC();
                string tipoExpr = InferirTipo(expr);
                if (tipoExpr != "LOGI" && tipoExpr != "BOOL")
                {
                    throw new ExcepcionSintactica($"Error Semántico: No se puede asignar '{tipoExpr}' a la variable booleana (LOGI) '{sim?.Nombre}'. Se esperaba LEG, MENT o expresión lógica.");
                }
                
                if (sim != null) {
                    sim.Valor = ResolverExpresion(expr);
                    sim.Inicializada = true;
                    if (_funcionActual != null)
                    {
                        _funcionActual.Pasos.Add(new PasoFuncion { SimboloDestino = sim, Expresion = expr, EsRetorno = false });
                    }
                }
                msg += " [opa CONDIC] FDL";
                RegistrarTraduccion(msg);
                traduccionSintactica.AppendLine("Árbol de Expresión:\r\n" + GenerarArbolTexto(expr));
            }
            else
            {
                msg += " FDL";
                RegistrarTraduccion(msg);
            }
            Match("FDL");
            ActualizarSimbolos();
        }

        private void ParseIN10()
        {
            string msg = "IN10 (CADENA) -> PR18 ID";
            Match(TokenActual()); 
            string tokenVar = TokenActual(); // Capturar variable
            Match("ID");

            Simbolo sim = ObtenerSimboloPorToken(tokenVar);
            if (sim != null) {
                if (!string.IsNullOrEmpty(sim.Tipo)) throw new ExcepcionSintactica($"Error Semántico: La variable '{sim.Nombre}' ya ha sido declarada previamente.");
                sim.Tipo = "CAD";
                AsignarMemoria(sim);
            }

            if (TokenActual().StartsWith("OPA") || TokenActual() == "opa") 
            { 
                Match(TokenActual()); 
                NodoExpresion expr = ParseOPAR();
                string tipoExpr = InferirTipo(expr);
                
                if (tipoExpr != "CAD")
                    throw new ExcepcionSintactica($"Error Semántico: No se puede asignar '{tipoExpr}' a la variable de texto '{sim?.Nombre}'.");
                
                if (sim != null) 
                {
                    sim.Valor = ResolverExpresion(expr);
                    sim.Inicializada = true;
                    if (_funcionActual != null)
                    {
                        _funcionActual.Pasos.Add(new PasoFuncion { SimboloDestino = sim, Expresion = expr, EsRetorno = false });
                    }
                }
                msg += " [opa CAD] FDL"; 
                RegistrarTraduccion(msg);
                traduccionSintactica.AppendLine("Árbol de Expresión:\r\n" + GenerarArbolTexto(expr));
            }
            else
            {
                msg += " FDL";
                RegistrarTraduccion(msg);
            }
            Match("FDL");
            ActualizarSimbolos();
        }

        private void ParseIN11()
        {
            string msg = "IN11 (CARACTER) -> PR19 ID";
            Match(TokenActual()); 
            string tokenVar = TokenActual();
            Match("ID");

            Simbolo sim = ObtenerSimboloPorToken(tokenVar);
            if (sim != null) {
                if (!string.IsNullOrEmpty(sim.Tipo)) throw new ExcepcionSintactica($"Error Semántico: La variable '{sim.Nombre}' ya ha sido declarada previamente.");
                sim.Tipo = "CAR";
                AsignarMemoria(sim);
            }

            if (TokenActual().StartsWith("OPA") || TokenActual() == "opa")
            {
                Match("opa");
                NodoExpresion expr = ParseOPAR();
                string tipoExpr = InferirTipo(expr);
                
                if (tipoExpr != "CAR")
                    throw new ExcepcionSintactica($"Error Semántico: No se puede asignar '{tipoExpr}' a la variable de caracter '{sim?.Nombre}'.");

                if (sim != null) 
                {
                    sim.Valor = ResolverExpresion(expr);
                    sim.Inicializada = true;
                    if (_funcionActual != null)
                    {
                        _funcionActual.Pasos.Add(new PasoFuncion { SimboloDestino = sim, Expresion = expr, EsRetorno = false });
                    }
                }
                msg += " [opa CAR] FDL";
                RegistrarTraduccion(msg);
                traduccionSintactica.AppendLine("Árbol de Expresión:\r\n" + GenerarArbolTexto(expr));
            }
            else
            {
                msg += " FDL";
                RegistrarTraduccion(msg);
            }
            Match("FDL");
            ActualizarSimbolos();
        }

        private void ParseIN12() { RegistrarTraduccion("IN12 -> CONDIC PR20 CONDIC"); ParseCONDIC(); Match("PR20"); ParseCONDIC(); }
        private void ParseIN13() { RegistrarTraduccion("IN13 -> CONDIC PR21 CONDIC"); ParseCONDIC(); Match("PR21"); ParseCONDIC(); }

        // ParseIN14 Sin implementación de arbol de expresiones
        //private void ParseIN14() { RegistrarTraduccion("IN14 -> OL2 ce07 CONDIC ce08"); Match(TokenActual()); Match("ce07"); ParseCONDIC(); Match("ce08"); }

        private NodoExpresion ParseIN14()
        {
            RegistrarTraduccion("IN14 -> OL2 ce07 CONDIC ce08");

            string operador = TokenActual();
            Match(operador);
            Match("ce07");

            
            NodoExpresion arbolInterno = ParseCONDIC();

            Match("ce08");

            return new NodoUnario
            {
                Operador = operador,
                Operando = arbolInterno
            };
        }

        private void ParseIN15()
        {
            RegistrarPasoTopDown("\n=== INICIANDO REDUCCIÓN TOP-DOWN PARA SI/SINO ===");

            string tPR11 = TokenActual();
            Match("PR11");
            string tParAb = TokenActual();
            Match("ce07");

            RegistrarPasoTopDown($"1) {tPR11} {tParAb} ... (Evaluando condición interior)");

            // Capturamos dónde empieza la condición
            int inicioCondic = punteroSintactico;
            NodoExpresion cond = ParseCONDIC(); // Descendemos
            string tipoCond = InferirTipo(cond);
            if (tipoCond != "LOGI" && tipoCond != "BOOL")
                throw new ExcepcionSintactica($"Error Semántico: La condición de la estructura SI debe ser booleana (LOGI), pero se obtuvo '{tipoCond}'.");
            int finCondic = punteroSintactico; // Capturamos dónde terminó

            // Extraemos los tokens exactos que formaron la condición
            string tokensCondic = ObtenerTokensConsumidos(inicioCondic, finCondic);
            RegistrarPasoTopDown($"   -> Los tokens [ {tokensCondic} ] se reducen a: CONDIC");
            RegistrarPasoTopDown($"2) {tPR11} {tParAb} CONDIC ...");

            string tParCe = TokenActual();
            Match("ce08");
            string tLlaAb = TokenActual();
            Match("ce09");

            RegistrarPasoTopDown($"3) {tPR11} {tParAb} CONDIC {tParCe} {tLlaAb} ... (Evaluando bloque interno)");

            int inicioInstr = punteroSintactico;
            string ambitoPrevio = _ambitoActual;
            _ambitoActual = "Local (SI)";
            ParseInstruccionesBloque();
            _ambitoActual = ambitoPrevio;
            int finInstr = punteroSintactico;

            string tokensInstr = ObtenerTokensConsumidos(inicioInstr, finInstr);
            RegistrarPasoTopDown($"   -> Los tokens [ {tokensInstr} ] se reducen a: INSTR");
            RegistrarPasoTopDown($"4) {tPR11} {tParAb} CONDIC {tParCe} {tLlaAb} INSTR ...");

            string tLlaCe = TokenActual();
            Match("ce10");

            RegistrarPasoTopDown($"5) {tPR11} {tParAb} CONDIC {tParCe} {tLlaAb} INSTR {tLlaCe}");
            RegistrarPasoTopDown("6) ---> Se reduce a: IN15 (Estructura SI completada)");

            if (TokenActual() == "PR12")
            {
                RegistrarPasoTopDown("\n--- EXTENSIÓN SINO DETECTADA ---");
                string tPR12 = TokenActual();
                Match("PR12");
                string tLlaAbSino = TokenActual();
                Match("ce09");

                RegistrarPasoTopDown($"7) {tPR12} {tLlaAbSino} ... (Evaluando bloque SINO)");

                int inicioInstrSino = punteroSintactico;
                _ambitoActual = "Local (SINO)";
                ParseInstruccionesBloque();
                _ambitoActual = ambitoPrevio;
                int finInstrSino = punteroSintactico;

                string tokensInstrSino = ObtenerTokensConsumidos(inicioInstrSino, finInstrSino);
                RegistrarPasoTopDown($"   -> Los tokens [ {tokensInstrSino} ] se reducen a: INSTR");

                string tLlaCeSino = TokenActual();
                Match("ce10");

                RegistrarPasoTopDown($"8) {tPR12} {tLlaAbSino} INSTR {tLlaCeSino}");
                RegistrarPasoTopDown("9) ---> Se reduce a: IN15 (Estructura SI-SINO completada)");
            }
        }
        /*
        private void ParseIN15()
        {
            string msg = "IN15 (SI";
            Match(TokenActual()); Match("ce07"); ParseCONDIC(); Match("ce08"); Match("ce09"); ParseInstruccionesBloque(); Match("ce10");
            if (TokenActual() == "PR12")
            {
                Match("PR12"); Match("ce09"); ParseInstruccionesBloque(); Match("ce10");
                msg += "-NO";
            }
            msg += ") -> PR11 ce07 CONDIC ce08 ce09 INSTR ce10 [PR12 ce09 INSTR ce10]";
            RegistrarTraduccion(msg);
        }
        */

        private void ParseIN16()
        {
            RegistrarTraduccion("IN16 (HAZ-MIENTRAS) -> PR9 ce09 INSTR ce10 PR8 ce07 CONDIC ce08 FDL");
            Match(TokenActual()); Match("ce09"); 
            string ambitoPrevio = _ambitoActual;
            _ambitoActual = "Local (HAZ-MIENTRAS)";
            ParseInstruccionesBloque(); 
            _ambitoActual = ambitoPrevio;
            Match("ce10");
            if (TokenActual() == "PR8" || TokenActual() == "PR08") Match(TokenActual());
            Match("ce07");
            NodoExpresion cond = ParseCONDIC();
            string tipoCond = InferirTipo(cond);
            if (tipoCond != "LOGI" && tipoCond != "BOOL")
                throw new ExcepcionSintactica($"Error Semántico: La condición del ciclo VE-MTS debe ser booleana (LOGI), pero se obtuvo '{tipoCond}'.");
            Match("ce08"); Match("FDL");
        }

        private void ParseIN17()
        {
            RegistrarTraduccion("IN17 (SWITCH) -> PR23 ce07 ID ce08 ce09 [PR24 ARG12 ce11 INSTR PR10 FDL] [PR25 ce11 INSTR PR10 FDL] ce10");
            Match(TokenActual()); Match("ce07"); Match("ID"); Match("ce08"); Match("ce09");
            string ambitoPrevio = _ambitoActual;
            while (TokenActual() == "PR24")
            {
                Match("PR24");
                string t = TokenActual();
                if (t == "CNU" || t == "CN" || t == "CAD" || t == "CAR" || t == "PR16" || t == "PR17") Match(t);
                Match("ce11"); 
                _ambitoActual = "Local (CASO SWITCH)";
                ParseInstruccionesBloque(); 
                _ambitoActual = ambitoPrevio;
                Match("PR10"); Match("FDL");
            }
            if (TokenActual() == "PR25")
            {
                Match("PR25"); Match("ce11"); 
                _ambitoActual = "Local (DEFECTO SWITCH)";
                ParseInstruccionesBloque(); 
                _ambitoActual = ambitoPrevio;
                Match("PR10");
                if (TokenActual() == "FDL") Match("FDL");
            }
            Match("ce10");
        }

        private string MapearTokenATipoDato(string t, bool permitirNada)
        {
            if (t == "PR4" || t == "PR04") return "COMP";
            if (t == "PR5" || t == "PR05") return "FLOT";
            if (t == "PR15") return "LOGI";
            if (t == "PR18") return "CAD";
            if (t == "PR19") return "CAR";
            if (permitirNada && t == "PR27") return "NADA";
            return null;
        }

        private string ValorPorDefectoSegunTipo(string tipo)
        {
            switch (tipo)
            {
                case "COMP": return "0";
                case "FLOT": return "0.0";
                case "CAD": return "\"\"";
                case "CAR": return "' '";
                case "LOGI":
                case "BOOL": return "LEG";
                default: return "";
            }
        }

        private void ValidarCompatibilidadTipos(string tipoEsperado, string tipoRecibido, string contexto)
        {
            if (tipoRecibido == "NADA")
                throw new ExcepcionSintactica($"Error Semántico: No se puede utilizar un tipo 'NADA' (void) en {contexto}.");
            if (tipoEsperado == "COMP" && tipoRecibido != "COMP" && tipoRecibido != "DESC")
                throw new ExcepcionSintactica($"Error Semántico: Se esperaba tipo 'COMP', pero se recibió '{tipoRecibido}' en {contexto}.");
            if (tipoEsperado == "FLOT" && (tipoRecibido == "CAD" || tipoRecibido == "CAR" || tipoRecibido == "LOGI" || tipoRecibido == "BOOL"))
                throw new ExcepcionSintactica($"Error Semántico: Se esperaba tipo 'FLOT', pero se recibió '{tipoRecibido}' en {contexto}.");
            if (tipoEsperado == "CAR" && tipoRecibido != "CAR")
                throw new ExcepcionSintactica($"Error Semántico: Se esperaba tipo 'CAR', pero se recibió '{tipoRecibido}' en {contexto}.");
            if (tipoEsperado == "CAD" && tipoRecibido != "CAD")
                throw new ExcepcionSintactica($"Error Semántico: Se esperaba tipo 'CAD', pero se recibió '{tipoRecibido}' en {contexto}.");
            if ((tipoEsperado == "LOGI" || tipoEsperado == "BOOL") && tipoRecibido != "LOGI" && tipoRecibido != "BOOL")
                throw new ExcepcionSintactica($"Error Semántico: Se esperaba tipo 'LOGI', pero se recibió '{tipoRecibido}' en {contexto}.");
        }

        // IN18: Declaración de Función (ACTIV)
        // Gramática: PR26 (TIPO | PR27) ID ce07 [TIPO ID (ce12 TIPO ID)*] ce08 ce09 INSTR ce10
        private void ParseIN18()
        {
            if (_funcionActual != null)
            {
                throw new ExcepcionSintactica("Error Semántico: No se permite declarar una función (ACTIV) dentro de otra función.");
            }

            Match("PR26"); // ACTIV

            string tokenTipoRet = TokenActual();
            string tipoRetorno = MapearTokenATipoDato(tokenTipoRet, true);
            if (tipoRetorno != null)
            {
                Match(tokenTipoRet);
            }
            else if (tokenTipoRet.StartsWith("IDENT") || tokenTipoRet == "ID")
            {
                // Si omiten el tipo después de ACTIV, se asume NADA (void)
                tipoRetorno = "NADA";
            }
            else
            {
                throw new ExcepcionSintactica($"Error Sintáctico: Se esperaba el tipo de retorno de la función (COMP, FLOT, LOGI, MTX, PTX o NADA) después de ACTIV, pero se encontró '{tokenTipoRet}'.");
            }

            string tokenFunc = TokenActual();
            Match("ID");

            Simbolo simFunc = ObtenerSimboloPorToken(tokenFunc);
            string nombreFunc = simFunc != null ? simFunc.Nombre : tokenFunc;

            if (_funcionesDeclaradas.ContainsKey(tokenFunc) || (simFunc != null && !string.IsNullOrEmpty(simFunc.Tipo)))
            {
                throw new ExcepcionSintactica($"Error Semántico: El identificador de función '{nombreFunc}' ya ha sido declarado previamente.");
            }

            if (simFunc != null)
            {
                simFunc.Tipo = $"FUNC ({tipoRetorno})";
                simFunc.Valor = tipoRetorno == "NADA" ? "NADA" : "Función";
                simFunc.Inicializada = true;
                AsignarMemoria(simFunc);
            }

            FuncionInfo funcInfo = new FuncionInfo
            {
                TokenId = tokenFunc,
                Nombre = nombreFunc,
                TipoRetorno = tipoRetorno,
                SimboloFuncion = simFunc,
                TieneRetorno = false
            };

            Match("ce07"); // '('

            string ambitoPrevio = _ambitoActual;
            _ambitoActual = $"Local ({nombreFunc})";

            // Lista de parámetros opcionales: [TIPO ID (ce12 TIPO ID)*]
            if (TokenActual() != "ce08")
            {
                while (true)
                {
                    string tokTipoParam = TokenActual();
                    if (tokTipoParam == "PR27")
                    {
                        throw new ExcepcionSintactica($"Error Semántico: Un parámetro en la función '{nombreFunc}' no puede ser de tipo 'NADA' (void).");
                    }

                    string tipoParam = MapearTokenATipoDato(tokTipoParam, false);
                    if (tipoParam == null)
                    {
                        throw new ExcepcionSintactica($"Error Sintáctico: Se esperaba un tipo de dato válido (COMP, FLOT, LOGI, MTX, PTX) para el parámetro de '{nombreFunc}', pero se encontró '{tokTipoParam}'.");
                    }
                    Match(tokTipoParam);

                    string tokIdParam = TokenActual();
                    Match("ID");

                    Simbolo simParam = ObtenerSimboloPorToken(tokIdParam);
                    string nombreParam = simParam != null ? simParam.Nombre : tokIdParam;

                    if (simParam != null)
                    {
                        if (!string.IsNullOrEmpty(simParam.Tipo))
                        {
                            throw new ExcepcionSintactica($"Error Semántico: El parámetro '{nombreParam}' ya ha sido declarado previamente.");
                        }
                        simParam.Tipo = tipoParam;
                        AsignarMemoria(simParam);
                        simParam.Valor = ValorPorDefectoSegunTipo(tipoParam);
                        simParam.Inicializada = true;
                    }

                    funcInfo.Parametros.Add(new ParametroFuncion
                    {
                        TokenId = tokIdParam,
                        Nombre = nombreParam,
                        Tipo = tipoParam,
                        SimboloRef = simParam
                    });

                    if (TokenActual() == "ce12" || TokenActual() == "ce18")
                    {
                        Match(TokenActual()); // ',' o ';'
                    }
                    else
                    {
                        break;
                    }
                }
            }

            Match("ce08"); // ')'
            Match("ce09"); // '{'

            _funcionesDeclaradas[tokenFunc] = funcInfo;

            RegistrarTraduccion($"IN18 (FUNCION) -> PR26 {tipoRetorno} ID ce07 PARAMS({funcInfo.Parametros.Count}) ce08 ce09 INSTR ce10");

            _funcionActual = funcInfo;
            try
            {
                ParseInstruccionesBloque();
            }
            finally
            {
                _funcionActual = null;
                _ambitoActual = ambitoPrevio;
            }

            Match("ce10"); // '}'

            if (funcInfo.TipoRetorno != "NADA" && !funcInfo.TieneRetorno)
            {
                throw new ExcepcionSintactica($"Error Semántico: La función '{nombreFunc}' de tipo '{funcInfo.TipoRetorno}' debe retornar un valor mediante la instrucción 'DEVO'.");
            }

            ActualizarSimbolos();
        }

        // IN19: Sentencia de Retorno (DEVO)
        // Gramática: PR28 [EXPRESION] FDL
        private void ParseIN19()
        {
            if (_funcionActual == null)
            {
                throw new ExcepcionSintactica("Error Semántico: La instrucción 'DEVO' (return) solo puede utilizarse dentro de una función (ACTIV).");
            }

            _funcionActual.TieneRetorno = true;
            Match("PR28"); // DEVO

            if (_funcionActual.TipoRetorno == "NADA")
            {
                if (TokenActual() != "FDL")
                {
                    throw new ExcepcionSintactica($"Error Semántico: La función '{_funcionActual.Nombre}' es de tipo 'NADA' (void) y no puede devolver un valor en 'DEVO'.");
                }
                _funcionActual.Pasos.Add(new PasoFuncion { EsRetorno = true, Expresion = null });
                RegistrarTraduccion("IN19 (RETORNO VOID) -> PR28 FDL");
                Match("FDL");
            }
            else
            {
                if (TokenActual() == "FDL")
                {
                    throw new ExcepcionSintactica($"Error Semántico: La función '{_funcionActual.Nombre}' debe devolver un valor de tipo '{_funcionActual.TipoRetorno}' después de 'DEVO'.");
                }

                NodoExpresion exprRetorno = ParseExpresion();
                string tipoExpr = InferirTipo(exprRetorno);

                ValidarCompatibilidadTipos(_funcionActual.TipoRetorno, tipoExpr, $"el retorno (DEVO) de la función '{_funcionActual.Nombre}'");

                _funcionActual.Pasos.Add(new PasoFuncion { EsRetorno = true, Expresion = exprRetorno });

                string valCalculado = ResolverExpresion(exprRetorno);
                if (_funcionActual.SimboloFuncion != null)
                {
                    _funcionActual.SimboloFuncion.Valor = valCalculado;
                }

                RegistrarTraduccion("IN19 (RETORNO VALOR) -> PR28 EXPRESION FDL");
                traduccionSintactica.AppendLine("Árbol de Expresión (DEVO):\r\n" + GenerarArbolTexto(exprRetorno));
                Match("FDL");
                ActualizarSimbolos();
            }
        }

        private NodoLlamadaFuncion ParseLlamadaFuncionNodo()
        {
            int linea = LineaActual();
            string tokenFunc = TokenActual();
            Match("ID");

            Simbolo sim = ObtenerSimboloPorToken(tokenFunc);
            string nombreMostrado = sim != null ? sim.Nombre : tokenFunc;

            if (!_funcionesDeclaradas.TryGetValue(tokenFunc, out FuncionInfo funcInfo))
            {
                if (sim != null && !string.IsNullOrEmpty(sim.Tipo))
                {
                    throw new ExcepcionSintactica($"Error Semántico: El identificador '{nombreMostrado}' es una variable de tipo '{sim.Tipo}', no una función.");
                }
                throw new ExcepcionSintactica($"Error Semántico: La función '{nombreMostrado}' no ha sido declarada.");
            }

            Match("ce07"); // '('

            List<NodoExpresion> argumentos = new List<NodoExpresion>();
            if (TokenActual() != "ce08")
            {
                while (true)
                {
                    NodoExpresion arg = ParseExpresion();
                    argumentos.Add(arg);

                    if (TokenActual() == "ce12" || TokenActual() == "ce18")
                    {
                        Match(TokenActual()); // ',' o ';'
                    }
                    else
                    {
                        break;
                    }
                }
            }

            Match("ce08"); // ')'

            if (argumentos.Count != funcInfo.Parametros.Count)
            {
                throw new ExcepcionSintactica($"Error Semántico: La función '{funcInfo.Nombre}' esperaba {funcInfo.Parametros.Count} argumento(s), pero recibió {argumentos.Count}.");
            }

            for (int i = 0; i < argumentos.Count; i++)
            {
                string tipoArg = InferirTipo(argumentos[i]);
                string tipoParam = funcInfo.Parametros[i].Tipo;
                ValidarCompatibilidadTipos(tipoParam, tipoArg, $"el argumento #{i + 1} ('{funcInfo.Parametros[i].Nombre}') al llamar a '{funcInfo.Nombre}'");
            }

            return new NodoLlamadaFuncion
            {
                TokenFuncion = tokenFunc,
                NombreFuncion = funcInfo.Nombre,
                Argumentos = argumentos,
                Linea = linea
            };
        }

        private void ParseLlamadaFuncionInstruccion()
        {
            NodoLlamadaFuncion llamada = ParseLlamadaFuncionNodo();
            RegistrarTraduccion($"IN20 (LLAMADA FUNCION) -> ID({llamada.NombreFuncion}) ce07 ARGS({llamada.Argumentos.Count}) ce08 FDL");
            Match("FDL");

            if (_funcionActual != null)
            {
                _funcionActual.Pasos.Add(new PasoFuncion { EsLlamadaVoid = true, Expresion = llamada });
            }
            else
            {
                EjecutarFuncion(llamada);
                ActualizarSimbolos();
            }
        }

        private string EjecutarFuncion(NodoLlamadaFuncion llamada)
        {
            if (llamada == null || !_funcionesDeclaradas.TryGetValue(llamada.TokenFuncion, out FuncionInfo funcInfo))
                return "";

            // 1. Evaluar argumentos en el contexto actual antes de ligarlos a los parámetros
            List<string> valoresArgs = new List<string>();
            for (int i = 0; i < llamada.Argumentos.Count; i++)
            {
                valoresArgs.Add(ResolverExpresion(llamada.Argumentos[i]));
            }

            // 2. Asignar los valores evaluados a los símbolos de los parámetros en la Tabla de Símbolos
            for (int i = 0; i < funcInfo.Parametros.Count && i < valoresArgs.Count; i++)
            {
                if (funcInfo.Parametros[i].SimboloRef != null)
                {
                    funcInfo.Parametros[i].SimboloRef.Valor = valoresArgs[i];
                    funcInfo.Parametros[i].SimboloRef.Inicializada = true;
                }
            }

            // 3. Ejecutar los pasos del cuerpo de la función
            string valorRetorno = funcInfo.TipoRetorno == "NADA" ? "NADA" : ValorPorDefectoSegunTipo(funcInfo.TipoRetorno);
            foreach (var paso in funcInfo.Pasos)
            {
                if (paso.EsRetorno)
                {
                    if (paso.Expresion != null)
                    {
                        valorRetorno = ResolverExpresion(paso.Expresion);
                    }
                    break;
                }
                else if (paso.EsLlamadaVoid && paso.Expresion is NodoLlamadaFuncion subLlamada)
                {
                    EjecutarFuncion(subLlamada);
                }
                else if (paso.SimboloDestino != null && paso.Expresion != null)
                {
                    paso.SimboloDestino.Valor = ResolverExpresion(paso.Expresion);
                    paso.SimboloDestino.Inicializada = true;
                }
            }

            if (funcInfo.SimboloFuncion != null)
            {
                funcInfo.SimboloFuncion.Valor = valorRetorno;
            }

            return valorRetorno;
        }

        private Simbolo ObtenerSimboloPorToken(string token)
        {
            if (token != null && token.StartsWith("IDENT"))
            {
                if (int.TryParse(token.Substring(5), out int num))
                {
                    return listaSimbolos.FirstOrDefault(s => s.Num == num);
                }
            }
            return null;
        }

        private string ResolverExpresion(NodoExpresion nodo)
        {
            if (nodo is NodoLlamadaFuncion llamada)
            {
                return EjecutarFuncion(llamada);
            }
            else if (nodo is NodoValor valor)
            {
                if (valor.TipoToken == "CNU" || valor.TipoToken == "CN" || valor.TipoToken == "CAD" || valor.TipoToken == "CAR" || valor.TipoToken.StartsWith("cad") || valor.TipoToken.StartsWith("car"))
                {
                    return !string.IsNullOrEmpty(valor.Lexema) ? valor.Lexema : "";
                }
                if (valor.TipoToken == "PR16") return "LEG";
                if (valor.TipoToken == "PR17") return "MENT";
                
                if (valor.TipoToken.StartsWith("IDENT") || valor.TipoToken == "ID")
                {
                    Simbolo sim = ObtenerSimboloPorToken(valor.TipoToken);
                    if (sim != null && sim.Inicializada)
                        return sim.Valor ?? "";
                    return "";
                }
                return !string.IsNullOrEmpty(valor.Lexema) ? valor.Lexema : "";
            }
            else if (nodo is NodoOperacion op)
            {
                string valIzq = ResolverExpresion(op.Izquierdo);
                string valDer = ResolverExpresion(op.Derecho);

                // Operadores lógicos booleanos (TMB / OLO)
                if (op.Operador == "OL1" || op.Operador == "PR20")
                {
                    return (valIzq == "LEG" && valDer == "LEG") ? "LEG" : "MENT";
                }
                if (op.Operador == "OL3" || op.Operador == "PR21")
                {
                    return (valIzq == "LEG" || valDer == "LEG") ? "LEG" : "MENT";
                }

                // Concatenación de cadenas y caracteres
                if (op.Operador == "OA1" && (InferirTipo(op.Izquierdo) == "CAD" || InferirTipo(op.Derecho) == "CAD" || InferirTipo(op.Izquierdo) == "CAR" || InferirTipo(op.Derecho) == "CAR"))
                {
                    valIzq = valIzq.Trim('\'', '"');
                    valDer = valDer.Trim('\'', '"');
                    return "\"" + valIzq + valDer + "\"";
                }

                // Aritmética y Relacional
                if (double.TryParse(valIzq, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double numIzq) &&
                    double.TryParse(valDer, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double numDer))
                {
                    switch (op.Operador)
                    {
                        case "OA1": return (numIzq + numDer).ToString(System.Globalization.CultureInfo.InvariantCulture);
                        case "OA2": return (numIzq - numDer).ToString(System.Globalization.CultureInfo.InvariantCulture);
                        case "OA3": return (numIzq * numDer).ToString(System.Globalization.CultureInfo.InvariantCulture);
                        case "OA4": return numDer != 0 ? (numIzq / numDer).ToString(System.Globalization.CultureInfo.InvariantCulture) : "ErrorDiv0";
                        case "OA5": return Math.Pow(numIzq, numDer).ToString(System.Globalization.CultureInfo.InvariantCulture);
                        case "OR1": return numIzq > numDer ? "LEG" : "MENT";
                        case "OR2": return numIzq >= numDer ? "LEG" : "MENT";
                        case "OR3": return numIzq < numDer ? "LEG" : "MENT";
                        case "OR4": return numIzq <= numDer ? "LEG" : "MENT";
                        case "OR5": return numIzq != numDer ? "LEG" : "MENT";
                        case "OR6": return numIzq == numDer ? "LEG" : "MENT";
                        case "OPR": return "LEG";
                    }
                }
                else
                {
                    if (op.Operador == "OR6") return valIzq == valDer ? "LEG" : "MENT";
                    if (op.Operador == "OR5") return valIzq != valDer ? "LEG" : "MENT";
                }
                
                return "Calculado"; 
            }
            else if (nodo is NodoUnario un)
            {
                if (un.Operador == "OL2")
                {
                    string val = ResolverExpresion(un.Operando);
                    if (val == "LEG") return "MENT";
                    if (val == "MENT") return "LEG";
                    return "Negado";
                }
                if (un.Operador == "OA2")
                {
                     string val = ResolverExpresion(un.Operando);
                     if (double.TryParse(val, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double num))
                         return (-num).ToString(System.Globalization.CultureInfo.InvariantCulture);
                }
                return ResolverExpresion(un.Operando);
            }
            return "Resultado";
        }

        private string GenerarArbolTexto(NodoExpresion nodo, string prefijo = "", bool esUltimo = true)
        {
            if (nodo == null) return "";

            string resultado = "";
            string marcador = esUltimo ? "└── " : "├── ";

            if (nodo is NodoLlamadaFuncion llamada)
            {
                resultado += prefijo + marcador + llamada.NombreFuncion + "()\r\n";
                string nuevoPrefijo = prefijo + (esUltimo ? "    " : "│   ");
                for (int i = 0; i < llamada.Argumentos.Count; i++)
                {
                    bool ultimoArg = (i == llamada.Argumentos.Count - 1);
                    resultado += GenerarArbolTexto(llamada.Argumentos[i], nuevoPrefijo, ultimoArg);
                }
            }
            else if (nodo is NodoValor valor)
            {
                string texto = valor.TipoToken;
                if (texto.StartsWith("IDENT"))
                {
                    var sim = ObtenerSimboloPorToken(texto);
                    texto = sim != null ? sim.Nombre : texto;
                }
                else if (texto == "PR16") texto = "LEG";
                else if (texto == "PR17") texto = "MENT";
                else if (!string.IsNullOrEmpty(valor.Lexema)) texto = valor.Lexema;

                resultado += prefijo + marcador + texto + "\r\n";
            }
            else if (nodo is NodoOperacion op)
            {
                string txtOp = op.Operador;
                if (txtOp == "OA1") txtOp = "+";
                else if (txtOp == "OA2") txtOp = "-";
                else if (txtOp == "OA3") txtOp = "*";
                else if (txtOp == "OA4") txtOp = "/";
                else if (txtOp == "OA5") txtOp = "^";
                else if (txtOp == "OR1") txtOp = ">";
                else if (txtOp == "OR2") txtOp = ">=";
                else if (txtOp == "OR3") txtOp = "<";
                else if (txtOp == "OR4") txtOp = "<=";
                else if (txtOp == "OR5") txtOp = "><";
                else if (txtOp == "OR6") txtOp = "==";
                else if (txtOp == "OL1" || txtOp == "PR20") txtOp = "TMB";
                else if (txtOp == "OL3" || txtOp == "PR21") txtOp = "OLO";

                resultado += prefijo + marcador + txtOp + "\r\n";
                string nuevoPrefijo = prefijo + (esUltimo ? "    " : "│   ");
                resultado += GenerarArbolTexto(op.Izquierdo, nuevoPrefijo, false);
                resultado += GenerarArbolTexto(op.Derecho, nuevoPrefijo, true);
            }
            else if (nodo is NodoUnario un)
            {
                string txtUn = un.Operador;
                if (txtUn == "OL2") txtUn = "NAH";
                resultado += prefijo + marcador + txtUn + "\r\n";
                string nuevoPrefijo = prefijo + (esUltimo ? "    " : "│   ");
                resultado += GenerarArbolTexto(un.Operando, nuevoPrefijo, true);
            }

            return resultado;
        }

        private string InferirTipo(NodoExpresion nodo)
        {
            if (nodo is NodoLlamadaFuncion llamada)
            {
                if (_funcionesDeclaradas.TryGetValue(llamada.TokenFuncion, out FuncionInfo funcInfo))
                {
                    if (funcInfo.TipoRetorno == "NADA")
                    {
                        throw new ExcepcionSintactica($"Error Semántico: La función '{funcInfo.Nombre}' es de tipo 'NADA' (void) y no devuelve ningún valor para ser usado en una expresión.");
                    }
                    return funcInfo.TipoRetorno;
                }
                throw new ExcepcionSintactica($"Error Semántico: La función '{llamada.NombreFuncion}' no ha sido declarada.");
            }
            else if (nodo is NodoValor valor)
            {
                if (valor.TipoToken == "CNU" || valor.TipoToken == "CN") {
                    if (!string.IsNullOrEmpty(valor.Lexema) && valor.Lexema.Contains(".")) return "FLOT";
                    return "COMP";
                }
                if (valor.TipoToken == "CAD" || valor.TipoToken.StartsWith("cad")) return "CAD";
                if (valor.TipoToken == "CAR" || valor.TipoToken.StartsWith("car")) return "CAR";
                if (valor.TipoToken == "PR16" || valor.TipoToken == "PR17") return "LOGI";
                
                if (valor.TipoToken.StartsWith("IDENT") || valor.TipoToken == "ID")
                {
                    if (_funcionesDeclaradas.TryGetValue(valor.TipoToken, out FuncionInfo func))
                    {
                        throw new ExcepcionSintactica($"Error Semántico: '{func.Nombre}' es una función y debe invocarse utilizando paréntesis '()'.");
                    }

                    Simbolo sim = ObtenerSimboloPorToken(valor.TipoToken);
                    if (sim != null && !string.IsNullOrEmpty(sim.Tipo)) {
                        if (!sim.Inicializada) {
                            throw new ExcepcionSintactica($"Error Semántico: La variable '{sim.Nombre}' se usa sin haber sido inicializada.");
                        }
                        return sim.Tipo == "BOOL" ? "LOGI" : sim.Tipo;
                    }
                    throw new ExcepcionSintactica($"Error Semántico: La variable '{sim?.Nombre ?? valor.TipoToken}' no ha sido declarada.");
                }
            }
            else if (nodo is NodoOperacion op)
            {
                string tipoIzq = InferirTipo(op.Izquierdo);
                string tipoDer = InferirTipo(op.Derecho);

                // Operadores lógicos booleanos (TMB / OLO)
                if (op.Operador == "OPL" || op.Operador.StartsWith("OL") || op.Operador == "PR20" || op.Operador == "PR21")
                {
                    if ((tipoIzq != "LOGI" && tipoIzq != "BOOL") || (tipoDer != "LOGI" && tipoDer != "BOOL"))
                    {
                        throw new ExcepcionSintactica($"Error Semántico: El operador lógico '{op.Operador}' requiere operandos booleanos (LOGI), pero se recibieron '{tipoIzq}' y '{tipoDer}'.");
                    }
                    return "LOGI";
                }

                // Operadores relacionales de orden (>, >=, <, <=)
                if (op.Operador == "OR1" || op.Operador == "OR2" || op.Operador == "OR3" || op.Operador == "OR4")
                {
                    if (tipoIzq == "LOGI" || tipoIzq == "BOOL" || tipoDer == "LOGI" || tipoDer == "BOOL")
                    {
                        throw new ExcepcionSintactica($"Error Semántico: No se puede aplicar el operador relacional de orden '{op.Operador}' a valores booleanos (LOGI).");
                    }
                    return "LOGI";
                }

                // Operadores relacionales de igualdad/desigualdad (==, ><)
                if (op.Operador == "OPR" || op.Operador == "OR5" || op.Operador == "OR6")
                {
                    bool izqLogi = (tipoIzq == "LOGI" || tipoIzq == "BOOL");
                    bool derLogi = (tipoDer == "LOGI" || tipoDer == "BOOL");
                    if (izqLogi != derLogi)
                    {
                        throw new ExcepcionSintactica($"Error Semántico: No se puede comparar un valor booleano (LOGI) con un valor de tipo '{(izqLogi ? tipoDer : tipoIzq)}'.");
                    }
                    return "LOGI";
                }

                // Rechazar operaciones aritméticas sobre booleanos (LOGI)
                if (tipoIzq == "LOGI" || tipoIzq == "BOOL" || tipoDer == "LOGI" || tipoDer == "BOOL")
                {
                    throw new ExcepcionSintactica($"Error Semántico: No se pueden realizar operaciones aritméticas ('{op.Operador}') con valores booleanos (LOGI).");
                }

                // Concatenación de cadenas y caracteres
                if (tipoIzq == "CAD" || tipoDer == "CAD" || tipoIzq == "CAR" || tipoDer == "CAR")
                {
                    if (op.Operador != "OA1")
                    {
                        throw new ExcepcionSintactica($"Error Semántico: No se puede aplicar el operador '{op.Operador}' a los tipos '{tipoIzq}' y '{tipoDer}'. Solo se permite suma (+) para cadenas/caracteres.");
                    }
                    return "CAD";
                }

                if (tipoIzq == "FLOT" || tipoDer == "FLOT") return "FLOT";
                if (tipoIzq == "COMP" && tipoDer == "COMP") return "COMP";
                
                return "COMP";
            }
            else if (nodo is NodoUnario un)
            {
                string tipoOp = InferirTipo(un.Operando);
                if (un.Operador == "OL2")
                {
                    if (tipoOp != "LOGI" && tipoOp != "BOOL")
                    {
                        throw new ExcepcionSintactica($"Error Semántico: El operador de negación lógica 'NAH' requiere una expresión booleana (LOGI), pero se recibió '{tipoOp}'.");
                    }
                    return "LOGI";
                }
                return tipoOp;
            }
            return "DESC";
        }

        // ParseAsignación con Arbol de expresiones y Semántica
        private void ParseAsignacion()
        {
            RegistrarTraduccion("ASIGNACION -> ID OPA EXPRESION FDL");
            string tokenVar = TokenActual();
            Match("ID");

            if (_funcionesDeclaradas.TryGetValue(tokenVar, out FuncionInfo funcErr))
            {
                throw new ExcepcionSintactica($"Error Semántico: '{funcErr.Nombre}' es una función y no se le puede asignar un valor como si fuera una variable.");
            }
            
            if (TokenActual() == "OPA" || TokenActual() == "opa")
            {
                Match(TokenActual());
            }
            else
            {
                throw new ExcepcionSintactica("Se esperaba el operador de asignación '=' o llamada a función '()'.");
            }

            NodoExpresion expr = ParseExpresion();

            Simbolo sim = ObtenerSimboloPorToken(tokenVar);
            if (sim != null)
            {
                if (string.IsNullOrEmpty(sim.Tipo))
                {
                    throw new ExcepcionSintactica($"Error Semántico: La variable '{sim.Nombre}' no ha sido declarada.");
                }

                string tipoExpr = InferirTipo(expr);
                
                if (sim.Tipo == "COMP" && tipoExpr != "COMP" && tipoExpr != "DESC")
                    throw new ExcepcionSintactica($"Error Semántico: No se puede asignar '{tipoExpr}' a la variable entera '{sim.Nombre}'.");
                else if (sim.Tipo == "FLOT" && (tipoExpr == "CAD" || tipoExpr == "CAR" || tipoExpr == "LOGI" || tipoExpr == "BOOL" || tipoExpr == "NADA"))
                    throw new ExcepcionSintactica($"Error Semántico: No se puede asignar '{tipoExpr}' a la variable flotante '{sim.Nombre}'.");
                else if (sim.Tipo == "CAR" && tipoExpr != "CAR")
                    throw new ExcepcionSintactica($"Error Semántico: No se puede asignar '{tipoExpr}' a la variable de caracter '{sim.Nombre}'.");
                else if (sim.Tipo == "CAD" && tipoExpr != "CAD")
                    throw new ExcepcionSintactica($"Error Semántico: No se puede asignar '{tipoExpr}' a la variable de texto '{sim.Nombre}'.");
                else if ((sim.Tipo == "LOGI" || sim.Tipo == "BOOL") && tipoExpr != "LOGI" && tipoExpr != "BOOL")
                    throw new ExcepcionSintactica($"Error Semántico: No se puede asignar '{tipoExpr}' a la variable booleana (LOGI) '{sim.Nombre}'.");
                
                if (_funcionActual != null)
                {
                    _funcionActual.Pasos.Add(new PasoFuncion { SimboloDestino = sim, Expresion = expr, EsRetorno = false });
                    if (sim.Ambito != "Global")
                    {
                        sim.Valor = ResolverExpresion(expr);
                    }
                }
                else
                {
                    sim.Valor = ResolverExpresion(expr);
                }
                sim.Inicializada = true;
                
                RegistrarTraduccion("ASIGNACION -> ID OPA EXPRESION");
                traduccionSintactica.AppendLine("Árbol de Expresión:\r\n" + GenerarArbolTexto(expr));
            }

            Match("FDL");
            ActualizarSimbolos();
        }

        // --- EVALUADORES DE EXPRESIONES (OPAR y CONDIC) ---
        private void ParseARG1()
        { // ID | CNU | CAD | OPAR | PR14 | PR15
            string t = TokenActual();
            if (t == "CAD" || t == "PR14" || t == "PR15") Match(t);
            else ParseOPAR(); // OPAR resuelve ID o CNU
        }

        private void ParseARG2()
        { // DIG | ID | OPAR
            ParseOPAR(); // OPAR resuelve ID o Número entero
        }

        private void ParseARG3()
        { // CNU | ID | OPAR
            ParseOPAR(); // OPAR resuelve ID o Número flotante
        }

        private void ParseARG4()
        { // ID | CNU
            string t = TokenActual();
            if (t.StartsWith("IDENT")) Match("ID");
            else if (t == "CNU" || t == "CN") Match(t);
            else throw new Exception($"ARG4 inválido: {t}");
        }

        private void ParseARG5()
        { // PR04 ID OPA ARG2 (Utilizado en ciclo PARA)
            Match("PR04"); Match("ID"); Match("opa"); ParseARG2();
        }

        private void ParseARG6()
        { // ID
            Match("ID");
        }

        private void ParseARG7()
        { // ID | CNU | CAD | CAR
            string t = TokenActual();
            if (t.StartsWith("IDENT")) Match("ID");
            else if (t == "CNU" || t == "CN" || t == "CAD" || t == "CAR") Match(t);
            else throw new Exception($"ARG7 inválido: {t}");
        }

        private void ParseARG8()
        { // PR16 | PR17 (Verdadero o Falso)
            string t = TokenActual();
            if (t == "PR16" || t == "PR17") Match(t);
            else throw new Exception($"Se esperaba LEG o MENT, se encontró {t}");
        }

        private void ParseARG9()
        { // CAD
            Match("CAD");
        }

        private void ParseARG10()
        { // CAR (o su equivalente léxico)
            string t = TokenActual();
            if (t == "CAR" || t == "CAD") Match(t);
            else throw new Exception($"ARG10 inválido: {t}");
        }

        private void ParseARG11()
        { // IDBOOL | PR16 | PR17 | OPREL | OPLOG
            ParseCONDIC();
        }

        private void ParseARG12()
        { // CNU | CAD | CAR | PR16 | PR17
            string t = TokenActual();
            if (t == "CNU" || t == "CN" || t == "CAD" || t == "CAR" || t == "PR16" || t == "PR17") Match(t);
            else throw new Exception($"ARG12 inválido en CASO: {t}");
        }

        private void ParseARG13()
        { // PR24 ARG12 ce11 INSTR PR10 del ARG13 | épsilon
            if (TokenActual() == "PR24")
            {
                Match("PR24"); ParseARG12(); Match("ce11");
                ParseInstruccionesBloque(); // INSTR
                Match("PR10"); Match("FDL");

                ParseARG13();
            }
        }

        // ParseExpresion con Arbol de Expresiones
        private NodoExpresion ParseExpresion()
        {
            string t = TokenActual();

            if (t == "CAD" || t.StartsWith("cad") || t == "CAR" || t.StartsWith("car") ||
                t == "PR16" || t == "PR17" || t == "OL2" || t == "CNU" || t == "CN" ||
                t == "ce07" || t.StartsWith("IDENT") || t == "ID")
            {
                return ParseCONDIC();
            }
            else
            {
                throw new ExcepcionSintactica($"Valor o expresión inválida. No se reconoce: '{t}'");
            }
        }

        // Operaciones con Arbol de Expresiones
        private NodoExpresion ParseSumaResta()
        {
            // Mayor prioridad
            NodoExpresion nodoIzquierdo = ParseMultiplicacionDivision();
            // Le sigue una suma o resta
            while (TokenActual() == "OA1" || TokenActual() == "OA2") 
            {
                string operador = TokenActual();
                Match(operador);

                NodoExpresion nodoDerecho = ParseMultiplicacionDivision();
                                                                          
                nodoIzquierdo = new NodoOperacion
                {
                    Izquierdo = nodoIzquierdo,
                    Operador = operador,
                    Derecho = nodoDerecho
                };
            }

            return nodoIzquierdo;
        }

        private NodoExpresion ParseMultiplicacionDivision()
        {
            // Máxima prioridad
            NodoExpresion nodoIzquierdo = ParseFactor();

            // perador de multiplicación, división o potencia
            while (TokenActual() == "OA3" || TokenActual() == "OA4" || TokenActual() == "OA5")
            {
                string operador = TokenActual();
                Match(operador);

                NodoExpresion nodoDerecho = ParseFactor();

                nodoIzquierdo = new NodoOperacion
                {
                    Izquierdo = nodoIzquierdo,
                    Operador = operador,
                    Derecho = nodoDerecho
                };
            }

            return nodoIzquierdo;
        }

        private NodoExpresion ParseFactor()
        {
            string t = TokenActual();

            if (t == "OL2")
            {
                Match("OL2");
                NodoExpresion operando = ParseFactor();
                return new NodoUnario { Operador = "OL2", Operando = operando };
            }

            // Si es una llamada a función dentro de una expresión: @func ( ... )
            if ((t.StartsWith("IDENT") || t == "ID") && TokenSiguiente() == "ce07")
            {
                return ParseLlamadaFuncionNodo();
            }

            // Si es un número, variable, cadena, caracter o booleano, es una Hoja del árbol
            if (t == "CNU" || t == "CN" || t.StartsWith("IDENT") || t == "ID" || t == "CAD" || t == "CAR" || t == "PR16" || t == "PR17")
            {
                string tokenEsperado = t.StartsWith("IDENT") ? "ID" : t;

                var ts = punteroSintactico < tokensSintacticosObj.Count ? tokensSintacticosObj[punteroSintactico] : null;
                int numLinea = ts != null ? ts.Linea : 1;
                string lexema = ts != null ? ts.Lexema : null;
                NodoValor hoja = new NodoValor { TipoToken = t, Linea = numLinea, Lexema = lexema }; // Guardamos el token exacto y su línea y lexema

                Match(tokenEsperado);
                return hoja;
            }
            // ce07 es '(', ce08 es ')'
            else if (t == "ce07")
            {
                Match("ce07");
                NodoExpresion nodoInterior = ParseCONDIC(); // Se regresa al inicio de la jerarquía para soportar condiciones dentro de parentesis
                Match("ce08");

                return nodoInterior; // Se retorna el árbol que se formó dentro de los paréntesis
            }
            else
            {
                throw new ExcepcionSintactica($"Se esperaba un número, variable, llamada a función o '(', pero se encontró '{t}'");
            }
        }

        private void ParseValorCadena()
        {
            Match(TokenActual()); // Consume la constante de cadena (CDE)

            if (TokenActual() == "OA1") // Ajusta a tu token de suma
            {
                Match(TokenActual());
                ParseValorCadena(); // Recursividad para seguir concatenando
            }
        }

        private void ParseINCRE()
        { // ID OPA OPAR
            Match("ID"); Match("opa"); ParseOPAR();
        }

        // PUENTE DE COMPATIBILIDAD
        private NodoExpresion ParseOPAR()
        {
            return ParseSumaResta();
        }

        private void ParseValorAritmetico()
        {
            if (TokenActual().StartsWith("IDENT")) Match("ID");
            else if (TokenActual() == "CNU" || TokenActual() == "CN") Match(TokenActual());
            else throw new Exception($"Se esperaba ID o Número, se encontró '{TokenActual()}'");
        }

        // PARSECONDIC ANTES DE ARBOL DE EXPRESION
        /*
        private void ParseCONDIC()
        {
            ParseValorCondicion();
            while (TokenActual() == "OPR" || TokenActual() == "OPL" || TokenActual().StartsWith("OR") || TokenActual().StartsWith("OL"))
            {
                Match(TokenActual());
                ParseValorCondicion();
            }
        }*/
        // Nivel Relacional (>, >=, <, <=, ><, ==) y negación lógica unaria NAH (OL2) sobre expresiones relacionales
        private NodoExpresion ParseRelacional()
        {
            if (TokenActual() == "OL2")
            {
                Match("OL2");
                NodoExpresion operando = ParseRelacional();
                return new NodoUnario { Operador = "OL2", Operando = operando };
            }

            NodoExpresion nodoIzquierdo = ParseSumaResta();

            while (TokenActual() == "OPR" || TokenActual().StartsWith("OR"))
            {
                string operador = TokenActual();
                Match(operador);

                NodoExpresion nodoDerecho = ParseSumaResta();

                nodoIzquierdo = new NodoOperacion
                {
                    Izquierdo = nodoIzquierdo,
                    Operador = operador,
                    Derecho = nodoDerecho
                };
            }

            return nodoIzquierdo;
        }

        private NodoExpresion ParseCondicion()
        {
            return ParseCONDIC();
        }

        // Nivel Lógico Binario (TMB / OL1, OLO / OL3): menor prioridad que los operadores relacionales
        private NodoExpresion ParseCONDIC()
        {
            NodoExpresion nodoIzquierdo = ParseRelacional();
            while (TokenActual() == "OPL" || TokenActual() == "OL1" || TokenActual() == "OL3" || TokenActual() == "PR20" || TokenActual() == "PR21")
            {
                string operador = TokenActual();
                Match(operador);
                NodoExpresion nodoDerecho = ParseRelacional();
                nodoIzquierdo = new NodoOperacion
                {
                    Izquierdo = nodoIzquierdo,
                    Operador = operador,
                    Derecho = nodoDerecho
                };
            }
            return nodoIzquierdo;
        }
        private void ParseValorCondicion()
        {
            string t = TokenActual();
            if (t.StartsWith("IDENT")) Match("ID");
            else if (t == "CNU" || t == "CN" || t == "CAD" || t == "PR16" || t == "PR17") Match(t);
            else if (t == "OL2") ParseIN14();
            else throw new Exception($"Valor de condición no válido: {t}");
        }

        #endregion

        private bool EsLineaDeControlOBloqueSinFDL(string lineaLimpia, string lineaLista, string[] lineasCodigo, int numLinea)
        {
            if (lineaLimpia == "INI" || lineaLimpia == "INIC" || lineaLimpia == "FIN" ||
                lineaLimpia == "SINO" || lineaLimpia == "VE" ||
                lineaLista.EndsWith("{") || lineaLista.EndsWith("}") || lineaLista.EndsWith(":"))
            {
                return true;
            }

            // Revisar si la siguiente línea útil (no vacía y sin comentarios) inicia con '{'
            bool siguienteIniciaConLlave = false;
            for (int k = numLinea + 1; k < lineasCodigo.Length; k++)
            {
                string sig = lineasCodigo[k];
                int idxCom = sig.IndexOf('#');
                if (idxCom >= 0) sig = sig.Substring(0, idxCom);
                sig = sig.Trim();
                if (string.IsNullOrEmpty(sig)) continue;
                if (sig.StartsWith("{")) siguienteIniciaConLlave = true;
                break;
            }

            // Si es un encabezado de bloque (SI, CICLO, MTS, NINT, ACTIV, SINO, VE) cuya llave '{' está en la siguiente línea
            if (siguienteIniciaConLlave)
            {
                return true;
            }

            if ((lineaLimpia.StartsWith("SI ") || lineaLimpia.StartsWith("SI(") ||
                 lineaLimpia.StartsWith("CICLO ") || lineaLimpia.StartsWith("CICLO(") ||
                 lineaLimpia.StartsWith("NINT ") || lineaLimpia.StartsWith("NINT(") ||
                 lineaLimpia.StartsWith("ACTIV ")) && lineaLimpia.EndsWith(")"))
            {
                return true;
            }

            return false;
        }

        private void btnLexico_Click(object sender, EventArgs e)
        {
            ActualizarErrores();
            ActualizarSimbolos();
            try
            {
                listaErrores.Clear();
                listaSimbolos.Clear();
                if (string.IsNullOrEmpty(rtxtCodigo.Text))
                    throw new Exception("No hay código");

                string[] lineasCodigo = rtxtCodigo.Lines;
                contadorSimbolos = 1;
                int estadoActual = 1;
                char car;
                string strCar = "";
                string celdaActual = "";
                List<string> filasDeTokens = new List<string>();
                string tokens = "";
                bool cadAbierta = false;
                bool comentario = false, tokenFDLSeguidoCar = false;
                int j = 0;
                contE = 0;
                string val = "";
                string  valCadena = "";
                for (int numLinea = 0; numLinea < lineasCodigo.Length; numLinea++)
                {
                    string lineaCodActual = lineasCodigo[numLinea];
                    string tokensDeLinea = "";
                    string lineaLista = lineaCodActual.TrimEnd();
                    string tokenFDL = "";

                    bool enComillas = false;
                    int indiceComentario = -1;
                    for (int i = 0; i < lineaCodActual.Length; i++)
                    {
                        if (lineaCodActual[i] == '"') enComillas = !enComillas;
                        else if (lineaCodActual[i] == '#' && !enComillas)
                        {
                            indiceComentario = i;
                            break;
                        }
                    }

                    bool tieneComentario = false;
                    if (indiceComentario >= 0)
                    {
                        lineaCodActual = lineaCodActual.Substring(0, indiceComentario);
                        tieneComentario = true; // Guardamos bandera para imprimir COM después
                    }

                    lineaLista = lineaCodActual.TrimEnd();
                    string lineaLimpia = lineaLista.Trim();
                     tokenFDL = "";

                    // Si la línea era solo un comentario, ahora estará vacía. La saltamos.
                    if (string.IsNullOrEmpty(lineaLimpia))
                    {
                        if (tieneComentario)
                        {
                            filasDeTokens.Add("COM"); // Imprimimos el token COM solitario
                        }
                        else
                        {
                            filasDeTokens.Add("");
                        }
                        continue;
                    }

                    // Validar si la línea contiene palabras de control o encabezado de bloque cuya llave '{' está en la misma línea o en la siguiente
                    if (EsLineaDeControlOBloqueSinFDL(lineaLimpia, lineaLista, lineasCodigo, numLinea))
                    {
                        tokenFDL = "";
                    }
                    else if (!lineaLista.EndsWith("~"))
                    {
                        tokenFDL = "ERRFDL ";
                        contE++;
                        RegistrarError(numLinea + 1, "Falta el símbolo delimitador '~' al final");
                    }
                    else
                    {
                        tokenFDL = "FDL ";
                    }
                    lineaCodActual = lineaLista+" ";
                    cadAbierta = false;
                    comentario = false;

                    for (int numCaracter = 0; numCaracter < lineaCodActual.Length; numCaracter++)
                    {
                        if (lineaCodActual[numCaracter] == '~' && numCaracter < lineaCodActual.Length - 2)
                        {
                            if (numCaracter > 0 && lineaCodActual[numCaracter - 1] != ' ')
                            {
                                tokenFDLSeguidoCar = true;

                            }
                            else
                            {
                                tokenFDLSeguidoCar = false;
                                tokensDeLinea += "FDL ";
                            }
                            numCaracter++;
                        }
                        else if (lineaCodActual[numCaracter] == '~' && lineaCodActual.Length-2 == numCaracter)
                        {
                            tokenFDL = "FDL ";
                            numCaracter++;
                        }
                        car = lineaCodActual[numCaracter];
                        if (estadoActual == 1 && (car == ' ' || car == '\t' || car == '\r' || car == '\n'))
                        {
                            continue; 
                        }
                        if (estadoActual == 1 && (car == '(' || car == ')' || car == '{' || car == '}' || car == ':' || car == ';' || car == ','))
                        {
                            string tokenEspecial = "";
                            if (car == '(') tokenEspecial = "ce07";
                            else if (car == ')') tokenEspecial = "ce08";
                            else if (car == '{') tokenEspecial = "ce09";
                            else if (car == '}') tokenEspecial = "ce10";
                            else if (car == ':') tokenEspecial = "ce11";
                            else if (car == ',') tokenEspecial = "ce12";
                            else if (car == ';') tokenEspecial = "ce18";

                            tokensDeLinea += tokenEspecial + " ";
                            tokens += tokenEspecial + " ";
                            continue;
                        }
                        bool delimitadorPegado = (!cadAbierta && !comentario && estadoActual != 1 && estadoActual != 139 && estadoActual != 140 &&
                                                  (car == '(' || car == ')' || car == '{' || car == '}' || car == ':' || car == ';' || car == ','));

                        if (car == '"' && !comentario)
                        {
                            cadAbierta = !cadAbierta;
                        }else if(car == '#')
                        {
                            comentario = true;
                        }
                        if ((!char.IsWhiteSpace(car) || cadAbierta) && !delimitadorPegado)
                        {
                            valCadena += car;
                        }


                        if (numCaracter == lineaCodActual.Length - 1)
                        {
                            strCar = "FDC";
                        }
                        else if (((car == ' ' || car == '\t') && !cadAbierta && !comentario) || delimitadorPegado)
                        {
                            strCar = "FDC";
                        }
                        else if ((car == ' ' || car == '\t') && (cadAbierta || comentario))
                        {
                            
                            continue;
                        }
                        else
                        {
                            if (char.IsLetter(car))
                            {
                                strCar = car.ToString();
                                if (char.IsLower(car)) { strCar = car + "1"; }
                            }
                            else if (char.IsDigit(car))
                            {
                                strCar = "_" + car;
                            }
                            else
                            {
                                strCar = "c" + (int)car;
                            }
                        }
                        if (!matrizTransicion[estadoActual].ContainsKey(strCar))
                        {
                            throw new Exception("Símbolo fuera de la matriz de transición");
                        }
                        celdaActual = matrizTransicion[estadoActual][strCar];
                        if(celdaActual != "ERROR" && celdaActual != "ACEPTA")
                        {
                            if (matrizTransicion[int.Parse(celdaActual)]["FDC"] == "ERROR")
                            {
                                string token = matrizTransicion[int.Parse(celdaActual)]["CAT"];
                                tokensDeLinea += "[ERROR:" + token + "] " ;
                                tokens += "[ERROR:" + token + "] ";
                                RegistrarError(numLinea + 1, token);
                                contE++;
                                valCadena = "";
                                estadoActual = 1;
                                if (delimitadorPegado) numCaracter--;
                                //contadorSimbolos--;

                            }
                            else if (matrizTransicion[int.Parse(celdaActual)]["FDC"] == "ACEPTA")
                            {
                                if (matrizTransicion[int.Parse(celdaActual)]["CAT"] == "PR24")
                                {

                                }
                                if (matrizTransicion[int.Parse(celdaActual)]["CAT"] == "IDVAL")
                                {
                                    RegistrarSimbolo(contadorSimbolos++, valCadena);
                                    Simbolo simboloEncontrado = listaSimbolos.FirstOrDefault(s => s.Nombre == valCadena);
                                    
                                    if (simboloEncontrado != null)
                                    {
                                        string idPersonalizado = "IDENT" + simboloEncontrado.Num;
                                        tokensDeLinea += idPersonalizado + " ";
                                        tokens += idPersonalizado + " ";
                                    }
                                }
                                else
                                {
                                    tokensDeLinea += matrizTransicion[int.Parse(celdaActual)]["CAT"] + " ";
                                    tokens += matrizTransicion[int.Parse(celdaActual)]["CAT"] + " ";
                                }
                                estadoActual = 1;
                                val = matrizTransicion[int.Parse(celdaActual)]["CAT"] + " ";
                                valCadena = "";

                                if (strCar != "FDC" || delimitadorPegado)
                                {
                                    numCaracter--;
                                }
                            }
                            else
                            {
                                estadoActual = int.Parse(celdaActual);
                            }
                            if (tokenFDLSeguidoCar)
                            {
                                tokensDeLinea += "FDL ";
                                tokenFDLSeguidoCar = false;
                            }
                        }
                        
                    }
                    if (cadAbierta)
                    {
                        tokensDeLinea += "[ERROR:ECADINV] ";
                        tokens += "[ERROR:ECADINV] ";
                        RegistrarError(numLinea + 1, "ECADINV");
                        contE++;
                        cadAbierta = false;
                        estadoActual = 1;
                        valCadena = "";
                    }
                    tokens.TrimEnd(' ');
                    tokens += "\n";
                    tokensDeLinea += tokenFDL;
                    if (tieneComentario)
                    {
                        tokensDeLinea += "COM";
                    }

                    comentario = false;
                    filasDeTokens.Add(tokensDeLinea.TrimEnd());
                }
                rtxtTokens.Lines = filasDeTokens.ToArray();
                ResaltarErrores(rtxtTokens);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ActualizarErrores();
            ActualizarSimbolos();
            lblCE.Text = "Total de errores: " + contE;
        }

        private void RegistrarError(int linea, string mensaje)
        {
            listaErrores.Add(new ErrorLexico
            {
                Linea = linea,
                Descripcion = mensaje
            });
            ActualizarErrores();
        }

        private void RegistrarSimbolo(int num, string nombre)
        {
            bool flag = true;
            foreach (Simbolo simbolo in listaSimbolos)
            {
                if (simbolo.Nombre == nombre)
                {
                    flag = false;
                    contadorSimbolos--;
                }
            }
            if(flag)
            {
                listaSimbolos.Add(new Simbolo
                {
                    Num = num,
                    Nombre = nombre
                });
                ActualizarSimbolos();
            }
            
        }

        private void ActualizarErrores()
        {
            DgvErrores.Rows.Clear();
            foreach (ErrorLexico error in listaErrores)
            {
                switch (error.Descripcion)
                {
                    case "PRINV":
                        error.Descripcion = "Palabra Reservada INVALIDA";
                        break;
                    case "CNINV":
                        error.Descripcion = "Constante Numerica INVALIDA";

                        break;
                    case "VAINV":
                        error.Descripcion = "Valor INVALIDO";

                        break;
                    case "IDINV":
                        error.Descripcion = "Identificador INVALIDO";

                        break;
                    case "EOPARINV":
                        error.Descripcion = "Error aritmetico";

                        break;
                    case "EOPRELINV":
                        error.Descripcion = "Error operador relacion";

                        break;
                    case "ECADINV":
                        error.Descripcion = "Error cadena INVALIDA";

                        break;
                    case "ECARINV":
                        error.Descripcion = "Error caracter INVALIDO";

                        break;
                }
               DgvErrores.Rows.Add(error.Linea, error.Descripcion);
            }
        }
        private void ActualizarSimbolos()
        {
            if (DgvSimbolos.Columns.Count < 6)
            {
                if (!DgvSimbolos.Columns.Contains("Ambito"))
                    DgvSimbolos.Columns.Add("Ambito", "Ámbito");
                if (!DgvSimbolos.Columns.Contains("Direccion"))
                    DgvSimbolos.Columns.Add("Direccion", "Dirección");
            }

            DgvSimbolos.Rows.Clear();
            foreach (Simbolo simbolo in listaSimbolos)
            {
                DgvSimbolos.Rows.Add(simbolo.Num, simbolo.Nombre, simbolo.Tipo, simbolo.Valor, simbolo.Ambito, simbolo.Direccion);
            }
        }

        private void rtxtCodigo_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Tab)
            {
                e.SuppressKeyPress = true;
                rtxtCodigo.SelectedText = "     ";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (cmbModoRepresentacion != null && cmbModoRepresentacion.Items.Count > 0 && cmbModoRepresentacion.SelectedIndex < 0)
            {
                cmbModoRepresentacion.SelectedIndex = 0;
            }
        }

        private void ActualizarNumerosDeLinea()
        {
            
        }

        private void btnCargarProg_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Archivos de texto (*.txt)|*.txt|Archivos RTF (*.rtf)|*.rtf|Todos los archivos (*.*)|*.*";
                openFileDialog.Title = "Selecciona un archivo para cargar";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        rtxtCodigo.Enabled = false;
                        string rutaArchivo = openFileDialog.FileName;

                        // Comprobamos la extensión para saber cómo cargarlo
                        if (Path.GetExtension(rutaArchivo).ToLower() == ".rtf")
                        {
                            // Si es un archivo con formato RTF, usamos el método nativo LoadFile
                            rtxtCodigo.LoadFile(rutaArchivo, RichTextBoxStreamType.RichText);
                        }
                        else
                        {
                            // Si es texto plano (.txt, .csv, etc.), leemos todo el texto y lo asignamos
                            rtxtCodigo.Text = File.ReadAllText(rutaArchivo);

                            // Alternativamente, puedes usar: 
                            // richTextBox1.LoadFile(rutaArchivo, RichTextBoxStreamType.PlainText);
                        }
                        ActualizarNumerosDeLinea();
                    }
                    catch (Exception ex)
                    {
                        // Mostramos un mensaje si ocurre algún error (ej. archivo bloqueado)
                        rtxtCodigo.Enabled = true;
                        MessageBox.Show("Ocurrió un error al cargar el archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnGuardarProg_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                // Configuramos los filtros (por defecto seleccionará .txt)
                saveFileDialog.FileName = "Tokens.txt";
                saveFileDialog.Filter = "Archivos de texto (*.txt)|*.txt|Archivos RTF (*.rtf)|*.rtf|Todos los archivos (*.*)|*.*";
                saveFileDialog.Title = "Guardar contenido como...";
                saveFileDialog.DefaultExt = "txt"; // Extensión por defecto si el usuario no escribe una

                // Si el usuario elige dónde guardar y hace clic en "Guardar"
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string rutaArchivo = saveFileDialog.FileName;

                        // Verificamos si el usuario decidió guardar como RTF (con formato)
                        if (Path.GetExtension(rutaArchivo).ToLower() == ".rtf")
                        {
                            // Guarda conservando colores, negritas, etc.
                            rtxtCodigo.SaveFile(rutaArchivo, RichTextBoxStreamType.RichText);
                        }
                        else
                        {
                            // GUARDA COMO TEXTO PLANO
                            // La propiedad .Text contiene el texto tal cual, con sus saltos de línea nativos.
                            File.WriteAllText(rutaArchivo, rtxtCodigo.Text);

                            // Nota: Otra forma igualmente válida de hacerlo es:
                            // richTextBox1.SaveFile(rutaArchivo, RichTextBoxStreamType.PlainText);
                        }

                        // Opcional: Mostrar un mensaje de éxito
                        MessageBox.Show("El archivo se guardó correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        // Manejo de errores por si no hay permisos de escritura en esa carpeta, etc.
                        MessageBox.Show("Ocurrió un error al guardar el archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnGuardarArchTokens_Click(object sender, EventArgs e)
        {
            if (contE > 0)
            {
                MessageBox.Show("No se puede guardar ya que hay errores", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                // Configuramos los filtros (por defecto seleccionará .txt)
                saveFileDialog.Filter = "Archivos de texto (*.txt)|*.txt|Archivos RTF (*.rtf)|*.rtf|Todos los archivos (*.*)|*.*";
                saveFileDialog.Title = "Guardar contenido como...";
                saveFileDialog.DefaultExt = "txt"; // Extensión por defecto si el usuario no escribe una

                // Si el usuario elige dónde guardar y hace clic en "Guardar"
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string rutaArchivo = saveFileDialog.FileName;

                        // Verificamos si el usuario decidió guardar como RTF (con formato)
                        if (Path.GetExtension(rutaArchivo).ToLower() == ".rtf")
                        {
                            // Guarda conservando colores, negritas, etc.
                            rtxtTokens.SaveFile(rutaArchivo, RichTextBoxStreamType.RichText);
                        }
                        else
                        {
                            // GUARDA COMO TEXTO PLANO
                            // La propiedad .Text contiene el texto tal cual, con sus saltos de línea nativos.
                            File.WriteAllText(rutaArchivo, rtxtTokens.Text);

                            // Nota: Otra forma igualmente válida de hacerlo es:
                            // richTextBox1.SaveFile(rutaArchivo, RichTextBoxStreamType.PlainText);
                        }

                        // Opcional: Mostrar un mensaje de éxito
                        MessageBox.Show("El archivo se guardó correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        // Manejo de errores por si no hay permisos de escritura en esa carpeta, etc.
                        MessageBox.Show("Ocurrió un error al guardar el archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEditarProg_Click(object sender, EventArgs e)
        {
            rtxtCodigo.Enabled = true;
        }
        private void ResaltarErrores(RichTextBox rtxt)
        {
            string[] palabrasClave = { "[ERROR:VAINV]","[ERROR:IDINV]","[ERROR:CNINV]","[ERROR:PRINV]","[ERROR:EOPARINV]","[ERROR:EOPRELINV]","[ERROR:ECADINV]","[ERROR:ECARINV]","ERRFDL"};

            foreach (string palabra in palabrasClave)
            {
                int startindex = 0;
                while (startindex < rtxt.TextLength)
                {
                    // Busca la palabra a partir del último índice encontrado
                    int wordinterv = rtxt.Find(palabra, startindex, RichTextBoxFinds.None);

                    if (wordinterv != -1)
                    {
                        rtxt.Select(wordinterv, palabra.Length);
                        rtxt.SelectionColor = Color.Red; 
                        startindex = wordinterv + palabra.Length;
                    }
                    else
                    {
                        break;
                    }
                }
            }
            // Quitar la selección al terminar para que no quede texto marcado
            rtxt.SelectionStart = rtxt.Text.Length;
            rtxt.SelectionLength = 0;
            rtxt.SelectionColor = Color.Black;
        }

        private void rtxtCodigo_TextChanged(object sender, EventArgs e)
        {
            Point pt = new Point(0, 0);
            int firstIndex = rtxtCodigo.GetCharIndexFromPosition(pt);
            int firstLine = rtxtCodigo.GetLineFromCharIndex(firstIndex);

            pt.X = rtxtCodigo.ClientRectangle.Width;
            pt.Y = rtxtCodigo.ClientRectangle.Height;
            int lastIndex = rtxtCodigo.GetCharIndexFromPosition(pt);
            int lastLine = rtxtCodigo.GetLineFromCharIndex(lastIndex);

            rtxLineasCodigo.SelectionAlignment = HorizontalAlignment.Center;
            rtxLineasCodigo.Text = "";
            rtxTokens.SelectionAlignment = HorizontalAlignment.Center;
            rtxTokens.Text = "";

            for (int i = firstLine; i< lastLine + 1; i++)
            {
                rtxLineasCodigo.Text += (i + 1) + "\n";
                rtxTokens.Text += (i + 1) + "\n";
            }
        }

        private void rtxtCodigo_VScroll(object sender, EventArgs e)
        {
            Point pt = new Point(0, 0);
            int firstIndex = rtxtCodigo.GetCharIndexFromPosition(pt);
            int firstLine = rtxtCodigo.GetLineFromCharIndex(firstIndex);

            pt.X = rtxtCodigo.ClientRectangle.Width;
            pt.Y = rtxtCodigo.ClientRectangle.Height;
            int lastIndex = rtxtCodigo.GetCharIndexFromPosition(pt);
            int lastLine = rtxtCodigo.GetLineFromCharIndex(lastIndex);

            rtxLineasCodigo.SelectionAlignment = HorizontalAlignment.Center;
            rtxLineasCodigo.Text = "";
            rtxTokens.SelectionAlignment = HorizontalAlignment.Center;
            rtxTokens.Text = "";

            for (int i = firstLine; i < lastLine + 1; i++)
            {
                rtxLineasCodigo.Text += (i + 1) + "\n";
                rtxTokens.Text += (i + 1) + "\n";
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
        }

        private void tabControl1_KeyDown(object sender, KeyEventArgs e)
        {
        }

        private async Task MostrarTrazaAnimada()
        {
            rtxtAnSintSINO.Clear();
            foreach (string paso in pasosTraza)
            {
                rtxtAnSintSINO.AppendText(paso + "\n");
                // Hacemos que el RichTextBox haga scroll automático hacia abajo
                rtxtAnSintSINO.SelectionStart = rtxtAnSintSINO.Text.Length;
                rtxtAnSintSINO.ScrollToCaret();

                // Pausa de 2000 milisegundos (2 segundos) sin trabar el programa
                await Task.Delay(2000);
            }
        }

        private async void btnAnalizadorSintactico_Click(object sender, EventArgs e)
        {
            if (contE > 0)
            {
                MessageBox.Show("No se puede iniciar el Análisis Sintáctico. El código contiene Errores Léxicos que deben corregirse primero.", "Fase Léxica Incompleta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(rtxtTokens.Text))
            {
                MessageBox.Show("Primero debe ejecutar el Análisis Léxico para generar los tokens.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // 1. Limpiamos interfaz y estructuras
            dtgErrsSint.Rows.Clear();
            rtxtAnSint.Clear(); // Limpiamos el RichTextBox de la traza
            listaErroresSintacticos.Clear();
            traduccionSintactica.Clear();
            tokensSintacticosObj.Clear();
            punteroSintactico = 0;
            _currentMemoryOffset = 0x1000;
            _ambitoActual = "Global";
            _funcionesDeclaradas.Clear();
            _funcionActual = null;
            rtxtAnSintSINO.Clear();
            pasosTraza.Clear();
            _ultimoCodigoIntermedio = null;
            _ultimaOptimizacion = null;
            _ultimoCodigoObjeto = null;

            foreach (var sim in listaSimbolos)
            {
                sim.Tipo = null;
                sim.Valor = null;
                sim.Ambito = null;
                sim.Direccion = null;
                sim.Inicializada = false;
            }

            // 2. Extraemos los tokens línea por línea manteniendo el control de en qué línea estaban
            string[] lineas = rtxtTokens.Lines;
            string[] lineasCodigo = rtxtCodigo.Lines;
            for (int i = 0; i < lineas.Length; i++)
            {
                string lineaLimpia = lineas[i].Trim();
                if (string.IsNullOrEmpty(lineaLimpia)) continue;

                string[] toks = lineaLimpia.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                
                System.Text.RegularExpressions.MatchCollection numerosReales = null;
                System.Text.RegularExpressions.MatchCollection cadenasReales = null;
                System.Text.RegularExpressions.MatchCollection caracteresReales = null;
                int cnuIndex = 0;
                int cadIndex = 0;
                int carIndex = 0;
                if (i < lineasCodigo.Length) {
                    string codLinea = lineasCodigo[i];
                    cadenasReales = System.Text.RegularExpressions.Regex.Matches(codLinea, "\"[^\"]*\"");
                    caracteresReales = System.Text.RegularExpressions.Regex.Matches(codLinea, "'[^']*'");
                    // Reemplazar cadenas, caracteres e identificadores para extraer solo constantes numéricas reales
                    string codSinTextosNiIds = System.Text.RegularExpressions.Regex.Replace(codLinea, "\"[^\"]*\"|'[^']*'|@[A-Za-z0-9_]+", " ");
                    numerosReales = System.Text.RegularExpressions.Regex.Matches(codSinTextosNiIds, @"\d+(\.\d+)?");
                }

                // Normalizaciones solicitadas (manteniendo tus tokens del lexer original)
                foreach (var t in toks)
                {
                    if (t == "COM") continue;
                    string tokenNormalizado = t;
                    if (tokenNormalizado == "ce7") tokenNormalizado = "ce07";
                    if (tokenNormalizado == "ce8") tokenNormalizado = "ce08";
                    if (tokenNormalizado == "ce9") tokenNormalizado = "ce09";
                    
                    string lexema = null;
                    if (tokenNormalizado == "CNU" || tokenNormalizado == "CN") {
                        if (numerosReales != null && cnuIndex < numerosReales.Count) {
                            lexema = numerosReales[cnuIndex].Value;
                            cnuIndex++;
                        }
                    }
                    else if (tokenNormalizado == "CAD" || tokenNormalizado.StartsWith("cad")) {
                        if (cadenasReales != null && cadIndex < cadenasReales.Count) {
                            lexema = cadenasReales[cadIndex].Value;
                            cadIndex++;
                        }
                    }
                    else if (tokenNormalizado == "CAR" || tokenNormalizado.StartsWith("car")) {
                        if (caracteresReales != null && carIndex < caracteresReales.Count) {
                            lexema = caracteresReales[carIndex].Value;
                            carIndex++;
                        }
                    }

                    tokensSintacticosObj.Add(new TokenSintactico { Valor = tokenNormalizado, Linea = i + 1, Lexema = lexema });
                }
            }

            // 3. Iniciar evaluación Top-Down
            try
            {
                ParsePrograma();

                // 4. Llenamos el RichTextBox con la traducción de las reglas en ejecución
                rtxtAnSint.Text = traduccionSintactica.ToString();
                rtxtAnSint.Text = traduccionSintactica.ToString();
                rtxtAnSintSINO.Text = trazaTopDown.ToString();

                // 5. Validamos si el arreglo de Errores recolectados está limpio o tiene datos
                if (listaErroresSintacticos.Count > 0)
                {
                    foreach (var err in listaErroresSintacticos)
                    {
                        dtgErrsSint.Rows.Add(err.Linea, err.Descripcion);
                    }
                    MessageBox.Show($"El análisis finalizó, pero se encontraron {listaErroresSintacticos.Count} errores sintácticos.", "Errores Encontrados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    var generadorCI = new GeneradorCodigoIntermedio(tokensSintacticosObj, listaSimbolos, palabrasReservadas);
                    _ultimoCodigoIntermedio = generadorCI.GenerarTodo();
                    CargarDatosCodigoIntermedioEnPestanas();
                    EjecutarYCargarOptimizacion();
                    rtxtAnSint.AppendText("\r\n" + _ultimoCodigoIntermedio.ResumenCompleto);

                    MessageBox.Show("Análisis Sintáctico y Semántico Exitoso.\nEl código cumple con todas las reglas gramaticales y las pestañas de Código Intermedio, Optimización, Costos, Flujo de Datos y Código Objeto (x64) han sido actualizadas.", "Sintaxis Correcta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await MostrarTrazaAnimada();
                }
            }
            catch (Exception ex)
            {
                // En caso de un fallo catastrófico (EOF inesperado sin punto de recuperación)
                dtgErrsSint.Rows.Add(LineaActual(), ex.Message);
                MessageBox.Show("El analizador se detuvo por un error estructural no recuperable.", "Fallo Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCodigoIntermedio_Click(object sender, EventArgs e)
        {
            if (contE > 0)
            {
                MessageBox.Show("No se puede generar el Código Intermedio porque existen Errores Léxicos.", "Errores Léxicos Detectados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(rtxtTokens.Text))
            {
                MessageBox.Show("Primero debe ejecutar el Analizador Léxico y el Analizador Sintáctico.", "Fase Previa Requerida", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (tokensSintacticosObj.Count == 0)
            {
                MessageBox.Show("Ejecute primero el Analizador Sintáctico para validar que el programa no tenga errores sintácticos ni semánticos antes de generar Código Intermedio.", "Análisis Sintáctico Requerido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (listaErroresSintacticos.Count > 0)
            {
                MessageBox.Show($"No se puede generar el Código Intermedio porque el programa tiene {listaErroresSintacticos.Count} error(es) sintáctico(s)/semántico(s).", "Errores Sintácticos/Semánticos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var generadorCI = new GeneradorCodigoIntermedio(tokensSintacticosObj, listaSimbolos, palabrasReservadas);
            _ultimoCodigoIntermedio = generadorCI.GenerarTodo();
            CargarDatosCodigoIntermedioEnPestanas();
            EjecutarYCargarOptimizacion();
            tabControlPrincipal.SelectedTab = tabPageNotaciones;
        }

        private void CargarDatosCodigoIntermedioEnPestanas()
        {
            if (_ultimoCodigoIntermedio == null) return;

            if (cmbModoRepresentacion.SelectedIndex < 0 && cmbModoRepresentacion.Items.Count > 0)
            {
                cmbModoRepresentacion.SelectedIndex = 0;
            }

            cmbFiltroTriplos.Items.Clear();
            cmbFiltroTriplos.Items.Add("Todos (Principal + Subtablas Encadenadas)");
            foreach (var g in _ultimoCodigoIntermedio.Triplos.Select(t => t.GrupoTabla).Distinct())
            {
                cmbFiltroTriplos.Items.Add(g);
            }
            cmbFiltroTriplos.SelectedIndex = 0;

            cmbFiltroCuadruplos.Items.Clear();
            cmbFiltroCuadruplos.Items.Add("Todos (Principal + Subtablas Encadenadas)");
            foreach (var g in _ultimoCodigoIntermedio.Cuadruplos.Select(c => c.GrupoTabla).Distinct())
            {
                cmbFiltroCuadruplos.Items.Add(g);
            }
            cmbFiltroCuadruplos.SelectedIndex = 0;

            dgvIdentificadoresCI.Rows.Clear();
            foreach (var sim in listaSimbolos)
            {
                dgvIdentificadoresCI.Rows.Add($"ID{sim.Num:D2} (IDENT{sim.Num})", sim.Nombre, sim.Tipo, sim.Valor);
            }

            dgvConstantesCI.Rows.Clear();
            foreach (var c in _ultimoCodigoIntermedio.TablaConstantes)
            {
                dgvConstantesCI.Rows.Add(c.Indice.ToString("D2"), c.CodigoToken, c.Valor, c.TipoDato);
            }

            rtxtTokensPost.Text = _ultimoCodigoIntermedio.ProgramaTokensConPost ?? "";
            ResaltarTokenPostEnRichTextBox(rtxtTokensPost);

            rtxtTrazaP1P6.Text = _ultimoCodigoIntermedio.TrazaEsquemaP1P6 ?? "";
            rtxtCodigoP.Text = _ultimoCodigoIntermedio.CodigoP ?? "";
            // Ensamblador separado y mantenido oculto para fases futuras
            rtxtEnsambladorOculto.Text = _ultimoCodigoIntermedio.CodigoEnsamblador ?? "";

            ActualizarTablasCodigoIntermedioSegunModo();
        }

        private void ResaltarTokenPostEnRichTextBox(RichTextBox rtxt)
        {
            int start = 0;
            while (start < rtxt.TextLength)
            {
                int idx = rtxt.Find("POST", start, RichTextBoxFinds.WholeWord);
                if (idx != -1)
                {
                    rtxt.Select(idx, 4);
                    rtxt.SelectionColor = Color.DarkBlue;
                    rtxt.SelectionFont = new Font("Consolas", 10.2F, FontStyle.Bold);
                    start = idx + 4;
                }
                else break;
            }
            rtxt.SelectionStart = 0;
            rtxt.SelectionLength = 0;
        }

        private void cmbModoRepresentacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarTablasCodigoIntermedioSegunModo();
        }

        private void cmbFiltroTriplos_SelectedIndexChanged(object sender, EventArgs e)
        {
            PoblarTablaTriplosCI();
        }

        private void cmbFiltroCuadruplos_SelectedIndexChanged(object sender, EventArgs e)
        {
            PoblarTablaCuadruplosCI();
            PoblarTablasIntermediasOptimizadas();
        }

        private void ActualizarTablasCodigoIntermedioSegunModo()
        {
            if (_ultimoCodigoIntermedio == null) return;
            PoblarTablaNotacionesCI();
            PoblarTablaTriplosCI();
            PoblarTablaCuadruplosCI();
            PoblarTablasIntermediasOptimizadas();
        }

        private string FormatearCeldaCI(string fuente, string token)
        {
            if (string.IsNullOrEmpty(fuente) && string.IsNullOrEmpty(token)) return "";
            int modo = cmbModoRepresentacion.SelectedIndex;
            if (modo == 1) return fuente;
            if (modo == 2) return string.IsNullOrEmpty(token) ? fuente : token;
            if (string.IsNullOrEmpty(token) || fuente == token) return fuente;
            return $"{fuente}  [{token}]";
        }

        private void PoblarTablaNotacionesCI()
        {
            dgvNotaciones.Rows.Clear();
            if (_ultimoCodigoIntermedio == null) return;
            int modo = cmbModoRepresentacion.SelectedIndex;
            foreach (var n in _ultimoCodigoIntermedio.Notaciones)
            {
                string inf = modo == 2 ? n.InfijaTokens : (modo == 1 ? n.InfijaFuente : $"{n.InfijaFuente}  [{n.InfijaTokens}]");
                string pre = modo == 2 ? n.PrefijaTokens : (modo == 1 ? n.PrefijaFuente : $"{n.PrefijaFuente}  [{n.PrefijaTokens}]");
                string post = modo == 2 ? n.PostfijaTokens : n.PostfijaFuente;
                dgvNotaciones.Rows.Add(n.Linea, n.TipoInstruccion, inf, pre, post, n.PostfijaTokens);
            }
        }

        private void PoblarTablaTriplosCI()
        {
            dgvTriplos.Rows.Clear();
            if (_ultimoCodigoIntermedio == null) return;
            string filtro = cmbFiltroTriplos.SelectedItem?.ToString();
            var lista = _ultimoCodigoIntermedio.Triplos.AsEnumerable();
            if (!string.IsNullOrEmpty(filtro) && !filtro.StartsWith("Todos"))
            {
                lista = lista.Where(x => x.GrupoTabla == filtro);
            }

            foreach (var r in lista)
            {
                dgvTriplos.Rows.Add(
                    r.GrupoTabla,
                    r.Numero,
                    FormatearCeldaCI(r.DatoObjeto, r.DatoObjetoToken),
                    FormatearCeldaCI(r.DatoFuente, r.DatoFuenteToken),
                    FormatearCeldaCI(r.Operador, r.OperadorToken),
                    r.Descripcion);
            }
        }

        private void PoblarTablaCuadruplosCI()
        {
            dgvCuadruplos.Rows.Clear();
            if (_ultimoCodigoIntermedio == null) return;
            string filtro = cmbFiltroCuadruplos.SelectedItem?.ToString();
            var lista = _ultimoCodigoIntermedio.Cuadruplos.AsEnumerable();
            if (!string.IsNullOrEmpty(filtro) && !filtro.StartsWith("Todos"))
            {
                lista = lista.Where(x => x.GrupoTabla == filtro);
            }

            foreach (var r in lista)
            {
                dgvCuadruplos.Rows.Add(
                    r.GrupoTabla,
                    r.Numero,
                    FormatearCeldaCI(r.DatoObjeto, r.DatoObjetoToken),
                    FormatearCeldaCI(r.DatoFuente1, r.DatoFuente1Token),
                    FormatearCeldaCI(r.DatoFuente2, r.DatoFuente2Token),
                    FormatearCeldaCI(r.Operacion, r.OperacionToken),
                    r.Descripcion);
            }
        }

        private void btnExportarCI_Click(object sender, EventArgs e)
        {
            if (_ultimoCodigoIntermedio == null)
            {
                MessageBox.Show("Primero genere el Código Intermedio antes de exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo de Texto (*.txt)|*.txt";
                sfd.FileName = "Reporte_CodigoIntermedio.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string contenido =
                        _ultimoCodigoIntermedio.ResumenCompleto + "\r\n\r\n" +
                        "=== ARCHIVO DE TOKENS CON BANDERAS POST ===\r\n" +
                        _ultimoCodigoIntermedio.ProgramaTokensConPost + "\r\n\r\n" +
                        _ultimoCodigoIntermedio.TrazaEsquemaP1P6 + "\r\n\r\n" +
                        _ultimoCodigoIntermedio.CodigoP;

                    File.WriteAllText(sfd.FileName, contenido);
                    MessageBox.Show("Reporte de Código Intermedio guardado exitosamente.", "Exportación Completa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void lblEquipo_Click(object sender, EventArgs e)
        {

        }

        // =========================================================================
        // MÓDULO DE OPTIMIZACIÓN, COSTOS DE EJECUCIÓN Y ANÁLISIS DE FLUJO DE DATOS
        // =========================================================================
        private void btnOptimizacion_Click(object sender, EventArgs e)
        {
            if (contE > 0)
            {
                MessageBox.Show("No se puede ejecutar la Optimización porque existen Errores Léxicos.", "Errores Léxicos Detectados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(rtxtTokens.Text))
            {
                MessageBox.Show("Primero debe ejecutar el Analizador Léxico y el Analizador Sintáctico.", "Fase Previa Requerida", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (tokensSintacticosObj.Count == 0)
            {
                MessageBox.Show("Ejecute primero el Analizador Sintáctico para validar la gramática y semántica antes de optimizar.", "Análisis Sintáctico Requerido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (listaErroresSintacticos.Count > 0)
            {
                MessageBox.Show($"No se puede optimizar porque el programa contiene {listaErroresSintacticos.Count} error(es) sintáctico(s)/semántico(s).", "Errores Sintácticos/Semánticos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_ultimoCodigoIntermedio == null)
            {
                var generadorCI = new GeneradorCodigoIntermedio(tokensSintacticosObj, listaSimbolos, palabrasReservadas);
                _ultimoCodigoIntermedio = generadorCI.GenerarTodo();
                CargarDatosCodigoIntermedioEnPestanas();
            }

            EjecutarYCargarOptimizacion();
            tabControlPrincipal.SelectedTab = tabPageOptimizacion;
        }

        private void EjecutarYCargarOptimizacion()
        {
            if (_ultimoCodigoIntermedio == null) return;

            var optimizador = new OptimizadorCodigo(_ultimoCodigoIntermedio, tokensSintacticosObj, listaSimbolos, palabrasReservadas);
            _ultimaOptimizacion = optimizador.OptimizarTodo();
            CargarDatosOptimizacionEnPestanas();
            EjecutarYCargarCodigoObjeto();
        }

        private void CargarDatosOptimizacionEnPestanas()
        {
            if (_ultimaOptimizacion == null) return;

            if (cmbFiltroOptimizacion.SelectedIndex < 0 && cmbFiltroOptimizacion.Items.Count > 0)
            {
                cmbFiltroOptimizacion.SelectedIndex = 0;
            }

            rtxtCodigoFuenteOpt.Text = _ultimaOptimizacion.CodigoFuenteOptimizado ?? "";
            rtxtCodigoPOpt.Text = _ultimaOptimizacion.CodigoPOptimizado ?? "";
            rtxtGrafoCFG.Text = _ultimaOptimizacion.ResumenFlujoDatos ?? "";

            PoblarTablaOptimizaciones();
            PoblarTablasIntermediasOptimizadas();
            PoblarTablaCostosYCriteriosYFlujo();
        }

        private void cmbFiltroOptimizacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            PoblarTablaOptimizaciones();
        }

        private void PoblarTablaOptimizaciones()
        {
            dgvOptimizaciones.Rows.Clear();
            if (_ultimaOptimizacion == null) return;

            string filtro = cmbFiltroOptimizacion.SelectedItem?.ToString();
            var lista = _ultimaOptimizacion.OptimizacionesAplicadas.AsEnumerable();
            if (!string.IsNullOrEmpty(filtro) && !filtro.StartsWith("Todas"))
            {
                lista = lista.Where(x => x.Categoria == filtro);
            }

            foreach (var o in lista)
            {
                dgvOptimizaciones.Rows.Add(o.Numero, o.Categoria, o.Tecnica, o.Ubicacion, o.Antes, o.Despues, o.Justificacion);
            }
        }

        private void PoblarTablasIntermediasOptimizadas()
        {
            dgvCuadruplosOpt.Rows.Clear();
            dgvTriplosOpt.Rows.Clear();
            if (_ultimaOptimizacion == null) return;

            foreach (var r in _ultimaOptimizacion.CuadruplosOptimizados)
            {
                dgvCuadruplosOpt.Rows.Add(
                    r.GrupoTabla,
                    r.Numero,
                    FormatearCeldaCI(r.DatoObjeto, r.DatoObjetoToken),
                    FormatearCeldaCI(r.DatoFuente1, r.DatoFuente1Token),
                    FormatearCeldaCI(r.DatoFuente2, r.DatoFuente2Token),
                    FormatearCeldaCI(r.Operacion, r.OperacionToken),
                    r.Descripcion);
            }

            foreach (var r in _ultimaOptimizacion.TriplosOptimizados)
            {
                dgvTriplosOpt.Rows.Add(
                    r.GrupoTabla,
                    r.Numero,
                    FormatearCeldaCI(r.DatoObjeto, r.DatoObjetoToken),
                    FormatearCeldaCI(r.DatoFuente, r.DatoFuenteToken),
                    FormatearCeldaCI(r.Operador, r.OperadorToken),
                    r.Descripcion);
            }
        }

        private void PoblarTablaCostosYCriteriosYFlujo()
        {
            dgvCostosEjecucion.Rows.Clear();
            dgvCriteriosMejora.Rows.Clear();
            dgvFlujoDatos.Rows.Clear();
            if (_ultimaOptimizacion == null) return;

            foreach (var m in _ultimaOptimizacion.MetricasCostos)
            {
                int idxRow = dgvCostosEjecucion.Rows.Add(m.Concepto, m.Antes, m.Despues, m.Ahorro, m.MejoraPorcentaje, m.Detalle);
                if (m.Ahorro > 0)
                {
                    dgvCostosEjecucion.Rows[idxRow].Cells[3].Style.BackColor = Color.FromArgb(220, 245, 225);
                    dgvCostosEjecucion.Rows[idxRow].Cells[4].Style.BackColor = Color.FromArgb(220, 245, 225);
                }
            }

            foreach (var c in _ultimaOptimizacion.CriteriosMejora)
            {
                int idxRow = dgvCriteriosMejora.Rows.Add(c.Criterio, c.Estado, c.Detalle);
                if (c.Estado.Contains("Advertencia"))
                {
                    dgvCriteriosMejora.Rows[idxRow].Cells[1].Style.BackColor = Color.FromArgb(255, 243, 205);
                }
                else
                {
                    dgvCriteriosMejora.Rows[idxRow].Cells[1].Style.BackColor = Color.FromArgb(220, 245, 225);
                }
            }

            foreach (var b in _ultimaOptimizacion.BloquesBasicos)
            {
                string preds = b.Predecesores.Count > 0 ? string.Join(", ", b.Predecesores) : "Inicio";
                string sucs = b.Sucesores.Count > 0 ? string.Join(", ", b.Sucesores) : "Fin";
                dgvFlujoDatos.Rows.Add(
                    b.Id,
                    $"{b.NombreAmigable} (Reg. {b.RangoRegistros})",
                    preds,
                    sucs,
                    b.Def.Count > 0 ? string.Join(", ", b.Def) : "Ninguna",
                    b.Use.Count > 0 ? string.Join(", ", b.Use) : "Ninguna",
                    b.LiveIn.Count > 0 ? string.Join(", ", b.LiveIn) : "Ninguna",
                    b.LiveOut.Count > 0 ? string.Join(", ", b.LiveOut) : "Ninguna");
            }
        }

        private void btnCargarCodigoOpt_Click(object sender, EventArgs e)
        {
            if (_ultimaOptimizacion == null || string.IsNullOrWhiteSpace(_ultimaOptimizacion.CodigoFuenteOptimizado))
            {
                MessageBox.Show("Primero ejecute el análisis y la optimización para generar el código fuente optimizado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            rtxtCodigo.ReadOnly = false;
            rtxtCodigo.Text = _ultimaOptimizacion.CodigoFuenteOptimizado;
            tabControlPrincipal.SelectedTab = tabPageAnalizador;
            MessageBox.Show("El código fuente optimizado ha sido cargado en el editor.\nPuede ejecutar el Analizador Léxico y Sintáctico para comprobar que cumple con la gramática y reglas del lenguaje.", "Código Optimizado Cargado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExportarOpt_Click(object sender, EventArgs e)
        {
            if (_ultimaOptimizacion == null)
            {
                MessageBox.Show("Primero ejecute la optimización antes de exportar el reporte.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo de Texto (*.txt)|*.txt";
                sfd.FileName = "Reporte_Optimizacion.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, _ultimaOptimizacion.ResumenEjecutivo);
                    MessageBox.Show("Reporte de Optimización, Costos y Flujo de Datos guardado exitosamente.", "Exportación Completa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // =========================================================================
        // MÓDULO DE GENERACIÓN DE CÓDIGO OBJETO (PARTE 1: REGISTROS Y ENSAMBLADOR x64)
        // =========================================================================
        private void btnCodigoObjeto_Click(object sender, EventArgs e)
        {
            if (contE > 0)
            {
                MessageBox.Show("No se puede generar el Código Objeto porque existen Errores Léxicos.", "Errores Léxicos Detectados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(rtxtTokens.Text))
            {
                MessageBox.Show("Primero debe ejecutar el Analizador Léxico y el Analizador Sintáctico.", "Fase Previa Requerida", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (tokensSintacticosObj.Count == 0)
            {
                MessageBox.Show("Ejecute primero el Analizador Sintáctico para validar el programa antes de generar el Código Objeto.", "Análisis Sintáctico Requerido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (listaErroresSintacticos.Count > 0)
            {
                MessageBox.Show($"No se puede generar el Código Objeto porque el programa contiene {listaErroresSintacticos.Count} error(es) sintáctico(s)/semántico(s).", "Errores Sintácticos/Semánticos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_ultimoCodigoIntermedio == null)
            {
                var generadorCI = new GeneradorCodigoIntermedio(tokensSintacticosObj, listaSimbolos, palabrasReservadas);
                _ultimoCodigoIntermedio = generadorCI.GenerarTodo();
                CargarDatosCodigoIntermedioEnPestanas();
            }

            if (_ultimaOptimizacion == null)
            {
                EjecutarYCargarOptimizacion();
            }
            else
            {
                EjecutarYCargarCodigoObjeto();
            }

            tabControlPrincipal.SelectedTab = tabPageCodigoObjeto;
        }

        private void EjecutarYCargarCodigoObjeto()
        {
            if (_ultimaOptimizacion == null) return;

            string codigoFuenteParaObjeto = !string.IsNullOrWhiteSpace(_ultimaOptimizacion.CodigoFuenteOptimizado)
                ? _ultimaOptimizacion.CodigoFuenteOptimizado
                : rtxtCodigo.Text;

            var generadorObjeto = new GeneradorCodigoObjeto(
                codigoFuenteParaObjeto,
                _ultimaOptimizacion.CuadruplosOptimizados,
                listaSimbolos);

            _ultimoCodigoObjeto = generadorObjeto.GenerarTodo();
            CargarDatosCodigoObjetoEnPestanas();
        }

        private void CargarDatosCodigoObjetoEnPestanas()
        {
            if (_ultimoCodigoObjeto == null) return;

            // --- Pestaña 8: Registros y Ensamblador x86-64 ---
            dgvDescriptorRegistros.Rows.Clear();
            foreach (var r in _ultimoCodigoObjeto.DescriptorRegistros)
            {
                int idx = dgvDescriptorRegistros.Rows.Add(
                    r.Nombre,
                    r.Tamano,
                    r.RolWindowsX64,
                    r.VariableAlojada,
                    r.Estado,
                    r.VecesUsado);

                if (r.EsReservado)
                {
                    dgvDescriptorRegistros.Rows[idx].Cells[4].Style.BackColor = Color.FromArgb(230, 236, 245);
                }
                else if (r.VecesUsado > 0)
                {
                    dgvDescriptorRegistros.Rows[idx].Cells[5].Style.BackColor = Color.FromArgb(220, 245, 225);
                }
            }

            dgvBitacoraRegistros.Rows.Clear();
            foreach (var p in _ultimoCodigoObjeto.BitacoraRegistros)
            {
                int idx = dgvBitacoraRegistros.Rows.Add(
                    p.Paso,
                    p.InstruccionOrigen,
                    p.RegistroAsignado,
                    p.Contenido,
                    p.Accion,
                    p.Explicacion);

                if (p.Accion.Contains("Reutiliz"))
                {
                    dgvBitacoraRegistros.Rows[idx].Cells[4].Style.BackColor = Color.FromArgb(220, 245, 225);
                }
                else if (p.Accion.Contains("Spill"))
                {
                    dgvBitacoraRegistros.Rows[idx].Cells[4].Style.BackColor = Color.FromArgb(255, 235, 210);
                }
            }

            rtxtEnsambladorX64.Text = _ultimoCodigoObjeto.CodigoEnsambladorX64 ?? "";
            rtxtResumenObjeto.Text = _ultimoCodigoObjeto.ResumenRegistros ?? "";

            // --- Pestaña 9: Lenguaje Máquina, Administración de Memoria y Consola .EXE ---
            dgvLenguajeMaquina.Rows.Clear();
            foreach (var inst in _ultimoCodigoObjeto.InstruccionesMaquina)
            {
                dgvLenguajeMaquina.Rows.Add(
                    inst.NumeroInstruccion,
                    inst.DireccionHex,
                    inst.Etiqueta,
                    inst.InstruccionEnsamblador,
                    inst.CodigoHexadecimal,
                    inst.CodigoBinario,
                    inst.TamanoBytes);
            }

            dgvSegmentosMemoria.Rows.Clear();
            foreach (var seg in _ultimoCodigoObjeto.SegmentosMemoria)
            {
                dgvSegmentosMemoria.Rows.Add(
                    seg.NombreSegmento,
                    seg.DireccionInicioHex,
                    seg.TamanoUsadoBytes,
                    seg.Permisos,
                    seg.Proposito);
            }

            dgvAsignacionesMemoria.Rows.Clear();
            foreach (var mem in _ultimoCodigoObjeto.AsignacionesMemoria)
            {
                int idx = dgvAsignacionesMemoria.Rows.Add(
                    mem.NombreSimbolo,
                    mem.TipoDato,
                    mem.Ambito,
                    mem.Segmento,
                    mem.UbicacionEnsamblador,
                    mem.DireccionVirtualOOffset,
                    mem.TamanoBytes);

                if (mem.Segmento == "Stack Frame")
                {
                    dgvAsignacionesMemoria.Rows[idx].Cells[3].Style.BackColor = Color.FromArgb(225, 238, 255);
                }
            }

            rtxtResumenMemoriaX64.Text = _ultimoCodigoObjeto.ResumenMemoria ?? "";
            lblInfoEjecutableX64.Text = $"Ejecutable Nativo PE32+ x86-64 listo ({_ultimoCodigoObjeto.BytesEjecutablePE64.Length} bytes | {_ultimoCodigoObjeto.InstruccionesMaquina.Count} instrucciones)";
            rtxtConsolaSalidaX64.Text = "Ejecutable nativo PE32+ de 64 bits generado correctamente.\r\nPresione 'Ejecutar .EXE (Consola Integrada)' o 'Abrir .EXE en Consola Windows' para correr el programa.";
        }

        private string EscribirEjecutableTemporalPE64()
        {
            string carpetaSalida = Path.Combine(Application.StartupPath, "EjecutablesGenerados");
            Directory.CreateDirectory(carpetaSalida);
            string rutaExe = Path.Combine(carpetaSalida, $"Programa_x64_{DateTime.Now:yyyyMMdd_HHmmss_fff}.exe");
            File.WriteAllBytes(rutaExe, _ultimoCodigoObjeto.BytesEjecutablePE64);
            return rutaExe;
        }

        private void btnGuardarExeX64_Click(object sender, EventArgs e)
        {
            if (_ultimoCodigoObjeto == null || _ultimoCodigoObjeto.BytesEjecutablePE64 == null || _ultimoCodigoObjeto.BytesEjecutablePE64.Length == 0)
            {
                MessageBox.Show("Primero genere el Código Objeto (x64) antes de guardar el ejecutable.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Ejecutable Windows 64 bits (*.exe)|*.exe";
                sfd.FileName = "Programa_x64.exe";
                sfd.DefaultExt = "exe";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(sfd.FileName, _ultimoCodigoObjeto.BytesEjecutablePE64);
                    MessageBox.Show($"Ejecutable nativo de Windows 11 (64 bits PE32+) guardado en:\n{sfd.FileName}\n\nTamaño: {_ultimoCodigoObjeto.BytesEjecutablePE64.Length} bytes.", "Ejecutable Generado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnEjecutarExeX64_Click(object sender, EventArgs e)
        {
            if (_ultimoCodigoObjeto == null || _ultimoCodigoObjeto.BytesEjecutablePE64 == null || _ultimoCodigoObjeto.BytesEjecutablePE64.Length == 0)
            {
                MessageBox.Show("Primero genere el Código Objeto (x64) antes de ejecutar el programa.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_ultimoCodigoObjeto.UsaEntradaUsuario)
            {
                // Ejecutar en consola integrada usando el Ejecutor x86-64 interactivo (pide cada valor de VIENE por ventana)
                EjecutarEnEjecutorIntegradoX64(motivoRespaldo: "Modo interactivo integrado para entrada por teclado (VIENE).");
                return;
            }

            try
            {
                string rutaExe = EscribirEjecutableTemporalPE64();
                var cronometro = System.Diagnostics.Stopwatch.StartNew();

                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = rutaExe,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using (var proceso = System.Diagnostics.Process.Start(psi))
                {
                    string salidaEstandar = proceso.StandardOutput.ReadToEnd();
                    string salidaError = proceso.StandardError.ReadToEnd();
                    bool terminoATiempo = proceso.WaitForExit(8000);
                    cronometro.Stop();

                    if (!terminoATiempo)
                    {
                        try { proceso.Kill(); } catch { }
                        rtxtConsolaSalidaX64.Text = "ADVERTENCIA: El ejecutable excedio el tiempo limite de 8 segundos (posible ciclo infinito) y fue detenido.";
                        return;
                    }

                    var sbConsola = new StringBuilder();
                    sbConsola.AppendLine($"> {rutaExe}");
                    sbConsola.AppendLine("--------------------------------------------------------------------");
                    sbConsola.AppendLine(string.IsNullOrEmpty(salidaEstandar) ? "(El programa finalizo sin imprimir texto mediante VA)" : salidaEstandar.TrimEnd());
                    if (!string.IsNullOrWhiteSpace(salidaError))
                    {
                        sbConsola.AppendLine("[STDERR] " + salidaError);
                    }
                    sbConsola.AppendLine("--------------------------------------------------------------------");
                    sbConsola.AppendLine($"Proceso nativo x86-64 finalizado | ExitCode = {proceso.ExitCode} | Tiempo = {cronometro.ElapsedMilliseconds} ms");
                    rtxtConsolaSalidaX64.Text = sbConsola.ToString();
                }
            }
            catch (Win32Exception w32ex)
            {
                // Si Windows 11 Smart App Control bloquea el .exe sin firma en disco, ejecutar el mismo codigo maquina en el Ejecutor x86-64 integrado
                EjecutarEnEjecutorIntegradoX64(motivoRespaldo: $"Windows 11 Control de aplicaciones bloqueo el .exe sin firma ({w32ex.Message}). Ejecutando el codigo maquina x86-64 generado en el Ejecutor x64 integrado:");
            }
            catch (Exception ex)
            {
                rtxtConsolaSalidaX64.Text = "Error al ejecutar el archivo PE32+ nativo: " + ex.Message;
            }
        }

        private void EjecutarEnEjecutorIntegradoX64(string motivoRespaldo)
        {
            try
            {
                var cronometro = System.Diagnostics.Stopwatch.StartNew();
                var ejecutor = new EjecutorMaquinaX64();
                var resExec = ejecutor.Ejecutar(
                    _ultimoCodigoObjeto.InstruccionesMaquina,
                    _ultimoCodigoObjeto.EntradasSeccionDatos,
                    salidaActual => SolicitarEntradaTecladoModal(salidaActual));
                cronometro.Stop();

                var sb = new StringBuilder();
                if (!string.IsNullOrWhiteSpace(motivoRespaldo))
                {
                    sb.AppendLine("[EJECUTOR x86-64] " + motivoRespaldo);
                }
                sb.AppendLine("--------------------------------------------------------------------");
                sb.AppendLine(string.IsNullOrWhiteSpace(resExec.SalidaConsola)
                    ? "(El programa finalizo sin imprimir texto mediante VA)"
                    : resExec.SalidaConsola.TrimEnd());
                sb.AppendLine("--------------------------------------------------------------------");
                sb.AppendLine($"Ejecucion x86-64 finalizada | ExitCode = {resExec.CodigoSalida} | Instrucciones ejecutadas = {resExec.InstruccionesEjecutadas} | Tiempo = {cronometro.ElapsedMilliseconds} ms");
                if (resExec.RegistrosFinales.Count > 0)
                {
                    sb.AppendLine("Registros finales: " + string.Join("  ", resExec.RegistrosFinales.Select(kv => $"{kv.Key}={kv.Value}")));
                }
                rtxtConsolaSalidaX64.Text = sb.ToString();
            }
            catch (Exception ex)
            {
                rtxtConsolaSalidaX64.Text = "Error en el Ejecutor x86-64 integrado: " + ex.Message;
            }
        }

        private string SolicitarEntradaTecladoModal(string salidaPrevia)
        {
            string ultimaLinea = "";
            if (!string.IsNullOrWhiteSpace(salidaPrevia))
            {
                var lineas = salidaPrevia.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                if (lineas.Length > 0) ultimaLinea = lineas[lineas.Length - 1];
            }

            using (Form dialogo = new Form())
            {
                dialogo.Width = 460;
                dialogo.Height = 185;
                dialogo.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialogo.Text = "Entrada por Teclado (VIENE - ReadFile x64)";
                dialogo.StartPosition = FormStartPosition.CenterParent;
                dialogo.MaximizeBox = false;
                dialogo.MinimizeBox = false;

                Label lbl = new Label
                {
                    Left = 18,
                    Top = 16,
                    Width = 410,
                    Height = 36,
                    Text = string.IsNullOrEmpty(ultimaLinea) ? "Ingresa el valor solicitado:" : ultimaLinea
                };
                TextBox txt = new TextBox { Left = 18, Top = 58, Width = 406, Font = new Font("Consolas", 11F) };
                Button btnOk = new Button { Text = "Aceptar", Left = 324, Width = 100, Top = 100, DialogResult = DialogResult.OK };
                dialogo.Controls.Add(lbl);
                dialogo.Controls.Add(txt);
                dialogo.Controls.Add(btnOk);
                dialogo.AcceptButton = btnOk;

                return dialogo.ShowDialog(this) == DialogResult.OK ? txt.Text.Trim() : "0";
            }
        }

        private void btnAbrirConsolaExeX64_Click(object sender, EventArgs e)
        {
            if (_ultimoCodigoObjeto == null || _ultimoCodigoObjeto.BytesEjecutablePE64 == null || _ultimoCodigoObjeto.BytesEjecutablePE64.Length == 0)
            {
                MessageBox.Show("Primero genere el Código Objeto (x64) antes de abrir el ejecutable.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string rutaExe = EscribirEjecutableTemporalPE64();
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = $"/k \"echo Ejecutando binario nativo x86-64: \"{rutaExe}\" & echo ---------------------------------------------------- & \"{rutaExe}\" & echo ---------------------------------------------------- & echo Proceso terminado con codigo %ERRORLEVEL%.\"",
                    UseShellExecute = true
                };
                System.Diagnostics.Process.Start(psi);
                rtxtConsolaSalidaX64.Text = $"Ejecutable nativo lanzado en ventana de Consola de Windows 11:\r\n{rutaExe}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir la consola de Windows: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportarAsm_Click(object sender, EventArgs e)
        {
            if (_ultimoCodigoObjeto == null || string.IsNullOrWhiteSpace(_ultimoCodigoObjeto.CodigoEnsambladorX64))
            {
                MessageBox.Show("Primero genere el Código Objeto (x64) antes de exportar el archivo ensamblador.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo Ensamblador x64 (*.asm)|*.asm|Archivo de Texto (*.txt)|*.txt";
                sfd.FileName = "Programa_x64.asm";
                sfd.DefaultExt = "asm";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, _ultimoCodigoObjeto.CodigoEnsambladorX64, new UTF8Encoding(false));
                    MessageBox.Show("Archivo ensamblador x86-64 (.asm) guardado exitosamente.", "Exportación Completa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void RtxtCodigo_KeyDown(object sender, KeyEventArgs e)
        {
            // Bloquear Pegado (Ctrl+V) con formatos/imágenes y forzar pegado plano seguro
            if (e.Control && e.KeyCode == Keys.V)
            {
                e.SuppressKeyPress = true;
                if (Clipboard.ContainsText())
                {
                    string texto = Clipboard.GetText();
                    // Limpiar el texto de caracteres especiales no imprimibles (mantenemos saltos de línea y tabulaciones)
                    texto = System.Text.RegularExpressions.Regex.Replace(texto, @"[^\u0009\u000A\u000D\u0020-\u007E\u00A0-\u00FF]", "");
                    rtxtCodigo.SelectedText = texto;
                }
            }
        }

        private void RtxtCodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir Backspace, Enter y Tab
            if (e.KeyChar == 8 || e.KeyChar == 13 || e.KeyChar == 9) return;
            // Permitir teclas de control estándar (Copy/Paste shortcuts se manejan en KeyDown, pero los caracteres ASCII de control se deben permitir si son de atajos)
            if (char.IsControl(e.KeyChar)) return;
            // Bloquear caracteres fuera del rango ASCII normal/extendido básico (bloquea emojis, símbolos raros)
            if (e.KeyChar < 32 || e.KeyChar > 255)
            {
                e.Handled = true;
            }
        }
    }
}
