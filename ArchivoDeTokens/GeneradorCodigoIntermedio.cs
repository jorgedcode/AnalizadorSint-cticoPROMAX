using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ArchivoDeTokens
{
    public class TokenIntermedio
    {
        public string Token { get; set; }        // Ej: IDENT1, CNU, OA1, opa, PR11...
        public string TokenIndexado { get; set; }   // Ej: ID01, CE01, OA01, ORAS...
        public string Lexema { get; set; }       // Ej: @x, 24, +, =, SI...
        public int Linea { get; set; }
        public bool EsTemporal { get; set; }
    }

    public class ConstanteIntermedia
    {
        public int Indice { get; set; }
        public string CodigoToken { get; set; }  // CE01, CE02...
        public string Valor { get; set; }        // 24, 10, "Hola"...
        public string TipoDato { get; set; }     // COMP, FLOT, CAD, CAR, LOGI
    }

    public class ConversionNotacionInfo
    {
        public int Linea { get; set; }
        public string TipoInstruccion { get; set; }
        public string InfijaFuente { get; set; }
        public string InfijaTokens { get; set; }
        public string PrefijaFuente { get; set; }
        public string PrefijaTokens { get; set; }
        public string PostfijaFuente { get; set; }
        public string PostfijaTokens { get; set; }
    }

    public class RegistroTriplo
    {
        public int Numero { get; set; }
        public string GrupoTabla { get; set; }       // "Triplo Principal", "Triplo TRTRUE", "Triplo TRFALSE", "Triplo NOCUE", etc.
        public string DatoObjeto { get; set; }
        public string DatoFuente { get; set; }
        public string Operador { get; set; }
        public string DatoObjetoToken { get; set; }
        public string DatoFuenteToken { get; set; }
        public string OperadorToken { get; set; }
        public string Descripcion { get; set; }
    }

    public class RegistroCuadruplo
    {
        public int Numero { get; set; }
        public string GrupoTabla { get; set; }       // "Cuádruplo Principal", "Cuádruplo CUTR", "Cuádruplo CUFA", "Cuádruplo NOTR", etc.
        public string DatoObjeto { get; set; }
        public string DatoFuente1 { get; set; }
        public string DatoFuente2 { get; set; }
        public string Operacion { get; set; }
        public string DatoObjetoToken { get; set; }
        public string DatoFuente1Token { get; set; }
        public string DatoFuente2Token { get; set; }
        public string OperacionToken { get; set; }
        public string Descripcion { get; set; }
    }

    public class ResultadoCodigoIntermedio
    {
        public List<ConversionNotacionInfo> Notaciones { get; set; } = new List<ConversionNotacionInfo>();
        public List<ConstanteIntermedia> TablaConstantes { get; set; } = new List<ConstanteIntermedia>();
        public List<RegistroTriplo> Triplos { get; set; } = new List<RegistroTriplo>();
        public List<RegistroCuadruplo> Cuadruplos { get; set; } = new List<RegistroCuadruplo>();
        public string ProgramaTokensConPost { get; set; }
        public string TrazaEsquemaP1P6 { get; set; }
        public string CodigoP { get; set; }
        public string CodigoEnsamblador { get; set; }
        public string ResumenCompleto { get; set; }
    }

    public class GeneradorCodigoIntermedio
    {
        private readonly List<Form1.TokenSintactico> _tokens;
        private readonly List<Simbolo> _simbolos;
        private readonly Dictionary<string, string> _palabrasReservadas;
        private readonly List<ConstanteIntermedia> _constantes = new List<ConstanteIntermedia>();
        private readonly Dictionary<string, string> _mapaConstanteToken = new Dictionary<string, string>();

        private int _puntero = 0;
        private int _contadorSubtablas = 0;
        private int _contadorEtiquetasAsm = 1;

        public GeneradorCodigoIntermedio(
            List<Form1.TokenSintactico> tokens,
            List<Simbolo> simbolos,
            Dictionary<string, string> palabrasReservadas)
        {
            _tokens = tokens ?? new List<Form1.TokenSintactico>();
            _simbolos = simbolos ?? new List<Simbolo>();
            _palabrasReservadas = palabrasReservadas ?? new Dictionary<string, string>();
        }

        public ResultadoCodigoIntermedio GenerarTodo()
        {
            ResultadoCodigoIntermedio res = new ResultadoCodigoIntermedio();
            _constantes.Clear();
            _mapaConstanteToken.Clear();
            _puntero = 0;
            _contadorSubtablas = 0;
            _contadorEtiquetasAsm = 1;

            List<TokenIntermedio> tokensIntermedios = PrepararTokensIntermedios();
            res.TablaConstantes = _constantes.ToList();

            StringBuilder sbTrazaP1P6 = new StringBuilder();
            StringBuilder sbCodigoP = new StringBuilder();
            StringBuilder sbAsm = new StringBuilder();
            StringBuilder sbPostLines = new StringBuilder();

            sbAsm.AppendLine("; ==========================================================");
            sbAsm.AppendLine("; ESTIMADO EN LENGUAJE ENSAMBLADOR (8086) ");
            sbAsm.AppendLine("; ==========================================================");
            sbAsm.AppendLine(".MODEL SMALL");
            sbAsm.AppendLine(".STACK 100H");
            sbAsm.AppendLine(".DATA");
            foreach (var sim in _simbolos.Where(s => !string.IsNullOrEmpty(s.Nombre)))
            {
                string nombreLimpio = sim.Nombre.TrimStart('@');
                sbAsm.AppendLine($"    {nombreLimpio,-12} DW ? \t; {sim.Tipo} ({sim.Ambito}) Valor={sim.Valor}");
            }
            sbAsm.AppendLine(".CODE");
            sbAsm.AppendLine("MAIN PROC");

            sbCodigoP.AppendLine("; ==========================================================");
            sbCodigoP.AppendLine("; REPRESENTACIÓN EN CÓDIGO P (MÁQUINA DE PILA)");
            sbCodigoP.AppendLine("; ==========================================================");

            // Generar archivo de tokens con delimitadores POST
            res.ProgramaTokensConPost = GenerarArchivoTokensConPost(tokensIntermedios);

            // Recorrer el programa para generar Notaciones, P1-P6, Triplos, Cuádruplos, Código P y Ensamblador
            _puntero = 0;
            if (TokenActual(tokensIntermedios)?.Token == "PR1")
            {
                _puntero++;
            }

            ProcesarBloqueInstrucciones(
                tokensIntermedios,
                "Triplo Principal",
                "Cuádruplo Principal",
                res,
                sbTrazaP1P6,
                sbCodigoP,
                sbAsm);

            // Agregar FIN al Triplo Principal y Cuádruplo Principal si no terminaron en FIN
            if (!res.Triplos.Any(t => t.GrupoTabla == "Triplo Principal" && t.DatoObjeto == "FIN"))
            {
                int numT = ContarEnGrupo(res.Triplos, "Triplo Principal") + 1;
                res.Triplos.Add(new RegistroTriplo
                {
                    Numero = numT,
                    GrupoTabla = "Triplo Principal",
                    DatoObjeto = "FIN",
                    DatoFuente = "",
                    Operador = "",
                    DatoObjetoToken = "PR2",
                    DatoFuenteToken = "",
                    OperadorToken = "",
                    Descripcion = "Fin del bloque principal de código intermedio"
                });
            }

            if (!res.Cuadruplos.Any(c => c.GrupoTabla == "Cuádruplo Principal" && c.DatoObjeto == "FIN"))
            {
                int numC = ContarEnGrupo(res.Cuadruplos, "Cuádruplo Principal") + 1;
                res.Cuadruplos.Add(new RegistroCuadruplo
                {
                    Numero = numC,
                    GrupoTabla = "Cuádruplo Principal",
                    DatoObjeto = "FIN",
                    DatoFuente1 = "",
                    DatoFuente2 = "",
                    Operacion = "",
                    DatoObjetoToken = "PR2",
                    DatoFuente1Token = "",
                    DatoFuente2Token = "",
                    OperacionToken = "",
                    Descripcion = "Fin del bloque principal de código intermedio"
                });
            }

            sbCodigoP.AppendLine("    HLT              ; Fin de ejecución de máquina P");
            sbAsm.AppendLine("    INT 20H          ; Fin del programa");
            sbAsm.AppendLine("MAIN ENDP");
            sbAsm.AppendLine("END MAIN");

            res.TrazaEsquemaP1P6 = sbTrazaP1P6.ToString();
            res.CodigoP = sbCodigoP.ToString();
            res.CodigoEnsamblador = sbAsm.ToString();
            res.ResumenCompleto = ConstruirResumenTexto(res);

            return res;
        }

        private List<TokenIntermedio> PrepararTokensIntermedios()
        {
            List<TokenIntermedio> lista = new List<TokenIntermedio>();
            foreach (var t in _tokens)
            {
                string tok = t.Valor;
                string lex = t.Lexema;
                string tokIndexado = tok;

                if (tok.StartsWith("IDENT"))
                {
                    int numId = 1;
                    int.TryParse(tok.Substring(5), out numId);
                    var sim = _simbolos.FirstOrDefault(s => s.Num == numId);
                    lex = sim != null ? sim.Nombre : tok;
                    tokIndexado = $"ID{numId:D2}";
                }
                else if (tok == "CNU" || tok == "CN" || tok == "CAD" || tok == "CAR" || tok.StartsWith("cad") || tok.StartsWith("car"))
                {
                    if (string.IsNullOrEmpty(lex)) lex = tok;
                    string tipoConst = "COMP";
                    if (tok == "CNU" || tok == "CN")
                        tipoConst = lex.Contains(".") ? "FLOT" : "COMP";
                    else if (tok == "CAD" || tok.StartsWith("cad"))
                        tipoConst = "CAD";
                    else if (tok == "CAR" || tok.StartsWith("car"))
                        tipoConst = "CAR";

                    if (!_mapaConstanteToken.TryGetValue(lex, out string codCe))
                    {
                        int idx = _constantes.Count + 1;
                        codCe = $"CE{idx:D2}";
                        _mapaConstanteToken[lex] = codCe;
                        _constantes.Add(new ConstanteIntermedia
                        {
                            Indice = idx,
                            CodigoToken = codCe,
                            Valor = lex,
                            TipoDato = tipoConst
                        });
                    }
                    tokIndexado = codCe;
                }
                else if (tok == "PR16")
                {
                    lex = "LEG";
                    tokIndexado = "PR16";
                }
                else if (tok == "PR17")
                {
                    lex = "MENT";
                    tokIndexado = "PR17";
                }
                else if (tok == "opa" || tok == "OPA" || tok == "OPAS")
                {
                    lex = "=";
                    tokIndexado = "opa";
                }
                else if (tok == "OR1") { lex = ">"; tokIndexado = "OR1"; }
                else if (tok == "OR2") { lex = ">="; tokIndexado = "OR2"; }
                else if (tok == "OR3") { lex = "<"; tokIndexado = "OR3"; }
                else if (tok == "OR4") { lex = "<="; tokIndexado = "OR4"; }
                else if (tok == "OR5") { lex = "><"; tokIndexado = "OR5"; }
                else if (tok == "OR6") { lex = "=="; tokIndexado = "OR6"; }
                else if (tok == "OL1" || tok == "PR20") { lex = "TMB"; tokIndexado = "OL1"; }
                else if (tok == "OL2" || tok == "PR22") { lex = "NAH"; tokIndexado = "OL2"; }
                else if (tok == "OL3" || tok == "PR21") { lex = "OLO"; tokIndexado = "OL3"; }
                else if (tok == "OA1") { lex = "+"; tokIndexado = "OA1"; }
                else if (tok == "OA2") { lex = "-"; tokIndexado = "OA2"; }
                else if (tok == "OA3") { lex = "*"; tokIndexado = "OA3"; }
                else if (tok == "OA4") { lex = "/"; tokIndexado = "OA4"; }
                else if (tok == "OA5" || tok == "PR6" || tok == "PR06") { lex = "^"; tokIndexado = "OA5"; }
                else if (tok == "FDL") { lex = "~"; tokIndexado = "FDL"; }
                else if (_palabrasReservadas.TryGetValue(tok, out string prLex))
                {
                    lex = prLex;
                }
                else
                {
                    lex = tok;
                }

                lista.Add(new TokenIntermedio
                {
                    Token = tok,
                    TokenIndexado = tokIndexado,
                    Lexema = lex,
                    Linea = t.Linea
                });
            }
            return lista;
        }

        private TokenIntermedio TokenActual(List<TokenIntermedio> lista)
        {
            return _puntero < lista.Count ? lista[_puntero] : null;
        }

        private TokenIntermedio TokenEn(List<TokenIntermedio> lista, int idx)
        {
            return (idx >= 0 && idx < lista.Count) ? lista[idx] : null;
        }

        private static bool EsTipoDatoToken(string t)
        {
            return t == "PR3" || t == "PR03" || t == "PR4" || t == "PR04" ||
                   t == "PR5" || t == "PR05" || t == "PR15" || t == "PR18" || t == "PR19";
        }

        private static bool EsOperadorExpresion(string t)
        {
            return t == "opa" || t == "OPA" || t == "OPAS" ||
                   t == "OA1" || t == "OA2" || t == "OA3" || t == "OA4" || t == "OA5" || t == "PR6" || t == "PR06" ||
                   t == "OR1" || t == "OR2" || t == "OR3" || t == "OR4" || t == "OR5" || t == "OR6" || t == "OPR" ||
                   t == "OL1" || t == "OL2" || t == "OL3" || t == "OPL" || t == "PR20" || t == "PR21" || t == "PR22";
        }

        private static int JerarquiaOperador(string t)
        {
            switch (t)
            {
                case "OL2":
                case "PR22":
                case "OA5":
                case "PR6":
                case "PR06":
                    return 6; // Negación unaria NAH y Potencia ^ (ALA)
                case "OA3":
                case "OA4":
                    return 5; // * , /
                case "OA1":
                case "OA2":
                    return 4; // + , -
                case "OR1":
                case "OR2":
                case "OR3":
                case "OR4":
                case "OR5":
                case "OR6":
                case "OPR":
                    return 3; // > , >= , < , <= , >< , ==
                case "OL1":
                case "PR20":
                    return 2; // TMB (AND)
                case "OL3":
                case "PR21":
                case "OPL":
                    return 1; // OLO (OR)
                case "opa":
                case "OPA":
                case "OPAS":
                    return 0; // =
                default:
                    return -1;
            }
        }

        private static bool EsOperandoToken(TokenIntermedio tk)
        {
            if (tk == null) return false;
            if (tk.EsTemporal) return true;
            string t = tk.Token;
            return t.StartsWith("IDENT") || t == "ID" ||
                   t == "CNU" || t == "CN" || t == "CAD" || t == "CAR" ||
                   t.StartsWith("cad") || t.StartsWith("car") ||
                   t == "PR16" || t == "PR17" ||
                   t.StartsWith("CALL_");
        }

        /// <summary>
        /// Compacta llamadas a función @f ( a , b ) en un operando atómico para las conversiones de notación.
        /// </summary>
        private List<TokenIntermedio> CompactarLlamadasEnExpresion(List<TokenIntermedio> expr)
        {
            List<TokenIntermedio> salida = new List<TokenIntermedio>();
            int i = 0;
            while (i < expr.Count)
            {
                if (expr[i].Token.StartsWith("IDENT") && i + 1 < expr.Count && expr[i + 1].Token == "ce07")
                {
                    string nombreFn = expr[i].Lexema;
                    string tokFn = expr[i].Token;
                    int linea = expr[i].Linea;
                    int nivel = 0;
                    int j = i + 1;
                    List<string> lexInternos = new List<string>();
                    List<string> tokInternos = new List<string>();
                    while (j < expr.Count)
                    {
                        if (expr[j].Token == "ce07") nivel++;
                        else if (expr[j].Token == "ce08")
                        {
                            nivel--;
                            if (nivel == 0)
                            {
                                lexInternos.Add(")");
                                tokInternos.Add("ce08");
                                j++;
                                break;
                            }
                        }
                        lexInternos.Add(expr[j].Lexema);
                        tokInternos.Add(expr[j].TokenIndexado);
                        j++;
                    }
                    salida.Add(new TokenIntermedio
                    {
                        Token = "CALL_" + tokFn,
                        TokenIndexado = tokFn + "(" + string.Join("", tokInternos.Skip(1).Take(Math.Max(0, tokInternos.Count - 2))) + ")",
                        Lexema = nombreFn + string.Join("", lexInternos),
                        Linea = linea
                    });
                    i = j;
                }
                else
                {
                    salida.Add(expr[i]);
                    i++;
                }
            }
            return salida;
        }

        // =========================================================================
        // CONVERSIÓN DE NOTACIÓN INFIJA A POSTFIJA
        // =========================================================================
        public List<TokenIntermedio> ConvertirInfijaAPostfija(List<TokenIntermedio> entrada)
        {
            List<TokenIntermedio> compacta = CompactarLlamadasEnExpresion(entrada);
            List<TokenIntermedio> salida = new List<TokenIntermedio>();
            Stack<TokenIntermedio> pila = new Stack<TokenIntermedio>();

            for (int i = 0; i < compacta.Count; i++)
            {
                var tk = compacta[i];
                if (EsOperandoToken(tk))
                {
                    salida.Add(tk);
                }
                else if (tk.Token == "ce07") // '('
                {
                    // se extrae la subcadena hasta ')' y se invoca recursivamente
                    int nivel = 1;
                    int j = i + 1;
                    List<TokenIntermedio> sub = new List<TokenIntermedio>();
                    while (j < compacta.Count && nivel > 0)
                    {
                        if (compacta[j].Token == "ce07") nivel++;
                        else if (compacta[j].Token == "ce08") nivel--;
                        if (nivel > 0) sub.Add(compacta[j]);
                        j++;
                    }
                    var postSub = ConvertirInfijaAPostfija(sub);
                    salida.AddRange(postSub);
                    i = j - 1;
                }
                else if (EsOperadorExpresion(tk.Token))
                {
                    int jc = JerarquiaOperador(tk.Token);
                    while (pila.Count > 0)
                    {
                        int ja = JerarquiaOperador(pila.Peek().Token);
                        // Si el operador en la pila tiene mayor o igual jerarquía (salvo asignación y unario derecho)
                        bool asociativoDerecha = (tk.Token == "opa" || tk.Token == "OPA" || tk.Token == "OL2" || tk.Token == "PR22");
                        if ((!asociativoDerecha && ja >= jc) || (asociativoDerecha && ja > jc))
                        {
                            salida.Add(pila.Pop());
                        }
                        else
                        {
                            break;
                        }
                    }
                    pila.Push(tk);
                }
            }

            while (pila.Count > 0)
            {
                salida.Add(pila.Pop());
            }

            return salida;
        }

        // =========================================================================
        // CONVERSIÓN DE NOTACIÓN INFIJA A PREFIJA (POLACA)
        // =========================================================================
        private class NodoAuxiliarNotacion
        {
            public TokenIntermedio Token { get; set; }
            public NodoAuxiliarNotacion Izq { get; set; }
            public NodoAuxiliarNotacion Der { get; set; }
            public bool EsUnario { get; set; }
        }

        public List<TokenIntermedio> ConvertirInfijaAPrefija(List<TokenIntermedio> entrada)
        {
            // Construimos el árbol de sintaxis desde la postfija y lo recorremos en Preorden (Raíz - Izquierdo - Derecho)
            // Recorrido en notación polaca: w=x+y+24-z -> = w - + + x y 24 z
            List<TokenIntermedio> postfija = ConvertirInfijaAPostfija(entrada);
            Stack<NodoAuxiliarNotacion> pila = new Stack<NodoAuxiliarNotacion>();

            foreach (var tk in postfija)
            {
                if (EsOperandoToken(tk))
                {
                    pila.Push(new NodoAuxiliarNotacion { Token = tk });
                }
                else if (tk.Token == "OL2" || tk.Token == "PR22")
                {
                    var op1 = pila.Count > 0 ? pila.Pop() : null;
                    pila.Push(new NodoAuxiliarNotacion { Token = tk, Izq = op1, EsUnario = true });
                }
                else if (EsOperadorExpresion(tk.Token))
                {
                    var der = pila.Count > 0 ? pila.Pop() : null;
                    var izq = pila.Count > 0 ? pila.Pop() : null;
                    pila.Push(new NodoAuxiliarNotacion { Token = tk, Izq = izq, Der = der });
                }
            }

            List<TokenIntermedio> prefija = new List<TokenIntermedio>();
            if (pila.Count > 0)
            {
                RecorrerPreorden(pila.Pop(), prefija);
            }
            return prefija;
        }

        private void RecorrerPreorden(NodoAuxiliarNotacion nodo, List<TokenIntermedio> salida)
        {
            if (nodo == null) return;
            salida.Add(nodo.Token);
            RecorrerPreorden(nodo.Izq, salida);
            if (!nodo.EsUnario)
            {
                RecorrerPreorden(nodo.Der, salida);
            }
        }

        // =========================================================================
        // DELIMITADORES BANDERA POST ... POST
        // =========================================================================
        private string GenerarArchivoTokensConPost(List<TokenIntermedio> tokens)
        {
            StringBuilder sb = new StringBuilder();
            var porLinea = tokens.GroupBy(t => t.Linea).OrderBy(g => g.Key);

            foreach (var grupo in porLinea)
            {
                List<TokenIntermedio> lineaToks = grupo.ToList();
                if (lineaToks.Count == 0) continue;

                // Detectar si la línea contiene una asignación, declaración con asignación, condición en SI/MTS/CICLO
                string primera = lineaToks[0].Token;

                if (primera == "PR7" || primera == "PR07")
                {
                    // Ej: CICLO ( COMP @i = 1 ; @i < 100 ; @i = @i + 1 ) {
                    int idxAb = lineaToks.FindIndex(t => t.Token == "ce07");
                    int idxCe = lineaToks.FindLastIndex(t => t.Token == "ce08");
                    if (idxAb >= 0 && idxCe > idxAb)
                    {
                        var internos = lineaToks.Skip(idxAb + 1).Take(idxCe - idxAb - 1).ToList();
                        var segmentos = new List<List<TokenIntermedio>>();
                        var segActual = new List<TokenIntermedio>();
                        foreach (var tk in internos)
                        {
                            if (tk.Token == "ce18" || tk.Token == "ce03")
                            {
                                segmentos.Add(segActual);
                                segActual = new List<TokenIntermedio>();
                            }
                            else
                            {
                                segActual.Add(tk);
                            }
                        }
                        segmentos.Add(segActual);

                        sb.Append($"Línea {grupo.Key:D2}: {primera}");
                        for (int s = 0; s < segmentos.Count; s++)
                        {
                            var seg = segmentos[s];
                            if (s == 0 && seg.Count > 0 && (seg[0].Token == "PR4" || seg[0].Token == "PR04"))
                            {
                                var postSeg = ConvertirInfijaAPostfija(seg.Skip(1).ToList());
                                sb.Append($" {seg[0].Token} POST {string.Join(" ", postSeg.Select(x => x.Token))} POST");
                            }
                            else
                            {
                                var postSeg = ConvertirInfijaAPostfija(seg);
                                sb.Append($" POST {string.Join(" ", postSeg.Select(x => x.Token))} POST");
                            }
                            if (s < segmentos.Count - 1) sb.Append(" ce18");
                        }
                        for (int k = idxCe + 1; k < lineaToks.Count; k++)
                        {
                            sb.Append(" " + lineaToks[k].Token);
                        }
                        sb.AppendLine();
                        continue;
                    }
                }
                else if (primera == "PR11" || primera == "PR8" || primera == "PR08")
                {
                    // Ej: SI ( CONDIC ) {  -> PR11 POST <condic_postfija> POST ce09
                    int idxAb = lineaToks.FindIndex(t => t.Token == "ce07");
                    int idxCe = lineaToks.FindLastIndex(t => t.Token == "ce08");
                    if (idxAb >= 0 && idxCe > idxAb)
                    {
                        var condTokens = lineaToks.Skip(idxAb + 1).Take(idxCe - idxAb - 1).ToList();
                        var postCond = ConvertirInfijaAPostfija(condTokens);
                        sb.Append($"Línea {grupo.Key:D2}: {primera} POST {string.Join(" ", postCond.Select(x => x.Token))} POST");
                        for (int k = idxCe + 1; k < lineaToks.Count; k++)
                        {
                            sb.Append(" " + lineaToks[k].Token);
                        }
                        sb.AppendLine();
                        continue;
                    }
                }
                else if (lineaToks.Any(t => t.Token == "opa" || t.Token == "OPA" || t.Token == "OPAS") && primera != "PR7" && primera != "PR07")
                {
                    // Declaración con '=' o asignación directa: convertir desde el ID antes del '=' hasta antes de FDL
                    int idxOpa = lineaToks.FindIndex(t => t.Token == "opa" || t.Token == "OPA" || t.Token == "OPAS");
                    int idxInicioExpr = Math.Max(0, idxOpa - 1);
                    int idxFinExpr = lineaToks.FindIndex(t => t.Token == "FDL");
                    if (idxFinExpr < 0) idxFinExpr = lineaToks.Count;

                    List<string> prefijoLinea = lineaToks.Take(idxInicioExpr).Select(x => x.Token).ToList();
                    var exprTokens = lineaToks.Skip(idxInicioExpr).Take(idxFinExpr - idxInicioExpr).ToList();
                    var postExpr = ConvertirInfijaAPostfija(exprTokens);

                    sb.Append($"Línea {grupo.Key:D2}: ");
                    if (prefijoLinea.Count > 0) sb.Append(string.Join(" ", prefijoLinea) + " ");
                    sb.Append($"POST {string.Join(" ", postExpr.Select(x => x.Token))} POST");
                    if (idxFinExpr < lineaToks.Count) sb.Append(" FDL");
                    sb.AppendLine();
                    continue;
                }
                else if (primera == "PR28" && lineaToks.Count > 2)
                {
                    // DEVO expr FDL
                    int idxFinExpr = lineaToks.FindIndex(t => t.Token == "FDL");
                    if (idxFinExpr < 0) idxFinExpr = lineaToks.Count;
                    var exprTokens = lineaToks.Skip(1).Take(idxFinExpr - 1).ToList();
                    var postExpr = ConvertirInfijaAPostfija(exprTokens);
                    sb.AppendLine($"Línea {grupo.Key:D2}: PR28 POST {string.Join(" ", postExpr.Select(x => x.Token))} POST FDL");
                    continue;
                }

                sb.AppendLine($"Línea {grupo.Key:D2}: {string.Join(" ", lineaToks.Select(x => x.Token))}");
            }

            return sb.ToString();
        }

        // =========================================================================
        // RECORRIDO ESTRUCTURAL DEL PROGRAMA PARA GENERAR TRIPLOS Y CUÁDRUPLOS
        // =========================================================================
        private void ProcesarBloqueInstrucciones(
            List<TokenIntermedio> lista,
            string grupoTriplo,
            string grupoCuadruplo,
            ResultadoCodigoIntermedio res,
            StringBuilder sbTrazaP1P6,
            StringBuilder sbCodigoP,
            StringBuilder sbAsm)
        {
            while (_puntero < lista.Count)
            {
                string t = TokenActual(lista)?.Token;
                if (t == null || t == "PR2" || t == "ce10" || t == "PR10")
                {
                    break;
                }

                ProcesarInstruccion(lista, grupoTriplo, grupoCuadruplo, res, sbTrazaP1P6, sbCodigoP, sbAsm);
            }
        }

        private void ProcesarInstruccion(
            List<TokenIntermedio> lista,
            string grupoTriplo,
            string grupoCuadruplo,
            ResultadoCodigoIntermedio res,
            StringBuilder sbTrazaP1P6,
            StringBuilder sbCodigoP,
            StringBuilder sbAsm)
        {
            var tk = TokenActual(lista);
            if (tk == null) return;
            string t = tk.Token;

            // Saltar llaves o FDL sueltos si existieran
            if (t == "FDL" || t == "ce09")
            {
                _puntero++;
                return;
            }

            // 1. Declaraciones de variables (NVO, COMP, FLOT, LOGI, MTX, PTX)
            if (EsTipoDatoToken(t))
            {
                ProcesarDeclaracionOAsignacion(lista, true, grupoTriplo, grupoCuadruplo, res, sbTrazaP1P6, sbCodigoP, sbAsm);
            }
            // 2. Asignación o llamada a función
            else if (t.StartsWith("IDENT") || t == "ID")
            {
                var sig = TokenEn(lista, _puntero + 1);
                if (sig != null && sig.Token == "ce07")
                {
                    ProcesarLlamadaFuncionSuelta(lista, grupoTriplo, grupoCuadruplo, res, sbCodigoP, sbAsm);
                }
                else
                {
                    ProcesarDeclaracionOAsignacion(lista, false, grupoTriplo, grupoCuadruplo, res, sbTrazaP1P6, sbCodigoP, sbAsm);
                }
            }
            // 3. Estructura de Selección SI / SINO 
            else if (t == "PR11")
            {
                ProcesarSeleccionSiSino(lista, grupoTriplo, grupoCuadruplo, res, sbTrazaP1P6, sbCodigoP, sbAsm);
            }
            // 4. Estructura de Iteración CICLO (PARA)
            else if (t == "PR7" || t == "PR07")
            {
                ProcesarCicloPara(lista, grupoTriplo, grupoCuadruplo, res, sbTrazaP1P6, sbCodigoP, sbAsm);
            }
            // 5. Estructura de Iteración MTS (MIENTRAS) 
            else if (t == "PR8" || t == "PR08")
            {
                ProcesarCicloMientras(lista, grupoTriplo, grupoCuadruplo, res, sbTrazaP1P6, sbCodigoP, sbAsm);
            }
            // 6. Estructura de Iteración VE - MTS (HAZ-MIENTRAS) 
            else if (t == "PR9" || t == "PR09")
            {
                ProcesarCicloHazMientras(lista, grupoTriplo, grupoCuadruplo, res, sbTrazaP1P6, sbCodigoP, sbAsm);
            }
            // 7. Entrada VIENE (PR13) y Salida VA (PR14)
            else if (t == "PR13" || t == "PR14")
            {
                ProcesarEntradaSalida(lista, grupoTriplo, grupoCuadruplo, res, sbTrazaP1P6, sbCodigoP, sbAsm);
            }
            // 8. Declaración de Función ACTIV (PR26)
            else if (t == "PR26")
            {
                ProcesarFuncionActiv(lista, res, sbTrazaP1P6, sbCodigoP, sbAsm);
            }
            // 9. Sentencia de Retorno DEVO (PR28)
            else if (t == "PR28")
            {
                ProcesarRetornoDevo(lista, grupoTriplo, grupoCuadruplo, res, sbTrazaP1P6, sbCodigoP, sbAsm);
            }
            // 10. Selección múltiple NINT / CASO / LVC (PR23)
            else if (t == "PR23")
            {
                ProcesarSwitchNint(lista, grupoTriplo, grupoCuadruplo, res, sbTrazaP1P6, sbCodigoP, sbAsm);
            }
            else
            {
                _puntero++;
            }
        }

        // =========================================================================
        // EXPRESIONES E INSTRUCCIONES DE ASIGNACIÓN
        // =========================================================================
        private void ProcesarDeclaracionOAsignacion(
            List<TokenIntermedio> lista,
            bool tienePalabraTipo,
            string grupoTriplo,
            string grupoCuadruplo,
            ResultadoCodigoIntermedio res,
            StringBuilder sbTrazaP1P6,
            StringBuilder sbCodigoP,
            StringBuilder sbAsm)
        {
            int linea = TokenActual(lista).Linea;
            if (tienePalabraTipo)
            {
                _puntero++; // Consumir PR4 (COMP), PR5 (FLOT), PR15 (LOGI), etc.
            }

            List<TokenIntermedio> exprTokens = new List<TokenIntermedio>();
            while (_puntero < lista.Count && lista[_puntero].Token != "FDL")
            {
                exprTokens.Add(lista[_puntero]);
                _puntero++;
            }
            if (_puntero < lista.Count && lista[_puntero].Token == "FDL") _puntero++;

            // Si fue solo declaración sin asignación (ej: COMP @x ~)
            if (!exprTokens.Any(x => x.Token == "opa" || x.Token == "OPA" || x.Token == "OPAS"))
            {
                return;
            }

            RegistrarYReducirExpresionP1P6(
                exprTokens,
                linea,
                tienePalabraTipo ? "Declaración con Asignación" : "Asignación",
                grupoTriplo,
                grupoCuadruplo,
                res,
                sbTrazaP1P6,
                sbCodigoP,
                sbAsm);
        }

        private void RegistrarYReducirExpresionP1P6(
            List<TokenIntermedio> exprInfija,
            int linea,
            string tipoInstr,
            string grupoTriplo,
            string grupoCuadruplo,
            ResultadoCodigoIntermedio res,
            StringBuilder sbTrazaP1P6,
            StringBuilder sbCodigoP,
            StringBuilder sbAsm)
        {
            var postfija = ConvertirInfijaAPostfija(exprInfija);
            var prefija = ConvertirInfijaAPrefija(exprInfija);

            string infFuente = string.Join(" ", exprInfija.Select(x => x.Lexema));
            string infTokens = string.Join(" ", exprInfija.Select(x => x.Token));
            string preFuente = string.Join(" ", prefija.Select(x => x.Lexema));
            string preTokens = string.Join(" ", prefija.Select(x => x.Token));
            string postFuente = string.Join(" ", postfija.Select(x => x.Lexema));
            string postTokens = string.Join(" ", postfija.Select(x => x.Token));

            res.Notaciones.Add(new ConversionNotacionInfo
            {
                Linea = linea,
                TipoInstruccion = tipoInstr,
                InfijaFuente = infFuente,
                InfijaTokens = infTokens,
                PrefijaFuente = preFuente,
                PrefijaTokens = preTokens,
                PostfijaFuente = postFuente,
                PostfijaTokens = postTokens
            });

            // Generar Código P para la expresión postfija
            GenerarCodigoPDesdePostfija(postfija, linea, sbCodigoP);

            // Esquema de generación paso a paso (Algoritmo P1 a P6)
            sbTrazaP1P6.AppendLine("================================================================================");
            sbTrazaP1P6.AppendLine($"LÍNEA {linea} ({tipoInstr}): {infFuente}");
            sbTrazaP1P6.AppendLine($"  • Notación Infija   : {infFuente}   [En tokens: {infTokens}]");
            sbTrazaP1P6.AppendLine($"  • Notación Prefija  : {preFuente}   [En tokens: {preTokens}]");
            sbTrazaP1P6.AppendLine($"  • Notación Postfija : {postFuente}   [En tokens: {postTokens}]");
            sbTrazaP1P6.AppendLine("--------------------------------------------------------------------------------");
            sbTrazaP1P6.AppendLine($"P1: Se asigna la expresión postfija a 'Cadena original':");
            sbTrazaP1P6.AppendLine($"    Cadena original = {postFuente}  (en tokens: {string.Join(" ", postfija.Select(x => x.TokenIndexado))})");

            // Si es una asignación simple sin operadores intermedios: @x = 10  (postfija: @x 10 =)
            if (postfija.Count == 3 && (postfija[2].Token == "opa" || postfija[2].Token == "OPA" || postfija[2].Token == "OPAS"))
            {
                var idDest = postfija[0];
                var valFte = postfija[1];
                var opAsig = postfija[2];

                int numT = ContarEnGrupo(res.Triplos, grupoTriplo) + 1;
                res.Triplos.Add(new RegistroTriplo
                {
                    Numero = numT,
                    GrupoTabla = grupoTriplo,
                    DatoObjeto = "T1",
                    DatoFuente = valFte.Lexema,
                    Operador = "=",
                    DatoObjetoToken = "TE01",
                    DatoFuenteToken = valFte.Token,
                    OperadorToken = opAsig.Token,
                    Descripcion = $"Asigna '{valFte.Lexema}' a la variable temporal T1"
                });
                res.Triplos.Add(new RegistroTriplo
                {
                    Numero = numT + 1,
                    GrupoTabla = grupoTriplo,
                    DatoObjeto = idDest.Lexema,
                    DatoFuente = "T1",
                    Operador = "=",
                    DatoObjetoToken = idDest.Token,
                    DatoFuenteToken = "TE01",
                    OperadorToken = opAsig.Token,
                    Descripcion = $"Asigna la variable temporal T1 al identificador '{idDest.Lexema}'"
                });

                int numC = ContarEnGrupo(res.Cuadruplos, grupoCuadruplo) + 1;
                res.Cuadruplos.Add(new RegistroCuadruplo
                {
                    Numero = numC,
                    GrupoTabla = grupoCuadruplo,
                    DatoObjeto = idDest.Lexema,
                    DatoFuente1 = valFte.Lexema,
                    DatoFuente2 = "",
                    Operacion = "=",
                    DatoObjetoToken = idDest.Token,
                    DatoFuente1Token = valFte.Token,
                    DatoFuente2Token = "",
                    OperacionToken = opAsig.Token,
                    Descripcion = $"Asigna directamente '{valFte.Lexema}' al identificador '{idDest.Lexema}'"
                });

                sbTrazaP1P6.AppendLine("  Iteración 1 (Asignación directa):");
                sbTrazaP1P6.AppendLine($"    P2/P3: Cadena auxiliar = {postFuente}");
                sbTrazaP1P6.AppendLine($"    P4   : Triplo -> (T1 = {valFte.Lexema}), ({idDest.Lexema} = T1) | Cuádruplo -> ({idDest.Lexema} = {valFte.Lexema})");
                sbTrazaP1P6.AppendLine($"    P6   : Fin de cadena.\r\n");

                sbAsm.AppendLine($"    ; Línea {linea}: {infFuente}");
                sbAsm.AppendLine($"    MOV AX, {valFte.Lexema.TrimStart('@')}\t\t; PONE [{valFte.Lexema}] EN AX");
                sbAsm.AppendLine($"    MOV {idDest.Lexema.TrimStart('@')}, AX\t\t; ALMACENA EL RESULTADO EN {idDest.Lexema}");
                return;
            }

            // Caso general: reducción iterativa P1..P6 sobre lista de trabajo
            List<TokenIntermedio> cadenaTrabajo = postfija.ToList();
            int iteracion = 1;
            int maxTempUsado = 1;

            sbAsm.AppendLine($"    ; Línea {linea}: {infFuente}");

            while (cadenaTrabajo.Count > 1)
            {
                int idxOp = cadenaTrabajo.FindIndex(t => !t.EsTemporal && EsOperadorExpresion(t.Token));
                if (idxOp < 0) break;

                var opToken = cadenaTrabajo[idxOp];
                bool esUnario = (opToken.Token == "OL2" || opToken.Token == "PR22");

                List<TokenIntermedio> cadAux1 = cadenaTrabajo.Take(idxOp + 1).ToList();
                sbTrazaP1P6.AppendLine($"\r\n  Iteración {iteracion}:");
                sbTrazaP1P6.AppendLine($"    P2: Cadena auxiliar   = {string.Join(" ", cadAux1.Select(x => x.Lexema))}  (en tokens: {string.Join(" ", cadAux1.Select(x => x.TokenIndexado))})");

                if (esUnario && idxOp >= 1)
                {
                    var opnd = cadenaTrabajo[idxOp - 1];
                    string nombreTemp = opnd.EsTemporal ? opnd.Lexema : "T1";
                    string tokenTemp = opnd.EsTemporal ? opnd.TokenIndexado : "TE01";

                    sbTrazaP1P6.AppendLine($"    P3: Cadena auxiliar 2 = {opnd.Lexema} {opToken.Lexema}  (en tokens: {opnd.TokenIndexado} {opToken.TokenIndexado})");

                    if (!opnd.EsTemporal)
                    {
                        int nT1 = ContarEnGrupo(res.Triplos, grupoTriplo) + 1;
                        res.Triplos.Add(new RegistroTriplo
                        {
                            Numero = nT1,
                            GrupoTabla = grupoTriplo,
                            DatoObjeto = nombreTemp,
                            DatoFuente = opnd.Lexema,
                            Operador = "=",
                            DatoObjetoToken = tokenTemp,
                            DatoFuenteToken = opnd.Token,
                            OperadorToken = "opa",
                            Descripcion = $"Asigna '{opnd.Lexema}' a la variable temporal {nombreTemp}"
                        });
                    }

                    int nT2 = ContarEnGrupo(res.Triplos, grupoTriplo) + 1;
                    res.Triplos.Add(new RegistroTriplo
                    {
                        Numero = nT2,
                        GrupoTabla = grupoTriplo,
                        DatoObjeto = nombreTemp,
                        DatoFuente = nombreTemp,
                        Operador = opToken.Lexema,
                        DatoObjetoToken = tokenTemp,
                        DatoFuenteToken = tokenTemp,
                        OperadorToken = opToken.Token,
                        Descripcion = $"Aplica negación lógica ({opToken.Lexema}) sobre {nombreTemp}"
                    });

                    int nC = ContarEnGrupo(res.Cuadruplos, grupoCuadruplo) + 1;
                    res.Cuadruplos.Add(new RegistroCuadruplo
                    {
                        Numero = nC,
                        GrupoTabla = grupoCuadruplo,
                        DatoObjeto = nombreTemp,
                        DatoFuente1 = opnd.Lexema,
                        DatoFuente2 = "",
                        Operacion = opToken.Lexema,
                        DatoObjetoToken = tokenTemp,
                        DatoFuente1Token = opnd.Token,
                        DatoFuente2Token = "",
                        OperacionToken = opToken.Token,
                        Descripcion = $"Aplica operador unario '{opToken.Lexema}' a '{opnd.Lexema}' en {nombreTemp}"
                    });

                    var nuevoTemp = new TokenIntermedio
                    {
                        Token = tokenTemp,
                        TokenIndexado = tokenTemp,
                        Lexema = nombreTemp,
                        Linea = linea,
                        EsTemporal = true
                    };
                    cadenaTrabajo.RemoveRange(idxOp - 1, 2);
                    cadenaTrabajo.Insert(idxOp - 1, nuevoTemp);
                }
                else if (idxOp >= 2)
                {
                    var op1 = cadenaTrabajo[idxOp - 2];
                    var op2 = cadenaTrabajo[idxOp - 1];

                    sbTrazaP1P6.AppendLine($"    P3: Cadena auxiliar 2 = {op1.Lexema} {op2.Lexema} {opToken.Lexema}  (en tokens: {op1.TokenIndexado} {op2.TokenIndexado} {opToken.TokenIndexado})");

                    if (opToken.Token == "opa" || opToken.Token == "OPA" || opToken.Token == "OPAS")
                    {
                        // Asignación final: w T1 =
                        int nT = ContarEnGrupo(res.Triplos, grupoTriplo) + 1;
                        res.Triplos.Add(new RegistroTriplo
                        {
                            Numero = nT,
                            GrupoTabla = grupoTriplo,
                            DatoObjeto = op1.Lexema,
                            DatoFuente = op2.Lexema,
                            Operador = "=",
                            DatoObjetoToken = op1.Token,
                            DatoFuenteToken = op2.Token,
                            OperadorToken = opToken.Token,
                            Descripcion = $"Se asigna la variable temporal {op2.Lexema} al identificador {op1.Lexema}"
                        });

                        int nC = ContarEnGrupo(res.Cuadruplos, grupoCuadruplo) + 1;
                        res.Cuadruplos.Add(new RegistroCuadruplo
                        {
                            Numero = nC,
                            GrupoTabla = grupoCuadruplo,
                            DatoObjeto = op1.Lexema,
                            DatoFuente1 = op2.Lexema,
                            DatoFuente2 = "",
                            Operacion = "=",
                            DatoObjetoToken = op1.Token,
                            DatoFuente1Token = op2.Token,
                            DatoFuente2Token = "",
                            OperacionToken = opToken.Token,
                            Descripcion = $"Se aplica el operador de asignación al identificador {op1.Lexema} con {op2.Lexema}"
                        });

                        sbAsm.AppendLine($"    MOV {op1.Lexema.TrimStart('@')}, AX\t\t; ALMACENA EL RESULTADO EN {op1.Lexema}");

                        sbTrazaP1P6.AppendLine($"    P4: Triplo -> ({op1.Lexema} | {op2.Lexema} | =) | Cuádruplo -> ({op1.Lexema} | {op2.Lexema} |  | {opToken.Token})");

                        cadenaTrabajo.RemoveRange(idxOp - 2, 3);
                        cadenaTrabajo.Insert(idxOp - 2, op1);
                    }
                    else
                    {
                        // Operación aritmética, relacional o lógica
                        string nombreTemp = "T1";
                        string tokenTemp = "TE01";

                        if (op1.EsTemporal)
                        {
                            nombreTemp = op1.Lexema;
                            tokenTemp = op1.TokenIndexado;
                        }
                        else if (cadenaTrabajo.Take(idxOp - 2).Any(x => x.EsTemporal))
                        {
                            maxTempUsado++;
                            nombreTemp = $"T{maxTempUsado}";
                            tokenTemp = $"TE{maxTempUsado:D2}";
                        }

                        if (!op1.EsTemporal)
                        {
                            // Primer registro del triplo: T1 = op1
                            int nT1 = ContarEnGrupo(res.Triplos, grupoTriplo) + 1;
                            res.Triplos.Add(new RegistroTriplo
                            {
                                Numero = nT1,
                                GrupoTabla = grupoTriplo,
                                DatoObjeto = nombreTemp,
                                DatoFuente = op1.Lexema,
                                Operador = "=",
                                DatoObjetoToken = tokenTemp,
                                DatoFuenteToken = op1.Token,
                                OperadorToken = "opa",
                                Descripcion = $"Asigna el valor de '{op1.Lexema}' a la variable temporal {nombreTemp}"
                            });
                            sbAsm.AppendLine($"    MOV AX, {op1.Lexema.TrimStart('@')}\t\t; PONE [{op1.Lexema}] EN AX");
                        }

                        // Segundo registro del triplo: T1 op op2
                        int nT2 = ContarEnGrupo(res.Triplos, grupoTriplo) + 1;
                        res.Triplos.Add(new RegistroTriplo
                        {
                            Numero = nT2,
                            GrupoTabla = grupoTriplo,
                            DatoObjeto = nombreTemp,
                            DatoFuente = op2.Lexema,
                            Operador = opToken.Lexema,
                            DatoObjetoToken = tokenTemp,
                            DatoFuenteToken = op2.Token,
                            OperadorToken = opToken.Token,
                            Descripcion = $"Se aplica '{opToken.Lexema}' a la variable temporal {nombreTemp} con '{op2.Lexema}'"
                        });

                        // Registro único en Cuádruplo: T1 | op1 | op2 | op
                        int nC = ContarEnGrupo(res.Cuadruplos, grupoCuadruplo) + 1;
                        res.Cuadruplos.Add(new RegistroCuadruplo
                        {
                            Numero = nC,
                            GrupoTabla = grupoCuadruplo,
                            DatoObjeto = nombreTemp,
                            DatoFuente1 = op1.Lexema,
                            DatoFuente2 = op2.Lexema,
                            Operacion = opToken.Lexema,
                            DatoObjetoToken = tokenTemp,
                            DatoFuente1Token = op1.Token,
                            DatoFuente2Token = op2.Token,
                            OperacionToken = opToken.Token,
                            Descripcion = $"Se aplica '{opToken.Lexema}' a '{op1.Lexema}' y '{op2.Lexema}', guardando en {nombreTemp}"
                        });

                        EmitirInstruccionAsmOperador(opToken.Token, op2.Lexema, sbAsm);

                        sbTrazaP1P6.AppendLine($"    P4: Triplo -> ({nombreTemp} | {op2.Lexema} | {opToken.Lexema}) | Cuádruplo -> ({nombreTemp} | {op1.Lexema} | {op2.Lexema} | {opToken.Token})");

                        var nuevoTemp = new TokenIntermedio
                        {
                            Token = tokenTemp,
                            TokenIndexado = tokenTemp,
                            Lexema = nombreTemp,
                            Linea = linea,
                            EsTemporal = true
                        };

                        cadenaTrabajo.RemoveRange(idxOp - 2, 3);
                        cadenaTrabajo.Insert(idxOp - 2, nuevoTemp);
                    }
                }
                else
                {
                    break;
                }

                string auxSustituida = string.Join(" ", cadenaTrabajo.Select(x => x.Lexema));
                string auxSustituidaTok = string.Join(" ", cadenaTrabajo.Select(x => x.TokenIndexado));
                sbTrazaP1P6.AppendLine($"    P5: Cadena auxiliar sustituida = {auxSustituida}  (en tokens: {auxSustituidaTok})");
                sbTrazaP1P6.AppendLine($"    P6: {(cadenaTrabajo.Count <= 1 ? "Fin de cadena." : "No termina aún; se regresa al paso P2.")}");

                iteracion++;
            }
            sbTrazaP1P6.AppendLine();
        }

        // =========================================================================
        // INSTRUCCIONES DE SELECCIÓN: SI / SINO
        // =========================================================================
        private class ComparacionSimple
        {
            public TokenIntermedio Izq { get; set; }
            public TokenIntermedio OperadorRel { get; set; }
            public TokenIntermedio Der { get; set; }
            public string ConectorLogicoSiguiente { get; set; } // "OL1" (TMB/AND) o "OL3" (OLO/OR) o null
        }

        private void ProcesarSeleccionSiSino(
            List<TokenIntermedio> lista,
            string grupoTriplo,
            string grupoCuadruplo,
            ResultadoCodigoIntermedio res,
            StringBuilder sbTrazaP1P6,
            StringBuilder sbCodigoP,
            StringBuilder sbAsm)
        {
            int lineaSi = TokenActual(lista).Linea;
            _contadorSubtablas++;
            string sufijo = _contadorSubtablas == 1 ? "" : $"_{_contadorSubtablas}";
            string nombreTriploTrue = $"Triplo TRTRUE{sufijo}";
            string nombreTriploFalse = $"Triplo TRFALSE{sufijo}";
            string nombreCuadTrue = $"Cuádruplo CUTR{sufijo}";
            string nombreCuadFalse = $"Cuádruplo CUFA{sufijo}";

            _puntero++; // Consumir PR11 (SI)
            if (TokenActual(lista)?.Token == "ce07") _puntero++; // '('

            // Extraer tokens de la condición hasta el ')' que cierra el SI
            List<TokenIntermedio> condTokens = new List<TokenIntermedio>();
            int nivelPar = 1;
            while (_puntero < lista.Count && nivelPar > 0)
            {
                if (lista[_puntero].Token == "ce07") nivelPar++;
                else if (lista[_puntero].Token == "ce08")
                {
                    nivelPar--;
                    if (nivelPar == 0) { _puntero++; break; }
                }
                condTokens.Add(lista[_puntero]);
                _puntero++;
            }

            // Registrar la condición en la tabla de Notaciones (Infija, Prefija y Postfija)
            var postCond = ConvertirInfijaAPostfija(condTokens);
            var preCond = ConvertirInfijaAPrefija(condTokens);
            res.Notaciones.Add(new ConversionNotacionInfo
            {
                Linea = lineaSi,
                TipoInstruccion = "Condición SI",
                InfijaFuente = string.Join(" ", condTokens.Select(x => x.Lexema)),
                InfijaTokens = string.Join(" ", condTokens.Select(x => x.Token)),
                PrefijaFuente = string.Join(" ", preCond.Select(x => x.Lexema)),
                PrefijaTokens = string.Join(" ", preCond.Select(x => x.Token)),
                PostfijaFuente = string.Join(" ", postCond.Select(x => x.Lexema)),
                PostfijaTokens = string.Join(" ", postCond.Select(x => x.Token))
            });

            // Descomponer la condición en comparaciones unidas por TMB (AND / OL1) u OLO (OR / OL3)
            List<ComparacionSimple> comparaciones = ExtraerComparacionesCondicion(condTokens);

            // Calcular líneas base de saltos en el Triplo Principal
            int baseTriplo = ContarEnGrupo(res.Triplos, grupoTriplo);
            int totalComparaciones = comparaciones.Count;
            // Primera comparación ocupa 5 registros (T1=izq, T2=der, T1 op T2, TR1 TRUE, TR1 FALSE)
            // Comparaciones subsecuentes ocupan 4 registros (T3=der, T1 op T3, TR2 TRUE, TR2 FALSE)
            int registrosCondicionTriplo = totalComparaciones == 1 ? 5 : 5 + (totalComparaciones - 1) * 4;
            int lineaEtiquetaTrue = baseTriplo + registrosCondicionTriplo + 1;
            int lineaSaltoDespuesTrue = lineaEtiquetaTrue + 1;
            int lineaEtiquetaFalse = lineaSaltoDespuesTrue + 1;

            int etqAsmTrue = _contadorEtiquetasAsm++;
            int etqAsmFalse = _contadorEtiquetasAsm++;
            int etqAsmFin = _contadorEtiquetasAsm++;

            sbAsm.AppendLine($"    ; Línea {lineaSi}: SI ( {string.Join(" ", condTokens.Select(x => x.Lexema))} )");

            int cursorReg = baseTriplo + 1;
            int indiceTempExtra = 2;

            for (int c = 0; c < comparaciones.Count; c++)
            {
                var comp = comparaciones[c];
                int inicioSiguienteComp = (c < comparaciones.Count - 1) ? (cursorReg + (c == 0 ? 5 : 4)) : -1;

                // Determinar destinos de TRUE y FALSE:
                // - Si el operador lógico es AND (TMB / OL1): TRUE va a la siguiente comparación; FALSE va a la parte falsa (lineaEtiquetaFalse).
                // - Si el operador lógico es OR (OLO / OL3): TRUE va a la parte verdadera (lineaEtiquetaTrue); FALSE va a la siguiente comparación.
                int destTrue = lineaEtiquetaTrue;
                int destFalse = lineaEtiquetaFalse;

                if (c < comparaciones.Count - 1)
                {
                    if (comp.ConectorLogicoSiguiente == "OL1" || comp.ConectorLogicoSiguiente == "PR20")
                    {
                        destTrue = inicioSiguienteComp;
                        destFalse = lineaEtiquetaFalse;
                    }
                    else if (comp.ConectorLogicoSiguiente == "OL3" || comp.ConectorLogicoSiguiente == "PR21")
                    {
                        destTrue = lineaEtiquetaTrue;
                        destFalse = inicioSiguienteComp;
                    }
                }

                string tempDer = c == 0 ? "T2" : $"T{++indiceTempExtra}";
                string tempDerTok = c == 0 ? "TE02" : $"TE{indiceTempExtra:D2}";
                string trNombre = $"TR{c + 1}";

                if (c == 0)
                {
                    res.Triplos.Add(new RegistroTriplo
                    {
                        Numero = cursorReg++,
                        GrupoTabla = grupoTriplo,
                        DatoObjeto = "T1",
                        DatoFuente = comp.Izq.Lexema,
                        Operador = "=",
                        DatoObjetoToken = "TE01",
                        DatoFuenteToken = comp.Izq.Token,
                        OperadorToken = "opa",
                        Descripcion = $"Carga '{comp.Izq.Lexema}' en T1 para comparación"
                    });
                }

                res.Triplos.Add(new RegistroTriplo
                {
                    Numero = cursorReg++,
                    GrupoTabla = grupoTriplo,
                    DatoObjeto = tempDer,
                    DatoFuente = comp.Der.Lexema,
                    Operador = "=",
                    DatoObjetoToken = tempDerTok,
                    DatoFuenteToken = comp.Der.Token,
                    OperadorToken = "opa",
                    Descripcion = $"Carga '{comp.Der.Lexema}' en {tempDer} para comparación"
                });

                res.Triplos.Add(new RegistroTriplo
                {
                    Numero = cursorReg++,
                    GrupoTabla = grupoTriplo,
                    DatoObjeto = "T1",
                    DatoFuente = tempDer,
                    Operador = comp.OperadorRel.Lexema,
                    DatoObjetoToken = "TE01",
                    DatoFuenteToken = tempDerTok,
                    OperadorToken = comp.OperadorRel.Token,
                    Descripcion = $"Evalúa condición relacional: T1 {comp.OperadorRel.Lexema} {tempDer}"
                });

                res.Triplos.Add(new RegistroTriplo
                {
                    Numero = cursorReg++,
                    GrupoTabla = grupoTriplo,
                    DatoObjeto = trNombre,
                    DatoFuente = "TRUE",
                    Operador = destTrue.ToString(),
                    DatoObjetoToken = trNombre,
                    DatoFuenteToken = "TRUE",
                    OperadorToken = destTrue.ToString(),
                    Descripcion = $"Si es verdadero, dirige el control al registro {destTrue}"
                });

                res.Triplos.Add(new RegistroTriplo
                {
                    Numero = cursorReg++,
                    GrupoTabla = grupoTriplo,
                    DatoObjeto = trNombre,
                    DatoFuente = "FALSE",
                    Operador = destFalse.ToString(),
                    DatoObjetoToken = trNombre,
                    DatoFuenteToken = "FALSE",
                    OperadorToken = destFalse.ToString(),
                    Descripcion = $"Si es falso, dirige el control al registro {destFalse}"
                });

                // Ensamblador 
                int etqSigAsm = (c < comparaciones.Count - 1) ? _contadorEtiquetasAsm++ : etqAsmTrue;
                sbAsm.AppendLine($"    MOV AX, {comp.Izq.Lexema.TrimStart('@')}\t\t; PONE [{comp.Izq.Lexema}] EN AX");
                sbAsm.AppendLine($"    CMP AX, {comp.Der.Lexema.TrimStart('@')}\t\t; COMPARA AX Y {comp.Der.Lexema}");
                string jmpRel = ObtenerSaltoCondicionalAsm(comp.OperadorRel.Token);
                if (c < comparaciones.Count - 1 && (comp.ConectorLogicoSiguiente == "OL1" || comp.ConectorLogicoSiguiente == "PR20"))
                {
                    sbAsm.AppendLine($"    {jmpRel} ET{etqSigAsm}\t\t; SI CUMPLE TRASLADA EL CONTROL A ET{etqSigAsm}");
                    sbAsm.AppendLine($"    JMP ET{etqAsmFalse}\t\t; DE LO CONTRARIO SALTA A LA PARTE FALSA ET{etqAsmFalse}");
                    sbAsm.AppendLine($"ET{etqSigAsm}:");
                }
                else if (c < comparaciones.Count - 1 && (comp.ConectorLogicoSiguiente == "OL3" || comp.ConectorLogicoSiguiente == "PR21"))
                {
                    sbAsm.AppendLine($"    {jmpRel} ET{etqAsmTrue}\t\t; SI CUMPLE SALTA A LA PARTE VERDADERA ET{etqAsmTrue}");
                    sbAsm.AppendLine($"    JMP ET{etqSigAsm}\t\t; DE LO CONTRARIO EVALÚA SIGUIENTE COMPARACIÓN ET{etqSigAsm}");
                    sbAsm.AppendLine($"ET{etqSigAsm}:");
                }
                else
                {
                    sbAsm.AppendLine($"    {jmpRel} ET{etqAsmTrue}\t\t; SI CUMPLE TRASLADA EL CONTROL A ET{etqAsmTrue}");
                    sbAsm.AppendLine($"    JMP ET{etqAsmFalse}\t\t; DE LO CONTRARIO TRASLADA EL CONTROL A ET{etqAsmFalse}");
                }
            }

            // Generar Cuádruplos de la condición del SI
            int baseCuad = ContarEnGrupo(res.Cuadruplos, grupoCuadruplo);
            int cursorCuad = baseCuad + 1;
            string ultimoTempCond = "T1";
            string ultimoTempCondTok = "TE01";

            for (int c = 0; c < comparaciones.Count; c++)
            {
                var comp = comparaciones[c];
                string tComp = $"T{c + 1}";
                string tCompTok = $"TE{c + 1:D2}";
                res.Cuadruplos.Add(new RegistroCuadruplo
                {
                    Numero = cursorCuad++,
                    GrupoTabla = grupoCuadruplo,
                    DatoObjeto = tComp,
                    DatoFuente1 = comp.Izq.Lexema,
                    DatoFuente2 = comp.Der.Lexema,
                    Operacion = comp.OperadorRel.Lexema,
                    DatoObjetoToken = tCompTok,
                    DatoFuente1Token = comp.Izq.Token,
                    DatoFuente2Token = comp.Der.Token,
                    OperacionToken = comp.OperadorRel.Token,
                    Descripcion = $"Compara '{comp.Izq.Lexema} {comp.OperadorRel.Lexema} {comp.Der.Lexema}' en {tComp}"
                });
                ultimoTempCond = tComp;
                ultimoTempCondTok = tCompTok;
            }

            if (comparaciones.Count >= 2)
            {
                string tLog = $"T{comparaciones.Count + 1}";
                string tLogTok = $"TE{comparaciones.Count + 1:D2}";
                string opLog = comparaciones[0].ConectorLogicoSiguiente ?? "OL1";
                string opLogLex = (opLog == "OL3" || opLog == "PR21") ? "OLO" : "TMB";
                res.Cuadruplos.Add(new RegistroCuadruplo
                {
                    Numero = cursorCuad++,
                    GrupoTabla = grupoCuadruplo,
                    DatoObjeto = tLog,
                    DatoFuente1 = "T1",
                    DatoFuente2 = "T2",
                    Operacion = opLogLex,
                    DatoObjetoToken = tLogTok,
                    DatoFuente1Token = "TE01",
                    DatoFuente2Token = "TE02",
                    OperacionToken = opLog,
                    Descripcion = $"Evalúa operación lógica '{opLogLex}' entre T1 y T2"
                });
                ultimoTempCond = tLog;
                ultimoTempCondTok = tLogTok;
            }

            int lineaFinTriplo = lineaEtiquetaFalse + 1;
            int lineaFinCuad = cursorCuad + 3;

            // Enlaces de Triplo Principal hacia TRTRUE y TRFALSE
            var regEtTrue = new RegistroTriplo
            {
                Numero = cursorReg++,
                GrupoTabla = grupoTriplo,
                DatoObjeto = "ET",
                DatoFuente = $"TRTRUE{sufijo}",
                Operador = "",
                DatoObjetoToken = "ET",
                DatoFuenteToken = $"TRTRUE{sufijo}",
                OperadorToken = "",
                Descripcion = $"Dirige el flujo al triplo de la parte verdadera ({nombreTriploTrue})"
            };
            res.Triplos.Add(regEtTrue);

            var regSaltoFin = new RegistroTriplo
            {
                Numero = cursorReg++,
                GrupoTabla = grupoTriplo,
                DatoObjeto = "ET",
                DatoFuente = "",
                Operador = lineaFinTriplo.ToString(),
                DatoObjetoToken = "ET",
                DatoFuenteToken = "",
                OperadorToken = lineaFinTriplo.ToString(),
                Descripcion = "Al terminar la parte verdadera, salta al final de la estructura SI"
            };
            res.Triplos.Add(regSaltoFin);

            // Enlaces de Cuádruplo Principal hacia CUTR y CUFA
            res.Cuadruplos.Add(new RegistroCuadruplo
            {
                Numero = cursorCuad++,
                GrupoTabla = grupoCuadruplo,
                DatoObjeto = $"CUTR{sufijo}",
                DatoFuente1 = ultimoTempCond,
                DatoFuente2 = "Verdadero",
                Operacion = "",
                DatoObjetoToken = $"CUTR{sufijo}",
                DatoFuente1Token = ultimoTempCondTok,
                DatoFuente2Token = "Verdadero",
                OperacionToken = "",
                Descripcion = $"Enlaza con la subtabla {nombreCuadTrue} cuando {ultimoTempCond} es Verdadero"
            });

            var regCuadSaltoFin = new RegistroCuadruplo
            {
                Numero = cursorCuad++,
                GrupoTabla = grupoCuadruplo,
                DatoObjeto = "ET",
                DatoFuente1 = "",
                DatoFuente2 = "",
                Operacion = lineaFinCuad.ToString(),
                DatoObjetoToken = "ET",
                DatoFuente1Token = "",
                DatoFuente2Token = "",
                OperacionToken = lineaFinCuad.ToString(),
                Descripcion = "Salta al final de la instrucción SI-SINO tras ejecutar la parte verdadera"
            };
            res.Cuadruplos.Add(regCuadSaltoFin);

            // Procesar bloque verdadero { INSTR } en la subtabla TRTRUE / CUTR
            sbAsm.AppendLine($"ET{etqAsmTrue}:");
            GenerarCodigoPDesdePostfija(postCond, lineaSi, sbCodigoP);
            sbCodigoP.AppendLine($"    FJP L_SINO{sufijo}     ; Salta si es falso");

            if (TokenActual(lista)?.Token == "ce09") _puntero++; // '{'
            ProcesarBloqueInstrucciones(lista, nombreTriploTrue, nombreCuadTrue, res, sbTrazaP1P6, sbCodigoP, sbAsm);
            if (TokenActual(lista)?.Token == "ce10") _puntero++; // '}'

            sbAsm.AppendLine($"    JMP ET{etqAsmFin}");
            sbAsm.AppendLine($"ET{etqAsmFalse}:");
            sbCodigoP.AppendLine($"    UJP L_FIN_SI{sufijo}   ; Salta al final del SI");
            sbCodigoP.AppendLine($"L_SINO{sufijo}:");

            // Verificar si existe rama SINO (PR12)
            if (TokenActual(lista)?.Token == "PR12")
            {
                _puntero++; // PR12 (SINO)
                res.Triplos.Add(new RegistroTriplo
                {
                    Numero = cursorReg++,
                    GrupoTabla = grupoTriplo,
                    DatoObjeto = "ET",
                    DatoFuente = $"TRFALSE{sufijo}",
                    Operador = "",
                    DatoObjetoToken = "ET",
                    DatoFuenteToken = $"TRFALSE{sufijo}",
                    OperadorToken = "",
                    Descripcion = $"Dirige el flujo al triplo de la parte falsa ({nombreTriploFalse})"
                });

                res.Cuadruplos.Add(new RegistroCuadruplo
                {
                    Numero = cursorCuad++,
                    GrupoTabla = grupoCuadruplo,
                    DatoObjeto = $"CUFA{sufijo}",
                    DatoFuente1 = ultimoTempCond,
                    DatoFuente2 = "Falso",
                    Operacion = "",
                    DatoObjetoToken = $"CUFA{sufijo}",
                    DatoFuente1Token = ultimoTempCondTok,
                    DatoFuente2Token = "Falso",
                    OperacionToken = "",
                    Descripcion = $"Enlaza con la subtabla {nombreCuadFalse} cuando {ultimoTempCond} es Falso"
                });

                if (TokenActual(lista)?.Token == "ce09") _puntero++; // '{'
                ProcesarBloqueInstrucciones(lista, nombreTriploFalse, nombreCuadFalse, res, sbTrazaP1P6, sbCodigoP, sbAsm);
                if (TokenActual(lista)?.Token == "ce10") _puntero++; // '}'
            }
            else
            {
                // Si no hay SINO, ajustar el número de línea de salto final
                regSaltoFin.Operador = cursorReg.ToString();
                regSaltoFin.OperadorToken = cursorReg.ToString();
                regCuadSaltoFin.Operacion = cursorCuad.ToString();
                regCuadSaltoFin.OperacionToken = cursorCuad.ToString();
            }

            sbAsm.AppendLine($"ET{etqAsmFin}:");
            sbCodigoP.AppendLine($"L_FIN_SI{sufijo}:");
        }

        private List<ComparacionSimple> ExtraerComparacionesCondicion(List<TokenIntermedio> condTokens)
        {
            List<ComparacionSimple> resultado = new List<ComparacionSimple>();
            List<TokenIntermedio> actual = new List<TokenIntermedio>();

            for (int i = 0; i < condTokens.Count; i++)
            {
                string t = condTokens[i].Token;
                if (t == "ce07" || t == "ce08") continue;

                if (t == "OL1" || t == "OL3" || t == "PR20" || t == "PR21")
                {
                    var comp = CrearComparacionDesdeSegmento(actual, t);
                    if (comp != null) resultado.Add(comp);
                    actual.Clear();
                }
                else
                {
                    actual.Add(condTokens[i]);
                }
            }

            if (actual.Count > 0)
            {
                var comp = CrearComparacionDesdeSegmento(actual, null);
                if (comp != null) resultado.Add(comp);
            }

            return resultado;
        }

        private ComparacionSimple CrearComparacionDesdeSegmento(List<TokenIntermedio> seg, string conectorSig)
        {
            if (seg.Count == 0) return null;
            int idxRel = seg.FindIndex(x => x.Token.StartsWith("OR") || x.Token == "OPR");
            if (idxRel > 0 && idxRel < seg.Count - 1)
            {
                return new ComparacionSimple
                {
                    Izq = seg[idxRel - 1],
                    OperadorRel = seg[idxRel],
                    Der = seg[idxRel + 1],
                    ConectorLogicoSiguiente = conectorSig
                };
            }
            // Si es una variable booleana sola o negada con NAH (ej: SI ( @activo ) o SI ( NAH @activo ))
            bool tieneNah = seg.Any(x => x.Token == "OL2" || x.Token == "PR22");
            var idBool = seg.LastOrDefault(x => EsOperandoToken(x)) ?? seg[0];
            return new ComparacionSimple
            {
                Izq = idBool,
                OperadorRel = new TokenIntermedio { Token = "OR6", TokenIndexado = "OR6", Lexema = "==" },
                Der = new TokenIntermedio { Token = tieneNah ? "PR17" : "PR16", TokenIndexado = tieneNah ? "PR17" : "PR16", Lexema = tieneNah ? "MENT" : "LEG" },
                ConectorLogicoSiguiente = conectorSig
            };
        }

        // =========================================================================
        // INSTRUCCIONES DE ITERACIÓN: CICLO, MTS, VE-MTS 
        // =========================================================================
        private void ProcesarCicloPara(
            List<TokenIntermedio> lista,
            string grupoTriplo,
            string grupoCuadruplo,
            ResultadoCodigoIntermedio res,
            StringBuilder sbTrazaP1P6,
            StringBuilder sbCodigoP,
            StringBuilder sbAsm)
        {
            int lineaCiclo = TokenActual(lista).Linea;
            _contadorSubtablas++;
            string sufijo = _contadorSubtablas == 1 ? "" : $"_{_contadorSubtablas}";
            string nombreTriploCuerpo = $"Triplo NOCUE{sufijo}";
            string nombreCuadCuerpo = $"Cuádruplo NOTR{sufijo}";

            _puntero++; // PR7 (CICLO)
            if (TokenActual(lista)?.Token == "ce07") _puntero++; // '('
            if (EsTipoDatoToken(TokenActual(lista)?.Token)) _puntero++; // PR4 (COMP)

            TokenIntermedio idControl = TokenActual(lista);
            _puntero++; // ID
            if (TokenActual(lista)?.Token == "opa" || TokenActual(lista)?.Token == "OPA") _puntero++; // '='

            List<TokenIntermedio> exprInicio = new List<TokenIntermedio>();
            while (_puntero < lista.Count && lista[_puntero].Token != "ce18")
            {
                exprInicio.Add(lista[_puntero]);
                _puntero++;
            }
            if (TokenActual(lista)?.Token == "ce18") _puntero++; // ';'

            List<TokenIntermedio> exprCond = new List<TokenIntermedio>();
            while (_puntero < lista.Count && lista[_puntero].Token != "ce18")
            {
                exprCond.Add(lista[_puntero]);
                _puntero++;
            }
            if (TokenActual(lista)?.Token == "ce18") _puntero++; // ';'

            List<TokenIntermedio> exprIncre = new List<TokenIntermedio>();
            int nivelPar = 1;
            while (_puntero < lista.Count && nivelPar > 0)
            {
                if (lista[_puntero].Token == "ce07") nivelPar++;
                else if (lista[_puntero].Token == "ce08")
                {
                    nivelPar--;
                    if (nivelPar == 0) { _puntero++; break; }
                }
                exprIncre.Add(lista[_puntero]);
                _puntero++;
            }

            TokenIntermedio valInicio = exprInicio.FirstOrDefault() ?? new TokenIntermedio { Token = "CNU", TokenIndexado = "CE01", Lexema = "1" };
            var compCiclo = CrearComparacionDesdeSegmento(exprCond, null);
            TokenIntermedio valLimite = compCiclo?.Der ?? new TokenIntermedio { Token = "CNU", TokenIndexado = "CE02", Lexema = "10" };
            TokenIntermedio opRelCiclo = compCiclo?.OperadorRel ?? new TokenIntermedio { Token = "OR3", TokenIndexado = "OR3", Lexema = "<" };
            TokenIntermedio valPaso = exprIncre.LastOrDefault(x => EsOperandoToken(x)) ?? new TokenIntermedio { Token = "CNU", TokenIndexado = "CE01", Lexema = "1" };
            TokenIntermedio opPaso = exprIncre.FirstOrDefault(x => x.Token.StartsWith("OA")) ?? new TokenIntermedio { Token = "OA1", TokenIndexado = "OA1", Lexema = "+" };

            // Registrar en tabla de Notaciones
            var postCond = ConvertirInfijaAPostfija(exprCond);
            var preCond = ConvertirInfijaAPrefija(exprCond);
            res.Notaciones.Add(new ConversionNotacionInfo
            {
                Linea = lineaCiclo,
                TipoInstruccion = "Iteración CICLO",
                InfijaFuente = string.Join(" ", exprCond.Select(x => x.Lexema)),
                InfijaTokens = string.Join(" ", exprCond.Select(x => x.Token)),
                PrefijaFuente = string.Join(" ", preCond.Select(x => x.Lexema)),
                PrefijaTokens = string.Join(" ", preCond.Select(x => x.Token)),
                PostfijaFuente = string.Join(" ", postCond.Select(x => x.Lexema)),
                PostfijaTokens = string.Join(" ", postCond.Select(x => x.Token))
            });

            // Triplo exacto (Registros 1 a 10)
            int baseT = ContarEnGrupo(res.Triplos, grupoTriplo);
            int r1 = baseT + 1;
            int r5 = baseT + 5; // Registro de la comparación del ciclo
            int r8 = baseT + 8; // Registro de enlace ET | NOCUE
            int r9 = baseT + 9; // Registro de incremento T1 | T3 | +,R5
            int r10 = baseT + 10; // Registro FIN

            res.Triplos.Add(new RegistroTriplo { Numero = r1, GrupoTabla = grupoTriplo, DatoObjeto = "T1", DatoFuente = idControl?.Lexema ?? "@i", Operador = "=", DatoObjetoToken = "TE01", DatoFuenteToken = idControl?.Token ?? "IDENT1", OperadorToken = "opa", Descripcion = "Asigna la variable de control a T1" });
            res.Triplos.Add(new RegistroTriplo { Numero = baseT + 2, GrupoTabla = grupoTriplo, DatoObjeto = "T1", DatoFuente = valInicio.Lexema, Operador = "=", DatoObjetoToken = "TE01", DatoFuenteToken = valInicio.Token, OperadorToken = "opa", Descripcion = $"Asigna el valor inicial ({valInicio.Lexema}) en T1" });
            res.Triplos.Add(new RegistroTriplo { Numero = baseT + 3, GrupoTabla = grupoTriplo, DatoObjeto = "T2", DatoFuente = valLimite.Lexema, Operador = "=", DatoObjetoToken = "TE02", DatoFuenteToken = valLimite.Token, OperadorToken = "opa", Descripcion = $"Asigna el límite de la condición ({valLimite.Lexema}) en T2" });
            res.Triplos.Add(new RegistroTriplo { Numero = baseT + 4, GrupoTabla = grupoTriplo, DatoObjeto = "T3", DatoFuente = valPaso.Lexema, Operador = "=", DatoObjetoToken = "TE03", DatoFuenteToken = valPaso.Token, OperadorToken = "opa", Descripcion = $"Asigna el intervalo/incremento ({valPaso.Lexema}) en T3" });
            res.Triplos.Add(new RegistroTriplo { Numero = r5, GrupoTabla = grupoTriplo, DatoObjeto = "T1", DatoFuente = "T2", Operador = opRelCiclo.Lexema, DatoObjetoToken = "TE01", DatoFuenteToken = "TE02", OperadorToken = opRelCiclo.Token, Descripcion = "Define la comparación con la que se toma la decisión del ciclo" });
            res.Triplos.Add(new RegistroTriplo { Numero = baseT + 6, GrupoTabla = grupoTriplo, DatoObjeto = "TR1", DatoFuente = "TRUE", Operador = r10.ToString(), DatoObjetoToken = "TR1", DatoFuenteToken = "TRUE", OperadorToken = r10.ToString(), Descripcion = $"Define a cuál registro dirigirse cuando termine el ciclo ({r10})" });
            res.Triplos.Add(new RegistroTriplo { Numero = baseT + 7, GrupoTabla = grupoTriplo, DatoObjeto = "TR2", DatoFuente = "FALSE", Operador = r8.ToString(), DatoObjetoToken = "TR2", DatoFuenteToken = "FALSE", OperadorToken = r8.ToString(), Descripcion = $"Define el seguimiento para ejecutar las instrucciones internas del ciclo ({r8})" });
            res.Triplos.Add(new RegistroTriplo { Numero = r8, GrupoTabla = grupoTriplo, DatoObjeto = "ET", DatoFuente = $"NOCUE{sufijo}", Operador = "", DatoObjetoToken = "ET", DatoFuenteToken = $"NOCUE{sufijo}", OperadorToken = "", Descripcion = $"Enlaza el triplo al {nombreTriploCuerpo} con las instrucciones internas del ciclo" });
            res.Triplos.Add(new RegistroTriplo { Numero = r9, GrupoTabla = grupoTriplo, DatoObjeto = "T1", DatoFuente = "T3", Operador = $"{opPaso.Lexema},R{r5}", DatoObjetoToken = "TE01", DatoFuenteToken = "TE03", OperadorToken = $"{opPaso.Token},R{r5}", Descripcion = $"Realiza el incremento ({opPaso.Lexema}) y transfiere el control al registro {r5}" });

            // Cuádruplo exacto (Registros 1 a 7)
            int baseC = ContarEnGrupo(res.Cuadruplos, grupoCuadruplo);
            int c3 = baseC + 3; // Comparación
            int c6 = baseC + 6; // Incremento +,R3
            int c7 = baseC + 7; // FIN

            res.Cuadruplos.Add(new RegistroCuadruplo { Numero = baseC + 1, GrupoTabla = grupoCuadruplo, DatoObjeto = "T1", DatoFuente1 = idControl?.Lexema ?? "@i", DatoFuente2 = "", Operacion = "=", DatoObjetoToken = "TE01", DatoFuente1Token = idControl?.Token ?? "IDENT1", DatoFuente2Token = "", OperacionToken = "opa", Descripcion = "Inicializa temporal T1 con la variable del ciclo" });
            res.Cuadruplos.Add(new RegistroCuadruplo { Numero = baseC + 2, GrupoTabla = grupoCuadruplo, DatoObjeto = "T1", DatoFuente1 = valInicio.Lexema, DatoFuente2 = "", Operacion = "=", DatoObjetoToken = "TE01", DatoFuente1Token = valInicio.Token, DatoFuente2Token = "", OperacionToken = "opa", Descripcion = $"Asigna valor inicial '{valInicio.Lexema}' a T1" });
            res.Cuadruplos.Add(new RegistroCuadruplo { Numero = c3, GrupoTabla = grupoCuadruplo, DatoObjeto = "T3", DatoFuente1 = "T1", DatoFuente2 = valLimite.Lexema, Operacion = opRelCiclo.Lexema, DatoObjetoToken = "TE03", DatoFuente1Token = "TE01", DatoFuente2Token = valLimite.Token, OperacionToken = opRelCiclo.Token, Descripcion = "Evalúa la condición del ciclo en T3" });
            res.Cuadruplos.Add(new RegistroCuadruplo { Numero = baseC + 4, GrupoTabla = grupoCuadruplo, DatoObjeto = "CU", DatoFuente1 = "TRUE", DatoFuente2 = "", Operacion = c7.ToString(), DatoObjetoToken = "CU", DatoFuente1Token = "TRUE", DatoFuente2Token = "", OperacionToken = c7.ToString(), Descripcion = $"Salta al registro {c7} al concluir el ciclo" });
            res.Cuadruplos.Add(new RegistroCuadruplo { Numero = baseC + 5, GrupoTabla = grupoCuadruplo, DatoObjeto = "ET", DatoFuente1 = $"NOTR{sufijo}", DatoFuente2 = "", Operacion = "", DatoObjetoToken = "ET", DatoFuente1Token = $"NOTR{sufijo}", DatoFuente2Token = "", OperacionToken = "", Descripcion = $"Enlaza al {nombreCuadCuerpo} con las instrucciones que estarán iterando" });
            res.Cuadruplos.Add(new RegistroCuadruplo { Numero = c6, GrupoTabla = grupoCuadruplo, DatoObjeto = "T1", DatoFuente1 = "T1", DatoFuente2 = valPaso.Lexema, Operacion = $"{opPaso.Lexema},R{c3}", DatoObjetoToken = "TE01", DatoFuente1Token = "TE01", DatoFuente2Token = valPaso.Token, OperacionToken = $"{opPaso.Token},R{c3}", Descripcion = $"Incrementa T1 y retorna al registro {c3}" });

            // Ensamblador
            sbAsm.AppendLine($"    ; Línea {lineaCiclo}: CICLO ( {idControl?.Lexema} = {valInicio.Lexema} ; ... )");
            sbAsm.AppendLine($"    MOV AX, {valInicio.Lexema.TrimStart('@')}\t\t; Asigna el inicio del ciclo");
            sbAsm.AppendLine($"NEXT{sufijo}:");

            sbCodigoP.AppendLine($"    LDC {valInicio.Lexema}");
            sbCodigoP.AppendLine($"    STO {idControl?.Lexema}");
            sbCodigoP.AppendLine($"L_CICLO{sufijo}:");

            if (TokenActual(lista)?.Token == "ce09") _puntero++; // '{'
            ProcesarBloqueInstrucciones(lista, nombreTriploCuerpo, nombreCuadCuerpo, res, sbTrazaP1P6, sbCodigoP, sbAsm);
            if (TokenActual(lista)?.Token == "ce10") _puntero++; // '}'

            // Cerrar la subtabla NOCUE y NOTR devolviendo el control al registro 9 (Triplo) y 6 (Cuádruplo)
            int numNocue = ContarEnGrupo(res.Triplos, nombreTriploCuerpo) + 1;
            res.Triplos.Add(new RegistroTriplo
            {
                Numero = numNocue,
                GrupoTabla = nombreTriploCuerpo,
                DatoObjeto = "ET",
                DatoFuente = $"TRIPLO. {r9}",
                Operador = "",
                DatoObjetoToken = "ET",
                DatoFuenteToken = $"TRIPLO. {r9}",
                OperadorToken = "",
                Descripcion = $"Una vez terminadas las instrucciones internas, devuelve el control al registro {r9} del triplo original"
            });

            int numNotr = ContarEnGrupo(res.Cuadruplos, nombreCuadCuerpo) + 1;
            res.Cuadruplos.Add(new RegistroCuadruplo
            {
                Numero = numNotr,
                GrupoTabla = nombreCuadCuerpo,
                DatoObjeto = "ET",
                DatoFuente1 = $"CUAD. {c6}",
                DatoFuente2 = "",
                Operacion = "",
                DatoObjetoToken = "ET",
                DatoFuente1Token = $"CUAD. {c6}",
                DatoFuente2Token = "",
                OperacionToken = "",
                Descripcion = $"Devuelve el control al registro {c6} del cuádruplo original para incrementar y repetir"
            });

            sbAsm.AppendLine($"    ADD AX, {valPaso.Lexema.TrimStart('@')}\t\t; Incremento del ciclo");
            sbAsm.AppendLine($"    CMP AX, {valLimite.Lexema.TrimStart('@')}\t\t; Compara con el límite");
            sbAsm.AppendLine($"    LOOPNE NEXT{sufijo}\t\t; Repite el ciclo");
            sbCodigoP.AppendLine($"    UJP L_CICLO{sufijo}");
        }

        private void ProcesarCicloMientras(
            List<TokenIntermedio> lista,
            string grupoTriplo,
            string grupoCuadruplo,
            ResultadoCodigoIntermedio res,
            StringBuilder sbTrazaP1P6,
            StringBuilder sbCodigoP,
            StringBuilder sbAsm)
        {
            int lineaMts = TokenActual(lista).Linea;
            _contadorSubtablas++;
            string sufijo = _contadorSubtablas == 1 ? "" : $"_{_contadorSubtablas}";
            string nombreTriploCuerpo = $"Triplo NOCUE{sufijo}";
            string nombreCuadCuerpo = $"Cuádruplo NOTR{sufijo}";

            _puntero++; // PR8 (MTS)
            if (TokenActual(lista)?.Token == "ce07") _puntero++; // '('

            List<TokenIntermedio> exprCond = new List<TokenIntermedio>();
            int nivelPar = 1;
            while (_puntero < lista.Count && nivelPar > 0)
            {
                if (lista[_puntero].Token == "ce07") nivelPar++;
                else if (lista[_puntero].Token == "ce08")
                {
                    nivelPar--;
                    if (nivelPar == 0) { _puntero++; break; }
                }
                exprCond.Add(lista[_puntero]);
                _puntero++;
            }

            var postCond = ConvertirInfijaAPostfija(exprCond);
            var preCond = ConvertirInfijaAPrefija(exprCond);
            res.Notaciones.Add(new ConversionNotacionInfo
            {
                Linea = lineaMts,
                TipoInstruccion = "Iteración MTS",
                InfijaFuente = string.Join(" ", exprCond.Select(x => x.Lexema)),
                InfijaTokens = string.Join(" ", exprCond.Select(x => x.Token)),
                PrefijaFuente = string.Join(" ", preCond.Select(x => x.Lexema)),
                PrefijaTokens = string.Join(" ", preCond.Select(x => x.Token)),
                PostfijaFuente = string.Join(" ", postCond.Select(x => x.Lexema)),
                PostfijaTokens = string.Join(" ", postCond.Select(x => x.Token))
            });

            var comp = CrearComparacionDesdeSegmento(exprCond, null);
            int baseT = ContarEnGrupo(res.Triplos, grupoTriplo);
            int rComp = baseT + 3;
            int rCuerpo = baseT + 6;
            int rFin = baseT + 7;

            res.Triplos.Add(new RegistroTriplo { Numero = baseT + 1, GrupoTabla = grupoTriplo, DatoObjeto = "T1", DatoFuente = comp?.Izq?.Lexema ?? "COND", Operador = "=", DatoObjetoToken = "TE01", DatoFuenteToken = comp?.Izq?.Token ?? "ID", OperadorToken = "opa", Descripcion = "Carga operando izquierdo del ciclo MTS en T1" });
            res.Triplos.Add(new RegistroTriplo { Numero = baseT + 2, GrupoTabla = grupoTriplo, DatoObjeto = "T2", DatoFuente = comp?.Der?.Lexema ?? "LEG", Operador = "=", DatoObjetoToken = "TE02", DatoFuenteToken = comp?.Der?.Token ?? "PR16", OperadorToken = "opa", Descripcion = "Carga operando derecho del ciclo MTS en T2" });
            res.Triplos.Add(new RegistroTriplo { Numero = rComp, GrupoTabla = grupoTriplo, DatoObjeto = "T1", DatoFuente = "T2", Operador = comp?.OperadorRel?.Lexema ?? "==", DatoObjetoToken = "TE01", DatoFuenteToken = "TE02", OperadorToken = comp?.OperadorRel?.Token ?? "OR6", Descripcion = "Evalúa la condición de permanencia del ciclo MTS" });
            res.Triplos.Add(new RegistroTriplo { Numero = baseT + 4, GrupoTabla = grupoTriplo, DatoObjeto = "TR1", DatoFuente = "TRUE", Operador = rCuerpo.ToString(), DatoObjetoToken = "TR1", DatoFuenteToken = "TRUE", OperadorToken = rCuerpo.ToString(), Descripcion = $"Si la condición se cumple, pasa al registro {rCuerpo}" });
            res.Triplos.Add(new RegistroTriplo { Numero = baseT + 5, GrupoTabla = grupoTriplo, DatoObjeto = "TR2", DatoFuente = "FALSE", Operador = rFin.ToString(), DatoObjetoToken = "TR2", DatoFuenteToken = "FALSE", OperadorToken = rFin.ToString(), Descripcion = $"Si la condición es falsa, termina el ciclo hacia {rFin}" });
            res.Triplos.Add(new RegistroTriplo { Numero = rCuerpo, GrupoTabla = grupoTriplo, DatoObjeto = "ET", DatoFuente = $"NOCUE{sufijo}", Operador = "", DatoObjetoToken = "ET", DatoFuenteToken = $"NOCUE{sufijo}", OperadorToken = "", Descripcion = $"Enlaza al {nombreTriploCuerpo} con el cuerpo del ciclo MTS" });

            int baseC = ContarEnGrupo(res.Cuadruplos, grupoCuadruplo);
            int cComp = baseC + 1;
            int cFin = baseC + 4;
            res.Cuadruplos.Add(new RegistroCuadruplo { Numero = cComp, GrupoTabla = grupoCuadruplo, DatoObjeto = "T1", DatoFuente1 = comp?.Izq?.Lexema ?? "COND", DatoFuente2 = comp?.Der?.Lexema ?? "LEG", Operacion = comp?.OperadorRel?.Lexema ?? "==", DatoObjetoToken = "TE01", DatoFuente1Token = comp?.Izq?.Token ?? "ID", DatoFuente2Token = comp?.Der?.Token ?? "PR16", OperacionToken = comp?.OperadorRel?.Token ?? "OR6", Descripcion = "Evalúa condición del ciclo MTS" });
            res.Cuadruplos.Add(new RegistroCuadruplo { Numero = baseC + 2, GrupoTabla = grupoCuadruplo, DatoObjeto = "CU", DatoFuente1 = "FALSE", DatoFuente2 = "", Operacion = cFin.ToString(), DatoObjetoToken = "CU", DatoFuente1Token = "FALSE", DatoFuente2Token = "", OperacionToken = cFin.ToString(), Descripcion = $"Sale del ciclo MTS hacia el registro {cFin} cuando es Falso" });
            res.Cuadruplos.Add(new RegistroCuadruplo { Numero = baseC + 3, GrupoTabla = grupoCuadruplo, DatoObjeto = "ET", DatoFuente1 = $"NOTR{sufijo}", DatoFuente2 = "", Operacion = "", DatoObjetoToken = "ET", DatoFuente1Token = $"NOTR{sufijo}", DatoFuente2Token = "", OperacionToken = "", Descripcion = $"Enlaza al {nombreCuadCuerpo} con el cuerpo del ciclo MTS" });

            sbAsm.AppendLine($"NEXT_MTS{sufijo}:");
            if (TokenActual(lista)?.Token == "ce09") _puntero++; // '{'
            ProcesarBloqueInstrucciones(lista, nombreTriploCuerpo, nombreCuadCuerpo, res, sbTrazaP1P6, sbCodigoP, sbAsm);
            if (TokenActual(lista)?.Token == "ce10") _puntero++; // '}'

            res.Triplos.Add(new RegistroTriplo
            {
                Numero = ContarEnGrupo(res.Triplos, nombreTriploCuerpo) + 1,
                GrupoTabla = nombreTriploCuerpo,
                DatoObjeto = "ET",
                DatoFuente = $"TRIPLO. {rComp}",
                Operador = "",
                DatoObjetoToken = "ET",
                DatoFuenteToken = $"TRIPLO. {rComp}",
                OperadorToken = "",
                Descripcion = $"Retorna al registro {rComp} para reevaluar la condición de MTS"
            });

            res.Cuadruplos.Add(new RegistroCuadruplo
            {
                Numero = ContarEnGrupo(res.Cuadruplos, nombreCuadCuerpo) + 1,
                GrupoTabla = nombreCuadCuerpo,
                DatoObjeto = "ET",
                DatoFuente1 = $"CUAD. {cComp}",
                DatoFuente2 = "",
                Operacion = "",
                DatoObjetoToken = "ET",
                DatoFuente1Token = $"CUAD. {cComp}",
                DatoFuente2Token = "",
                OperacionToken = "",
                Descripcion = $"Retorna al registro {cComp} del cuádruplo para reevaluar MTS"
            });

            sbAsm.AppendLine($"    CMP AX, {comp?.Der?.Lexema.TrimStart('@')}");
            sbAsm.AppendLine($"    LOOPNE NEXT_MTS{sufijo}");
        }

        private void ProcesarCicloHazMientras(
            List<TokenIntermedio> lista,
            string grupoTriplo,
            string grupoCuadruplo,
            ResultadoCodigoIntermedio res,
            StringBuilder sbTrazaP1P6,
            StringBuilder sbCodigoP,
            StringBuilder sbAsm)
        {
            _contadorSubtablas++;
            string sufijo = _contadorSubtablas == 1 ? "" : $"_{_contadorSubtablas}";
            string nombreTriploCuerpo = $"Triplo NOCUE{sufijo}";
            string nombreCuadCuerpo = $"Cuádruplo NOTR{sufijo}";

            _puntero++; // PR9 (VE)
            sbAsm.AppendLine($"NEXT_VE{sufijo}:");
            if (TokenActual(lista)?.Token == "ce09") _puntero++; // '{'
            ProcesarBloqueInstrucciones(lista, nombreTriploCuerpo, nombreCuadCuerpo, res, sbTrazaP1P6, sbCodigoP, sbAsm);
            if (TokenActual(lista)?.Token == "ce10") _puntero++; // '}'

            if (TokenActual(lista)?.Token == "PR8" || TokenActual(lista)?.Token == "PR08") _puntero++; // MTS
            int lineaCond = TokenActual(lista)?.Linea ?? 1;
            if (TokenActual(lista)?.Token == "ce07") _puntero++; // '('

            List<TokenIntermedio> exprCond = new List<TokenIntermedio>();
            int nivelPar = 1;
            while (_puntero < lista.Count && nivelPar > 0)
            {
                if (lista[_puntero].Token == "ce07") nivelPar++;
                else if (lista[_puntero].Token == "ce08")
                {
                    nivelPar--;
                    if (nivelPar == 0) { _puntero++; break; }
                }
                exprCond.Add(lista[_puntero]);
                _puntero++;
            }
            if (TokenActual(lista)?.Token == "FDL") _puntero++;

            var postCond = ConvertirInfijaAPostfija(exprCond);
            var preCond = ConvertirInfijaAPrefija(exprCond);
            res.Notaciones.Add(new ConversionNotacionInfo
            {
                Linea = lineaCond,
                TipoInstruccion = "Iteración VE-MTS",
                InfijaFuente = string.Join(" ", exprCond.Select(x => x.Lexema)),
                InfijaTokens = string.Join(" ", exprCond.Select(x => x.Token)),
                PrefijaFuente = string.Join(" ", preCond.Select(x => x.Lexema)),
                PrefijaTokens = string.Join(" ", preCond.Select(x => x.Token)),
                PostfijaFuente = string.Join(" ", postCond.Select(x => x.Lexema)),
                PostfijaTokens = string.Join(" ", postCond.Select(x => x.Token))
            });

            var comp = CrearComparacionDesdeSegmento(exprCond, null);
            int baseT = ContarEnGrupo(res.Triplos, grupoTriplo);
            int rInicio = baseT + 1;
            int rFin = baseT + 7;

            res.Triplos.Add(new RegistroTriplo { Numero = rInicio, GrupoTabla = grupoTriplo, DatoObjeto = "ET", DatoFuente = $"NOCUE{sufijo}", Operador = "", DatoObjetoToken = "ET", DatoFuenteToken = $"NOCUE{sufijo}", OperadorToken = "", Descripcion = $"Ejecuta primero el cuerpo del ciclo ({nombreTriploCuerpo})" });
            res.Triplos.Add(new RegistroTriplo { Numero = baseT + 2, GrupoTabla = grupoTriplo, DatoObjeto = "T1", DatoFuente = comp?.Izq?.Lexema ?? "COND", Operador = "=", DatoObjetoToken = "TE01", DatoFuenteToken = comp?.Izq?.Token ?? "ID", OperadorToken = "opa", Descripcion = "Carga operando izquierdo de condición VE-MTS" });
            res.Triplos.Add(new RegistroTriplo { Numero = baseT + 3, GrupoTabla = grupoTriplo, DatoObjeto = "T2", DatoFuente = comp?.Der?.Lexema ?? "LEG", Operador = "=", DatoObjetoToken = "TE02", DatoFuenteToken = comp?.Der?.Token ?? "PR16", OperadorToken = "opa", Descripcion = "Carga operando derecho de condición VE-MTS" });
            res.Triplos.Add(new RegistroTriplo { Numero = baseT + 4, GrupoTabla = grupoTriplo, DatoObjeto = "T1", DatoFuente = "T2", Operador = comp?.OperadorRel?.Lexema ?? "==", DatoObjetoToken = "TE01", DatoFuenteToken = "TE02", OperadorToken = comp?.OperadorRel?.Token ?? "OR6", Descripcion = "Compara condición al final del ciclo VE-MTS" });
            res.Triplos.Add(new RegistroTriplo { Numero = baseT + 5, GrupoTabla = grupoTriplo, DatoObjeto = "TR1", DatoFuente = "TRUE", Operador = rInicio.ToString(), DatoObjetoToken = "TR1", DatoFuenteToken = "TRUE", OperadorToken = rInicio.ToString(), Descripcion = $"Si se cumple, repite desde el registro {rInicio}" });
            res.Triplos.Add(new RegistroTriplo { Numero = baseT + 6, GrupoTabla = grupoTriplo, DatoObjeto = "TR2", DatoFuente = "FALSE", Operador = rFin.ToString(), DatoObjetoToken = "TR2", DatoFuenteToken = "FALSE", OperadorToken = rFin.ToString(), Descripcion = $"Si no se cumple, finaliza en el registro {rFin}" });

            int baseC = ContarEnGrupo(res.Cuadruplos, grupoCuadruplo);
            int cInicio = baseC + 1;
            res.Cuadruplos.Add(new RegistroCuadruplo { Numero = cInicio, GrupoTabla = grupoCuadruplo, DatoObjeto = "ET", DatoFuente1 = $"NOTR{sufijo}", DatoFuente2 = "", Operacion = "", DatoObjetoToken = "ET", DatoFuente1Token = $"NOTR{sufijo}", DatoFuente2Token = "", OperacionToken = "", Descripcion = $"Enlaza al cuerpo del ciclo {nombreCuadCuerpo}" });
            res.Cuadruplos.Add(new RegistroCuadruplo { Numero = baseC + 2, GrupoTabla = grupoCuadruplo, DatoObjeto = "T1", DatoFuente1 = comp?.Izq?.Lexema ?? "COND", DatoFuente2 = comp?.Der?.Lexema ?? "LEG", Operacion = comp?.OperadorRel?.Lexema ?? "==", DatoObjetoToken = "TE01", DatoFuente1Token = comp?.Izq?.Token ?? "ID", DatoFuente2Token = comp?.Der?.Token ?? "PR16", OperacionToken = comp?.OperadorRel?.Token ?? "OR6", Descripcion = "Evalúa condición final de VE-MTS" });
            res.Cuadruplos.Add(new RegistroCuadruplo { Numero = baseC + 3, GrupoTabla = grupoCuadruplo, DatoObjeto = "CU", DatoFuente1 = "TRUE", DatoFuente2 = "", Operacion = cInicio.ToString(), DatoObjetoToken = "CU", DatoFuente1Token = "TRUE", DatoFuente2Token = "", OperacionToken = cInicio.ToString(), Descripcion = $"Repite desde el registro {cInicio} mientras sea Verdadero" });

            sbAsm.AppendLine($"    CMP AX, {comp?.Der?.Lexema.TrimStart('@')}");
            sbAsm.AppendLine($"    LOOPNE NEXT_VE{sufijo}");
        }

        // =========================================================================
        // ENTRADA / SALIDA (VIENE / VA), FUNCIONES (ACTIV / DEVO) Y NINT (SWITCH)
        // =========================================================================
        private void ProcesarEntradaSalida(
            List<TokenIntermedio> lista,
            string grupoTriplo,
            string grupoCuadruplo,
            ResultadoCodigoIntermedio res,
            StringBuilder sbTrazaP1P6,
            StringBuilder sbCodigoP,
            StringBuilder sbAsm)
        {
            var tkIo = TokenActual(lista);
            string tokIo = tkIo.Token; // PR13 (VIENE) o PR14 (VA)
            string lexIo = tkIo.Lexema;
            int linea = tkIo.Linea;
            _puntero++;

            if (TokenActual(lista)?.Token == "ce07") _puntero++; // '('
            List<TokenIntermedio> argTokens = new List<TokenIntermedio>();
            int nivel = 1;
            while (_puntero < lista.Count && nivel > 0)
            {
                if (lista[_puntero].Token == "ce07") nivel++;
                else if (lista[_puntero].Token == "ce08")
                {
                    nivel--;
                    if (nivel == 0) { _puntero++; break; }
                }
                argTokens.Add(lista[_puntero]);
                _puntero++;
            }
            if (TokenActual(lista)?.Token == "FDL") _puntero++;

            string argTexto = string.Join(" ", argTokens.Select(x => x.Lexema));
            string argTok = string.Join(" ", argTokens.Select(x => x.Token));

            // Triplo NOCUE: T1 | PR05 (IMPRIME)
            int nT = ContarEnGrupo(res.Triplos, grupoTriplo) + 1;
            res.Triplos.Add(new RegistroTriplo
            {
                Numero = nT,
                GrupoTabla = grupoTriplo,
                DatoObjeto = "T1",
                DatoFuente = argTexto,
                Operador = lexIo,
                DatoObjetoToken = "TE01",
                DatoFuenteToken = argTok,
                OperadorToken = tokIo,
                Descripcion = tokIo == "PR14"
                    ? $"Imprime/envía a salida el valor de '{argTexto}'"
                    : $"Captura/lee desde entrada hacia '{argTexto}'"
            });

            int nC = ContarEnGrupo(res.Cuadruplos, grupoCuadruplo) + 1;
            res.Cuadruplos.Add(new RegistroCuadruplo
            {
                Numero = nC,
                GrupoTabla = grupoCuadruplo,
                DatoObjeto = "T1",
                DatoFuente1 = argTexto,
                DatoFuente2 = "",
                Operacion = lexIo,
                DatoObjetoToken = "TE01",
                DatoFuente1Token = argTok,
                DatoFuente2Token = "",
                OperacionToken = tokIo,
                Descripcion = tokIo == "PR14"
                    ? $"Instrucción de salida ({lexIo}) sobre '{argTexto}'"
                    : $"Instrucción de entrada ({lexIo}) hacia '{argTexto}'"
            });

            sbCodigoP.AppendLine(tokIo == "PR14" ? $"    WRT {argTexto}\t\t; Salida VA" : $"    RDS {argTexto}\t\t; Entrada VIENE");
            sbAsm.AppendLine($"    MOV AH, {argTexto.TrimStart('@')}\t\t; Prepara argumento para {lexIo}");
            sbAsm.AppendLine("    INT 21H\t\t\t; Interrupción de E/S");
        }

        private void ProcesarFuncionActiv(
            List<TokenIntermedio> lista,
            ResultadoCodigoIntermedio res,
            StringBuilder sbTrazaP1P6,
            StringBuilder sbCodigoP,
            StringBuilder sbAsm)
        {
            _puntero++; // PR26 (ACTIV)
            string tipoRet = TokenActual(lista)?.Lexema ?? "NADA";
            if (EsTipoDatoToken(TokenActual(lista)?.Token) || TokenActual(lista)?.Token == "PR27")
            {
                _puntero++;
            }

            string nombreFunc = TokenActual(lista)?.Lexema ?? "@func";
            _puntero++; // ID

            string grupoTriploFn = $"Triplo FUNC {nombreFunc}";
            string grupoCuadFn = $"Cuádruplo FUNC {nombreFunc}";

            if (TokenActual(lista)?.Token == "ce07") _puntero++; // '('
            while (_puntero < lista.Count && lista[_puntero].Token != "ce08")
            {
                if (EsTipoDatoToken(lista[_puntero].Token))
                {
                    string tParam = lista[_puntero].Lexema;
                    _puntero++;
                    if (_puntero < lista.Count && lista[_puntero].Token.StartsWith("IDENT"))
                    {
                        var idParam = lista[_puntero];
                        res.Triplos.Add(new RegistroTriplo
                        {
                            Numero = ContarEnGrupo(res.Triplos, grupoTriploFn) + 1,
                            GrupoTabla = grupoTriploFn,
                            DatoObjeto = idParam.Lexema,
                            DatoFuente = tParam,
                            Operador = "PARAM",
                            DatoObjetoToken = idParam.Token,
                            DatoFuenteToken = idParam.TokenIndexado,
                            OperadorToken = "PARAM",
                            Descripcion = $"Recibe parámetro '{idParam.Lexema}' de tipo {tParam}"
                        });
                        res.Cuadruplos.Add(new RegistroCuadruplo
                        {
                            Numero = ContarEnGrupo(res.Cuadruplos, grupoCuadFn) + 1,
                            GrupoTabla = grupoCuadFn,
                            DatoObjeto = idParam.Lexema,
                            DatoFuente1 = tParam,
                            DatoFuente2 = "",
                            Operacion = "PARAM",
                            DatoObjetoToken = idParam.Token,
                            DatoFuente1Token = idParam.TokenIndexado,
                            DatoFuente2Token = "",
                            OperacionToken = "PARAM",
                            Descripcion = $"Declaración de parámetro formal '{idParam.Lexema}'"
                        });
                    }
                }
                _puntero++;
            }
            if (TokenActual(lista)?.Token == "ce08") _puntero++; // ')'

            sbCodigoP.AppendLine($"ENT_{nombreFunc.TrimStart('@')}:          ; Inicio de función {nombreFunc} ({tipoRet})");
            sbAsm.AppendLine($"{nombreFunc.TrimStart('@')} PROC");

            if (TokenActual(lista)?.Token == "ce09") _puntero++; // '{'
            ProcesarBloqueInstrucciones(lista, grupoTriploFn, grupoCuadFn, res, sbTrazaP1P6, sbCodigoP, sbAsm);
            if (TokenActual(lista)?.Token == "ce10") _puntero++; // '}'

            sbAsm.AppendLine($"{nombreFunc.TrimStart('@')} ENDP");
        }

        private void ProcesarRetornoDevo(
            List<TokenIntermedio> lista,
            string grupoTriplo,
            string grupoCuadruplo,
            ResultadoCodigoIntermedio res,
            StringBuilder sbTrazaP1P6,
            StringBuilder sbCodigoP,
            StringBuilder sbAsm)
        {
            int linea = TokenActual(lista).Linea;
            _puntero++; // PR28 (DEVO)

            List<TokenIntermedio> exprRet = new List<TokenIntermedio>();
            while (_puntero < lista.Count && lista[_puntero].Token != "FDL")
            {
                exprRet.Add(lista[_puntero]);
                _puntero++;
            }
            if (TokenActual(lista)?.Token == "FDL") _puntero++;

            if (exprRet.Count > 0)
            {
                var idRetSintetico = new TokenIntermedio { Token = "PR28", TokenIndexado = "DEVO", Lexema = "DEVO", Linea = linea };
                var opAsig = new TokenIntermedio { Token = "opa", TokenIndexado = "opa", Lexema = "=", Linea = linea };
                var exprCompleta = new List<TokenIntermedio> { idRetSintetico, opAsig };
                exprCompleta.AddRange(exprRet);

                RegistrarYReducirExpresionP1P6(exprCompleta, linea, "Retorno DEVO", grupoTriplo, grupoCuadruplo, res, sbTrazaP1P6, sbCodigoP, sbAsm);
            }
            else
            {
                res.Triplos.Add(new RegistroTriplo
                {
                    Numero = ContarEnGrupo(res.Triplos, grupoTriplo) + 1,
                    GrupoTabla = grupoTriplo,
                    DatoObjeto = "DEVO",
                    DatoFuente = "NADA",
                    Operador = "RET",
                    DatoObjetoToken = "PR28",
                    DatoFuenteToken = "PR27",
                    OperadorToken = "PR28",
                    Descripcion = "Retorno de función sin valor (NADA)"
                });
            }

            sbCodigoP.AppendLine("    RET              ; Retorno de función (DEVO)");
            sbAsm.AppendLine("    RET              ; Retorno de subrutina");
        }

        private void ProcesarLlamadaFuncionSuelta(
            List<TokenIntermedio> lista,
            string grupoTriplo,
            string grupoCuadruplo,
            ResultadoCodigoIntermedio res,
            StringBuilder sbCodigoP,
            StringBuilder sbAsm)
        {
            var tkFn = TokenActual(lista);
            _puntero++; // ID
            if (TokenActual(lista)?.Token == "ce07") _puntero++; // '('

            List<string> args = new List<string>();
            int nivel = 1;
            List<string> actual = new List<string>();
            while (_puntero < lista.Count && nivel > 0)
            {
                string t = lista[_puntero].Token;
                if (t == "ce07") nivel++;
                else if (t == "ce08")
                {
                    nivel--;
                    if (nivel == 0) { _puntero++; break; }
                }
                if ((t == "ce12" || t == "ce18") && nivel == 1)
                {
                    args.Add(string.Join(" ", actual));
                    actual.Clear();
                }
                else
                {
                    actual.Add(lista[_puntero].Lexema);
                }
                _puntero++;
            }
            if (actual.Count > 0) args.Add(string.Join(" ", actual));
            if (TokenActual(lista)?.Token == "FDL") _puntero++;

            string argsUnidos = string.Join(", ", args);
            res.Triplos.Add(new RegistroTriplo
            {
                Numero = ContarEnGrupo(res.Triplos, grupoTriplo) + 1,
                GrupoTabla = grupoTriplo,
                DatoObjeto = tkFn.Lexema,
                DatoFuente = argsUnidos,
                Operador = "CALL",
                DatoObjetoToken = tkFn.Token,
                DatoFuenteToken = argsUnidos,
                OperadorToken = "CALL",
                Descripcion = $"Invocación a la función '{tkFn.Lexema}({argsUnidos})'"
            });

            res.Cuadruplos.Add(new RegistroCuadruplo
            {
                Numero = ContarEnGrupo(res.Cuadruplos, grupoCuadruplo) + 1,
                GrupoTabla = grupoCuadruplo,
                DatoObjeto = tkFn.Lexema,
                DatoFuente1 = argsUnidos,
                DatoFuente2 = args.Count.ToString(),
                Operacion = "CALL",
                DatoObjetoToken = tkFn.Token,
                DatoFuente1Token = argsUnidos,
                DatoFuente2Token = args.Count.ToString(),
                OperacionToken = "CALL",
                Descripcion = $"Llamada a función '{tkFn.Lexema}' con {args.Count} argumento(s)"
            });

            sbCodigoP.AppendLine($"    CUP {tkFn.Lexema}\t\t; Llamada a función");
            sbAsm.AppendLine($"    CALL {tkFn.Lexema.TrimStart('@')}");
        }

        private void ProcesarSwitchNint(
            List<TokenIntermedio> lista,
            string grupoTriplo,
            string grupoCuadruplo,
            ResultadoCodigoIntermedio res,
            StringBuilder sbTrazaP1P6,
            StringBuilder sbCodigoP,
            StringBuilder sbAsm)
        {
            _puntero++; // PR23 (NINT)
            if (TokenActual(lista)?.Token == "ce07") _puntero++;
            var idSwitch = TokenActual(lista);
            _puntero++; // ID
            if (TokenActual(lista)?.Token == "ce08") _puntero++;
            if (TokenActual(lista)?.Token == "ce09") _puntero++; // '{'

            while (_puntero < lista.Count && TokenActual(lista)?.Token == "PR24")
            {
                _puntero++; // PR24 (CASO)
                var valCaso = TokenActual(lista);
                _puntero++;
                if (TokenActual(lista)?.Token == "ce11") _puntero++; // ':'

                _contadorSubtablas++;
                string subT = $"Triplo CASO_{valCaso?.Lexema}";
                string subC = $"Cuádruplo CASO_{valCaso?.Lexema}";

                res.Triplos.Add(new RegistroTriplo
                {
                    Numero = ContarEnGrupo(res.Triplos, grupoTriplo) + 1,
                    GrupoTabla = grupoTriplo,
                    DatoObjeto = idSwitch?.Lexema ?? "ID",
                    DatoFuente = valCaso?.Lexema ?? "",
                    Operador = "==",
                    DatoObjetoToken = idSwitch?.Token ?? "ID",
                    DatoFuenteToken = valCaso?.Token ?? "",
                    OperadorToken = "OR6",
                    Descripcion = $"Compara selector '{idSwitch?.Lexema}' con CASO {valCaso?.Lexema}"
                });
                res.Triplos.Add(new RegistroTriplo
                {
                    Numero = ContarEnGrupo(res.Triplos, grupoTriplo) + 1,
                    GrupoTabla = grupoTriplo,
                    DatoObjeto = "ET",
                    DatoFuente = subT,
                    Operador = "TRUE",
                    DatoObjetoToken = "ET",
                    DatoFuenteToken = subT,
                    OperadorToken = "TRUE",
                    Descripcion = $"Si coincide con {valCaso?.Lexema}, salta a '{subT}'"
                });

                res.Cuadruplos.Add(new RegistroCuadruplo
                {
                    Numero = ContarEnGrupo(res.Cuadruplos, grupoCuadruplo) + 1,
                    GrupoTabla = grupoCuadruplo,
                    DatoObjeto = subC,
                    DatoFuente1 = idSwitch?.Lexema ?? "ID",
                    DatoFuente2 = valCaso?.Lexema ?? "",
                    Operacion = "==",
                    DatoObjetoToken = subC,
                    DatoFuente1Token = idSwitch?.Token ?? "ID",
                    DatoFuente2Token = valCaso?.Token ?? "",
                    OperacionToken = "OR6",
                    Descripcion = $"Enlaza a '{subC}' si {idSwitch?.Lexema} == {valCaso?.Lexema}"
                });

                ProcesarBloqueInstrucciones(lista, subT, subC, res, sbTrazaP1P6, sbCodigoP, sbAsm);
                if (TokenActual(lista)?.Token == "PR10") _puntero++; // DETEN
                if (TokenActual(lista)?.Token == "FDL") _puntero++;
            }

            if (TokenActual(lista)?.Token == "PR25")
            {
                _puntero++; // LVC (DEFAULT)
                if (TokenActual(lista)?.Token == "ce11") _puntero++;
                string subT = "Triplo LVC_DEFECTO";
                string subC = "Cuádruplo LVC_DEFECTO";
                ProcesarBloqueInstrucciones(lista, subT, subC, res, sbTrazaP1P6, sbCodigoP, sbAsm);
                if (TokenActual(lista)?.Token == "PR10") _puntero++;
                if (TokenActual(lista)?.Token == "FDL") _puntero++;
            }

            if (TokenActual(lista)?.Token == "ce10") _puntero++; // '}'
        }

        // =========================================================================
        // GENERACIÓN DE CÓDIGO P Y ENSAMBLADOR AUXILIAR
        // =========================================================================
        private void GenerarCodigoPDesdePostfija(List<TokenIntermedio> postfija, int linea, StringBuilder sbCodigoP)
        {
            sbCodigoP.AppendLine($"  ; --- Línea {linea}: {string.Join(" ", postfija.Select(x => x.Lexema))} ---");
            bool primeroEsDestino = postfija.Count >= 3 && (postfija.Last().Token == "opa" || postfija.Last().Token == "OPA");

            for (int i = 0; i < postfija.Count; i++)
            {
                var tk = postfija[i];
                if (i == 0 && primeroEsDestino)
                {
                    sbCodigoP.AppendLine($"    LDA {tk.Lexema,-12} ; Carga dirección de destino {tk.Lexema}");
                }
                else if (EsOperandoToken(tk))
                {
                    if (tk.Token.StartsWith("IDENT"))
                        sbCodigoP.AppendLine($"    LOD {tk.Lexema,-12} ; Carga valor de identificador ({tk.Token})");
                    else
                        sbCodigoP.AppendLine($"    LDC {tk.Lexema,-12} ; Carga constante ({tk.TokenIndexado})");
                }
                else
                {
                    switch (tk.Token)
                    {
                        case "OA1": sbCodigoP.AppendLine("    ADI              ; Suma en tope de pila (+)"); break;
                        case "OA2": sbCodigoP.AppendLine("    SBI              ; Resta en tope de pila (-)"); break;
                        case "OA3": sbCodigoP.AppendLine("    MPI              ; Multiplicación en tope de pila (*)"); break;
                        case "OA4": sbCodigoP.AppendLine("    DVI              ; División en tope de pila (/)"); break;
                        case "OA5":
                        case "PR6": sbCodigoP.AppendLine("    EXP              ; Potencia en tope de pila (^)"); break;
                        case "OR1": sbCodigoP.AppendLine("    GRT              ; Mayor que (>)"); break;
                        case "OR2": sbCodigoP.AppendLine("    GEQ              ; Mayor o igual (>=)"); break;
                        case "OR3": sbCodigoP.AppendLine("    LES              ; Menor que (<)"); break;
                        case "OR4": sbCodigoP.AppendLine("    LEQ              ; Menor o igual (<=)"); break;
                        case "OR5": sbCodigoP.AppendLine("    NEQ              ; Diferente (><)"); break;
                        case "OR6": sbCodigoP.AppendLine("    EQU              ; Igual a (==)"); break;
                        case "OL1":
                        case "PR20": sbCodigoP.AppendLine("    AND              ; Conjunción lógica (TMB)"); break;
                        case "OL2":
                        case "PR22": sbCodigoP.AppendLine("    NOT              ; Negación lógica (NAH)"); break;
                        case "OL3":
                        case "PR21": sbCodigoP.AppendLine("    IOR              ; Disyunción lógica (OLO)"); break;
                        case "opa":
                        case "OPA": sbCodigoP.AppendLine("    STO              ; Almacena resultado en destino (=)"); break;
                    }
                }
            }
        }

        private static void EmitirInstruccionAsmOperador(string opToken, string op2Lex, StringBuilder sbAsm)
        {
            string opLimpio = op2Lex.TrimStart('@');
            switch (opToken)
            {
                case "OA1":
                    sbAsm.AppendLine($"    ADD AX, {opLimpio}\t\t; SUMA [{op2Lex}] A AX");
                    break;
                case "OA2":
                    sbAsm.AppendLine($"    SUB AX, {opLimpio}\t\t; RESTA [{op2Lex}] DE AX");
                    break;
                case "OA3":
                    sbAsm.AppendLine($"    MOV BX, {opLimpio}");
                    sbAsm.AppendLine($"    MUL BX\t\t\t; MULTIPLICA AX POR [{op2Lex}]");
                    break;
                case "OA4":
                    sbAsm.AppendLine($"    MOV BX, {opLimpio}");
                    sbAsm.AppendLine($"    DIV BX\t\t\t; DIVIDE AX ENTRE [{op2Lex}]");
                    break;
                default:
                    sbAsm.AppendLine($"    CMP AX, {opLimpio}\t\t; EVALÚA {opToken} CON [{op2Lex}]");
                    break;
            }
        }

        private static string ObtenerSaltoCondicionalAsm(string opRelToken)
        {
            switch (opRelToken)
            {
                case "OR1": return "JG";
                case "OR2": return "JGE";
                case "OR3": return "JL";
                case "OR4": return "JLE";
                case "OR5": return "JNE";
                case "OR6": return "JE";
                default: return "JE";
            }
        }

        private static int ContarEnGrupo<T>(List<T> lista, string grupo)
        {
            if (lista is List<RegistroTriplo> lt) return lt.Count(x => x.GrupoTabla == grupo);
            if (lista is List<RegistroCuadruplo> lc) return lc.Count(x => x.GrupoTabla == grupo);
            return 0;
        }

        private string ConstruirResumenTexto(ResultadoCodigoIntermedio res)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== RESUMEN DE GENERACIÓN DE CÓDIGO INTERMEDIO ===");
            sb.AppendLine($"• Expresiones convertidas (Prefija / Postfija): {res.Notaciones.Count}");
            sb.AppendLine($"• Total de registros en Triplos (Tripletas)   : {res.Triplos.Count}");
            sb.AppendLine($"• Total de registros en Cuádruplos            : {res.Cuadruplos.Count}");
            sb.AppendLine();

            foreach (var n in res.Notaciones)
            {
                sb.AppendLine($"[Línea {n.Linea} - {n.TipoInstruccion}]");
                sb.AppendLine($"  Infija   : {n.InfijaFuente}");
                sb.AppendLine($"  Prefija  : {n.PrefijaFuente}   ({n.PrefijaTokens})");
                sb.AppendLine($"  Postfija : {n.PostfijaFuente}   ({n.PostfijaTokens})");
                sb.AppendLine();
            }

            sb.AppendLine("--- TABLA DE TRIPLOS ---");
            foreach (var g in res.Triplos.GroupBy(t => t.GrupoTabla))
            {
                sb.AppendLine($"[{g.Key}]");
                sb.AppendLine($"{"#",-4} | {"Dato Objeto",-14} | {"Dato Fuente",-16} | {"Operador",-10} | {"En Tokens"}");
                sb.AppendLine(new string('-', 72));
                foreach (var r in g)
                {
                    sb.AppendLine($"{r.Numero,-4} | {r.DatoObjeto,-14} | {r.DatoFuente,-16} | {r.Operador,-10} | ({r.DatoObjetoToken}, {r.DatoFuenteToken}, {r.OperadorToken})");
                }
                sb.AppendLine();
            }

            sb.AppendLine("--- TABLA DE CUÁDRUPLOS ---");
            foreach (var g in res.Cuadruplos.GroupBy(c => c.GrupoTabla))
            {
                sb.AppendLine($"[{g.Key}]");
                sb.AppendLine($"{"#",-4} | {"Dato Objeto",-14} | {"Dato Fuente 1",-14} | {"Dato Fuente 2",-14} | {"Operación",-10}");
                sb.AppendLine(new string('-', 72));
                foreach (var r in g)
                {
                    sb.AppendLine($"{r.Numero,-4} | {r.DatoObjeto,-14} | {r.DatoFuente1,-14} | {r.DatoFuente2,-14} | {r.Operacion,-10}");
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }
    }
}
