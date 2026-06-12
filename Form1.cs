using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Compi1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // =========================================================
        // LISTAS
        // =========================================================
        List<int> listaTokens = new List<int>();
        List<string> listaLexemas = new List<string>();
        List<int> listaLineas = new List<int>();

        int indice = 0;
        // =========================================================
        // TOKENS
        // =========================================================
        const int ID = 101;
        const int NUM = 102;
        const int NUMREAL = 103;
        const int CADENA_TXT = 104;

        // PALABRAS RESERVADAS
        const int PROYECTO = 200;
        const int INICIO = 201;
        const int FIN = 202;
        const int ENTERO = 203;
        const int REAL_TIPO = 204;
        const int CADENA = 205;
        const int LOGICO = 206;
        const int VACIA = 207;
        const int FUNCION = 208;

        const int DESDE = 210;
        const int HASTA = 211;
        const int HACER = 212;
        const int MIENTRAS = 213;
        const int LEER = 214;
        const int ESCRIBIR = 215;
        const int ROMPER = 216;
        const int REGRESA = 217;

        const int OR = 218;
        const int AND = 219;
        const int NOT = 220;

        const int FALSO = 221;
        const int VERDADERO = 222;

        const int SI = 223;
        const int ENTONCES = 224;
        const int SINO = 225;

        // SÍMBOLOS
        const int PUNTOCOMA = 300;
        const int COMA = 301;
        const int MOD = 302;
        const int POT = 303;
        const int DIVENTERA = 304;

        const int PAR_ABRE = 400;
        const int PAR_CIERRA = 401;
        const int LLAVE_ABRE = 402;
        const int LLAVE_CIERRA = 403;

        // PALABRAS RESERVADAS
        //Dictionary<string, int> PR = new Dictionary<string, int>()
        Dictionary<string, int> PR = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
           {"Proyecto", PROYECTO},
           {"inicio", INICIO},
           {"fin", FIN},
           {"entero", ENTERO},
           {"real", REAL_TIPO},
           {"cadena", CADENA},
           {"logico", LOGICO},
           {"vacia", VACIA},
           {"funcion", FUNCION},
           {"desde", DESDE},
           {"hasta", HASTA},
           {"hacer", HACER},
           {"mientras", MIENTRAS},
           {"leer", LEER},
           {"escribir", ESCRIBIR},
           {"romper", ROMPER},
           {"regresa", REGRESA},

           {"Or", OR},
           {"And", AND},
           {"Not", NOT},

           {"falso", FALSO},
           {"verdadero", VERDADERO},
           {"si", SI},
           {"entonces", ENTONCES},
           {"sino", SINO}
        };

        // MATRIZ
        int[,] matriz = new int[22, 20]
        {
         //a...z/A...Z 0...9   _   .   e   +   -   ¡	!	#	/	=	>	<	*	EOL	EOF	O.C	TAB	ESP
            { 1,4,0,0,1,15,16,10,0,11,17,18,19,20,21,0,0,0,0,0 },
            { 1,1,2,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101 },
            { 3,3,2,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1 },
            { 3,3,2,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101 },
            { 102,4,102,5,7,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102 },
            { -2,6,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2 },
            { 103,6,103,103,7,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103 },
            { -3,9,-3,-3,-3,8,8,-3,-3,-3,-3,-3,-3,-3,-3,-3,-3,-3,-3,-3 },
            { -2,9,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2 },
            { 103,9,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103 },
            { 10,10,10,10,10,10,10,10,104,10,10,10,10,10,10,-4,-4,10,-4,-4 },
            { 14,14,14,14,14,14,14,14,14,12,14,14,14,14,14,105,105,14,14,14 },
            { 12,12,12,12,12,12,12,12,12,13,12,12,12,12,12,12,-5,12,12,12 },
            { 12,12,12,12,12,12,12,12,12,106,12,12,12,12,12,12,-5,12,12,12 },
            { 14,14,14,14,14,14,14,14,14,14,14,14,14,14,14,105,105,14,14,14 },
            { 107,107,107,107,107,119,107,107,107,107,107,115,107,107,107,107,107,107,107,107 },
            { 108,108,108,108,108,108,120,108,108,108,108,116,108,108,108,108,108,108,108,108 },
            { 110,110,110,110,110,110,110,110,110,110,110,118,110,110,110,110,110,110,110,110 },
            { 114,114,114,114,114,114,114,114,114,114,114,121,114,114,114,114,114,114,114,114 },
            { 123,123,123,123,123,123,123,123,123,123,123,125,123,123,123,123,123,123,123,123 },
            { 124,124,124,124,124,124,124,124,124,124,124,126,122,124,124,124,124,124,124,124 },
            { 109,109,109,109,109,109,109,109,109,109,109,117,109,109,109,109,109,109,109,109 }
        };

        // FORM LOAD
        private void Form1_Load(object sender, EventArgs e)
        {
            dgvTokens.Columns.Add("Lexema", "Lexema");
            dgvTokens.Columns.Add("Token", "Token");
            dgvTokens.Columns.Add("Linea", "Linea");
        }

        // GET COLUMNA
        int GetColumna(char c, int estado)
        {
            if (c == '\n') return 15;
            if (c == '\0') return 16;
            if (c == '\t') return 18;
            if (c == ' ') return 19;
            if (c == '\r') return 19;
            if (c == 'e' || c == 'E')
            {
                if (estado == 4 || estado == 6)
                    return 4;
            }
            if (char.IsLetter(c)) return 0;
            if (char.IsDigit(c)) return 1;

            switch (c)
            {
                case '_': return 2;
                case '.': return 3;
                case '+': return 5;
                case '-': return 6;
                case '¡': return 7;
                case '!': return 8;
                case '#': return 9;
                case '/': return 10;
                case '=': return 11;
                case '>': return 12;
                case '<': return 13;
                case '*': return 14;
            }
            return 17;
        }

        // ADD TOKEN
        void Add(string lex, int tok, int linea)
        {
            dgvTokens.Rows.Add(lex, tok, linea);
            listaLexemas.Add(lex);
            listaTokens.Add(tok);
            listaLineas.Add(linea);
        }

        // BOTON ANALIZAR
        private void btnAnalizar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvTokens.Rows.Clear();

                listaTokens.Clear();
                listaLexemas.Clear();
                listaLineas.Clear();

                indice = 0;

                string texto = txtCadena.Text + "\0";
                int i = 0;
                int lineaActual = 1;

                while (i < texto.Length - 1)
                {
                    char c = texto[i];

                    // ESPACIOS
                    if (char.IsWhiteSpace(c))
                    {
                        if (c == '\n')
                            lineaActual++;
                        i++;
                        continue;
                    }

                    // COMENTARIO MULTILINEA
                    if (c == '#' &&
                        i + 1 < texto.Length &&
                        texto[i + 1] == '#')
                    {
                        int lineaInicio = lineaActual;

                        i += 2;

                        bool cerrado = false;

                        while (i < texto.Length - 1)
                        {
                            if (texto[i] == '\n')
                                lineaActual++;

                            if (texto[i] == '#' &&
                                texto[i + 1] == '#')
                            {
                                cerrado = true;
                                i += 2;
                                break;
                            }

                            i++;
                        }

                        if (!cerrado)
                        {
                            throw new Exception(
                                $"Error léxico en línea {lineaInicio}: " +
                                $"Comentario multilinea sin cerrar");
                        }

                        continue;
                    }

                    // COMENTARIO LINEA
                    if (c == '#')
                    {
                        while (i < texto.Length &&
                               texto[i] != '\n')
                        {
                            i++;
                        }

                        continue;
                    }

                    // CADENAS
                    if (c == '¡')
                    {
                        int lineaInicio = lineaActual;

                        string cadena = "¡";

                        i++;

                        bool cerrar = false;

                        while (i < texto.Length)
                        {
                            if (texto[i] == '\n')
                            {
                                throw new Exception(
                                    $"Error léxico en línea {lineaInicio}: " +
                                    $"Se esperaba '!'");
                            }

                            cadena += texto[i];

                            if (texto[i] == '!')
                            {
                                cerrar = true;
                                i++;
                                break;
                            }

                            i++;
                        }

                        if (!cerrar)
                        {
                            throw new Exception(
                                $"Error léxico en línea {lineaInicio}: " +
                                $"Cadena sin cerrar");
                        }

                        Add(cadena, CADENA_TXT, lineaInicio);

                        continue;
                    }

                    // SIMBOLOS DIRECTOS
                    switch (c)
                    {
                        case ';':
                            Add(";", PUNTOCOMA, lineaActual);
                            i++;
                            continue;

                        case ',':
                            Add(",", COMA, lineaActual);
                            i++;
                            continue;

                        case '(':
                            Add("(", PAR_ABRE, lineaActual);
                            i++;
                            continue;

                        case ')':
                            Add(")", PAR_CIERRA, lineaActual);
                            i++;
                            continue;

                        case '%':
                            Add("%", MOD, lineaActual);
                            i++;
                            continue;

                        case '^':
                            Add("^", POT, lineaActual);
                            i++;
                            continue;

                        case '\\':
                            Add("\\", DIVENTERA, lineaActual);
                            i++;
                            continue;

                        case '{':
                            Add("{", LLAVE_ABRE, lineaActual);
                            i++;
                            continue;

                        case '}':
                            Add("}", LLAVE_CIERRA, lineaActual);
                            i++;
                            continue;
                    }

                    // AFD
                    int estado = 0;
                    string lexema = "";
                    bool aceptar = false;

                    while (!aceptar)
                    {
                        char actual =
                            (i < texto.Length)
                            ? texto[i]
                            : '\0';

                        int columna =
                            GetColumna(actual, estado);

                        int sig =
                            matriz[estado, columna];

                        // ERRORES
                        if (sig < 0)
                        {
                            switch (sig)
                            {
                                case -1:
                                    throw new Exception(
                                        $"Error léxico en línea {lineaActual}: " +
                                        $"Número mal formado");

                                case -2:
                                    throw new Exception(
                                        $"Error léxico en línea {lineaActual}: " +
                                        $"Número real inválido");

                                case -3:
                                    throw new Exception(
                                        $"Error léxico en línea {lineaActual}: " +
                                        $"Notación científica inválida");

                                case -4:
                                    throw new Exception(
                                        $"Error léxico en línea {lineaActual}: " +
                                        $"Cadena sin cerrar");

                                case -5:
                                    throw new Exception(
                                        $"Error léxico en línea {lineaActual}: " +
                                        $"Comentario multilinea sin cerrar");
                            }
                        }

                        // ACEPTACION
                        else if (sig >= 101)
                        {
                            // OPERADORES DOBLES
                            if (sig == 119 ||
                                sig == 120 ||
                                sig == 121 ||
                                sig == 122 ||
                                sig == 125 ||
                                sig == 126)
                            {
                                lexema += actual;
                                i++;
                            }

                            // IDs Y NUMEROS
                            else if (
                                estado == 1 ||
                                estado == 3 ||
                                estado == 4 ||
                                estado == 6 ||
                                estado == 9)
                            {
                                // No consume el caracter actual
                            }

                            // OPERADORES SIMPLES
                            else if (
                                sig == 107 || // +
                                sig == 108 || // -
                                sig == 109 || // *
                                sig == 110 || // /
                                sig == 114 || // =
                                sig == 123 || // >
                                sig == 124)   // <
                            {
                                // No agrega el siguiente caracter
                            }

                            // DEMAS TOKENS
                            else
                            {
                                lexema += actual;
                                i++;
                            }

                            int tokenFinal = sig;

                            // PALABRAS RESERVADAS
                            if (sig == ID)
                            {
                                if (PR.ContainsKey(lexema))
                                {
                                    tokenFinal = PR[lexema];
                                }
                            }

                            Add(lexema, tokenFinal, lineaActual);

                            aceptar = true;
                        }

                        // TRANSICION NORMAL
                        else
                        {
                            lexema += actual;
                            estado = sig;
                            i++;
                        }
                    }
                }

                // PARSER
                indice = 0;
                Programa();

                if (indice < listaTokens.Count)
                {
                    throw new Exception(
                        $"Error sintáctico en línea {LineaActual()}: " +
                        $"Token inesperado '{LexActual()}'");
                }

                MessageBox.Show("Sintaxis correcta");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // UTILIDADES PARSER
        int Actual()
        {
            if (indice < listaTokens.Count)
                return listaTokens[indice];

            return -1;
        }

        string LexActual()
        {
            if (indice < listaLexemas.Count)
                return listaLexemas[indice];

            return "EOF";
        }

        int LineaActual()
        {
            if (indice < listaLineas.Count)
                return listaLineas[indice];

            return 1;
        }
        string NombreToken(int token)
        {
            switch (token)
            {
                case ID: return "identificador";
                case NUM: return "número entero";
                case NUMREAL: return "número real";
                case CADENA_TXT: return "cadena";

                case PROYECTO: return "Proyecto";
                case INICIO: return "inicio";
                case FIN: return "fin";

                case ENTERO: return "entero";
                case REAL_TIPO: return "real";
                case CADENA: return "cadena";
                case LOGICO: return "logico";
                case VACIA: return "vacia";

                case FUNCION: return "funcion";

                case SI: return "si";
                case ENTONCES: return "entonces";
                case SINO: return "sino";

                case MIENTRAS: return "mientras";
                case HACER: return "hacer";
                case DESDE: return "desde";
                case HASTA: return "hasta";

                case LEER: return "leer";
                case ESCRIBIR: return "escribir";

                case REGRESA: return "regresa";
                case ROMPER: return "romper";

                case PAR_ABRE: return "(";
                case PAR_CIERRA: return ")";
                case LLAVE_ABRE: return "{";
                case LLAVE_CIERRA: return "}";

                case PUNTOCOMA: return ";";
                case COMA: return ",";

                case OR: return "Or";
                case AND: return "And";
                case NOT: return "Not";

                case 107: return "+";
                case 108: return "-";
                case 109: return "*";
                case 110: return "/";

                case 114: return "=";

                case 115: return "+=";
                case 116: return "-=";
                case 117: return "*=";
                case 118: return "/=";

                case 119: return "++";
                case 120: return "--";

                case 121: return "==";
                case 122: return "<>";
                case 123: return ">";
                case 124: return "<";
                case 125: return ">=";
                case 126: return "<=";

                default:
                    return token.ToString();
            }
        }

        void Recibir(int esperado)
        {
            if (Actual() == esperado)
            {
                indice++;
                return;
            }

            throw new Exception(
                $"Error sintáctico en línea {LineaActual()}:\n" +
                $"Token encontrado : '{LexActual()}'\n" +
                $"Token esperado   : '{NombreToken(esperado)}'");
        }

        void ErrorPuntoComa()
        {
            throw new Exception(
                $"Error sintáctico en línea {LineaActual()}:\n" +
                $"Falta ';'.");
        }

        void ErrorParentesisAbre(string contexto)
        {
            throw new Exception(
                $"Error sintáctico en línea {LineaActual()}:\n" +
                $"Se esperaba '(' después de {contexto}.");
        }

        void ErrorParentesisCierra(string contexto)
        {
            throw new Exception(
                $"Error sintáctico en línea {LineaActual()}:\n" +
                $"Falta ')' para cerrar {contexto}.");
        }
       
        // PROGRAMA DIAGRAMA 14
        void Programa()
        {
            Recibir(PROYECTO);

            Recibir(ID);

            Recibir(PUNTOCOMA);

            while (Actual() != INICIO &&
                   Actual() != -1)
            {
                // ERROR: TEXTO SIN #
                if (Actual() == ID)
                {
                    throw new Exception(
                        $"Error sintáctico en línea {LineaActual()}: " +
                        $"Se esperaba '#' para comentario");
                }

                // DECLARACIONES
                if (EsTipo())
                {
                    DeclaracionVar();
                }

                // FUNCIONES
                else if (Actual() == FUNCION)
                {
                    Funcion();
                }

                // ERROR
                else
                {
                    throw new Exception(
                        $"Error sintáctico en línea {LineaActual()}: " +
                        $"Token inválido cerca de '{LexActual()}'");
                }
            }

            BloquePrincipal();
        }

        // BLOQUE PRINCIPAL DIAGRAMA 15
        void BloquePrincipal()
        {
            Recibir(INICIO);

            while (Actual() != -1)
            {
                if (Actual() == FIN)
                    break;

                Instruccion();
            }

            Recibir(FIN);
        }

        // DECLARACION DE VARIABLES DIAGRAMA 16
        void DeclaracionVar()
        {
            int tipo = Actual();

            TipoDato();

            Recibir(ID);

            if (Actual() == 114)
            {
                Recibir(114);

                if (tipo == CADENA)
                {
                    if (Actual() != CADENA_TXT)
                    {
                        throw new Exception(
                            $"Error sintáctico en línea {LineaActual()}:\n" +
                            $"Se esperaba una cadena.");
                    }

                    Recibir(CADENA_TXT);
                }
                else
                {
                    Expresion();
                }
            }

            while (Actual() == COMA)
            {
                Recibir(COMA);

                Recibir(ID);

                if (Actual() == 114)
                {
                    Recibir(114);

                    if (tipo == CADENA)
                    {
                        if (Actual() != CADENA_TXT)
                        {
                            throw new Exception(
                                $"Error sintáctico en línea {LineaActual()}:\n" +
                                $"Se esperaba una cadena.");
                        }

                        Recibir(CADENA_TXT);
                    }
                    else
                    {
                        Expresion();
                    }
                }
            }

            Recibir(PUNTOCOMA);
        }

        // TIPO DE DATO DIAGRAMA 17
        void TipoDato()
        {
            if (EsTipo())
            {
                indice++;
            }
            else
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}: " +
                    $"Tipo inválido");
            }
        }
        bool EsTipo()
        {
            return Actual() == ENTERO ||
                   Actual() == REAL_TIPO ||
                   Actual() == CADENA ||
                   Actual() == LOGICO ||
                   Actual() == VACIA;
        }

        // FUNCION DIAGRAMA 18
        void Funcion()
        {
            Recibir(FUNCION);

            TipoDato();

            Recibir(ID);

            Recibir(PAR_ABRE);

            if (EsTipo())
            {
                Parametros();
            }

            Recibir(PAR_CIERRA);

            // BLOQUE DE FUNCION
            BloqueFuncion();
        }

        // BLOQUE FUNCION
        void BloqueFuncion()
        {
            Recibir(INICIO);

            // DECLARACIONES
            while (EsTipo())
            {
                DeclaracionVar();
            }

            // INSTRUCCIONES
            while (Actual() != FIN &&
                   Actual() != -1)
            {
                Instruccion();
            }

            Recibir(FIN);
        }

        // PARAMETROS DIAGRAMA 19
        void Parametros()
        {
            TipoDato();
            Recibir(ID);
            while (Actual() == PUNTOCOMA)
            {
                Recibir(PUNTOCOMA);
                TipoDato();
                Recibir(ID);
            }
        }

        // INSTRUCCIONES DIAGRAMA 20
        void Instruccion()
        {
            if (EsTipo())
            {
                DeclaracionVar();
            }
            //else if (Actual() == ID)
            //{
            //    Asignacion();
            //}
            else if (Actual() == ID)
            {
                if (indice + 1 < listaTokens.Count &&
                    listaTokens[indice + 1] == PAR_ABRE)
                {
                    LlamadaFuncion();
                    Recibir(PUNTOCOMA);
                }
                else
                {
                    Asignacion();
                }
            }
            else if (Actual() == ESCRIBIR)
            {
                Escritura();
            }
            else if (Actual() == LEER)
            {
                Lectura();
            }
            else if (Actual() == MIENTRAS)
            {
                While();
            }
            else if (Actual() == HACER)
            {
                DoWhile();
            }
            else if (Actual() == DESDE)
            {
                For();
            }
            else if (Actual() == SI)
            {
                Decision();
            }
            else if (Actual() == ROMPER)
            {
                Recibir(ROMPER);
                Recibir(PUNTOCOMA);
            }
            else if (Actual() == REGRESA)
            {
                Recibir(REGRESA);
                Expresion();
                Recibir(PUNTOCOMA);
            }
            else if (Actual() == LLAVE_ABRE)
            {
                BloqueINS();
            }
            else if (Actual() == FIN)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"La palabra reservada 'fin' no es válida en esta posición.");
            }
            else if (Actual() == SINO)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"La palabra reservada 'sino' apareció sin un bloque SI válido.");
            }
            else if (Actual() == LLAVE_CIERRA)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Se encontró una llave de cierre '}}' sin una llave de apertura correspondiente.");
            }
            else if (Actual() == PAR_CIERRA)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Se encontró ')' sin una apertura correspondiente.");
            }
            else
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Instrucción inválida cerca de '{LexActual()}'.");
            }
        }
        // LECTURA
        void Lectura()
        {
            Recibir(LEER);

            if (Actual() != PAR_ABRE)
                ErrorParentesisAbre("de leer");

            Recibir(PAR_ABRE);

            if (Actual() == CADENA_TXT)
            {
                Recibir(CADENA_TXT);
                Recibir(COMA);
            }

            Recibir(ID);

            while (Actual() == COMA)
            {
                Recibir(COMA);
                Recibir(ID);
            }

            if (Actual() != PAR_CIERRA)
                ErrorParentesisCierra("la instrucción leer");

            Recibir(PAR_CIERRA);

            if (Actual() == PAR_CIERRA)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Se encontró ')' sin una apertura correspondiente.");
            }

            if (Actual() != PUNTOCOMA)
            {
                ErrorPuntoComa();
            }

            Recibir(PUNTOCOMA);
        }
        // ESCRITURA
        void Escritura()
        {
            Recibir(ESCRIBIR);

            if (Actual() != PAR_ABRE)
                ErrorParentesisAbre("de escribir");

            Recibir(PAR_ABRE);

            Expresion();

            while (Actual() == COMA)
            {
                Recibir(COMA);
                Expresion();
            }

            if (Actual() != PAR_CIERRA)
                ErrorParentesisCierra("la instrucción escribir");

            Recibir(PAR_CIERRA);

            if (Actual() == PAR_CIERRA)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Se encontró ')' sin una apertura correspondiente.");
            }

            if (Actual() != PUNTOCOMA)
            {
                ErrorPuntoComa();
            }

            Recibir(PUNTOCOMA);
        }
        // WHILE
        void While()
        {
            Recibir(MIENTRAS);

            if (Actual() != PAR_ABRE)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Se esperaba '(' después de 'mientras'.");
            }

            Recibir(PAR_ABRE);

            Expresion();

            if (Actual() != PAR_CIERRA)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Falta ')' para cerrar la condición de 'mientras'.");
            }

            Recibir(PAR_CIERRA);

            if (Actual() != LLAVE_ABRE)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Se esperaba '{{' para iniciar el bloque del MIENTRAS.");
            }

            BloqueINS();
        }

        // DO WHILE
        void DoWhile()
        {
            Recibir(HACER);

            if (Actual() != LLAVE_ABRE)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Se esperaba '{{' para iniciar el bloque del HACER.");
            }

            BloqueINS();

            Recibir(MIENTRAS);

            if (Actual() != PAR_ABRE)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Se esperaba '(' después de 'mientras'.");
            }

            Recibir(PAR_ABRE);

            Expresion();

            if (Actual() != PAR_CIERRA)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Falta ')' para cerrar la condición de 'mientras'.");
            }

            Recibir(PAR_CIERRA);
        }

        // FOR
        void For()
        {
            Recibir(DESDE);

            Recibir(ID);

            Recibir(114);

            Expresion();

            Recibir(HASTA);

            Expresion();

            if (Actual() == LLAVE_ABRE)
            {
                BloqueINS();
            }
            else
            {
                Instruccion();
            }
        }

        // ASIGNACION DIAGRAMA 21
        void Asignacion()
        {
            Recibir(ID);
            // ++
            if (Actual() == 119)
            {
                Recibir(119);
            }
            // --
            else if (Actual() == 120)
            {
                Recibir(120);
            }
            // =
            else if (Actual() == 114)
            {
                Recibir(114);

                Expresion();
            }
            // +=
            else if (Actual() == 115)
            {
                Recibir(115);

                Expresion();
            }
            // -=
            else if (Actual() == 116)
            {
                Recibir(116);

                Expresion();
            }
            // *=
            else if (Actual() == 117)
            {
                Recibir(117);

                Expresion();
            }
            // /=
            else if (Actual() == 118)
            {
                Recibir(118);

                Expresion();
            }

            else
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}: " +
                    $"Asignación inválida cerca de '{LexActual()}'");
            }

            Recibir(PUNTOCOMA);
        }
        // EXPRESION DIAGRAMA 22
        void Expresion()
        {
            ExpresionSimple();

            while (
                Actual() == 121 ||//==
                Actual() == 122 ||//<>
                Actual() == 123 ||//>
                Actual() == 124 ||//<
                Actual() == 125 ||//>=
                Actual() == 126)//<=
            {
                indice++;

                ExpresionSimple();
            }
        }
        // EXPRESION SIMPLE DIAGRAMA 23
        void ExpresionSimple()
        {
            Termino();

            while (
                Actual() == 107 || // +
                Actual() == 108 || // -
                Actual() == OR)
            {
                int op = Actual();

                indice++;
                // VALIDAR OPERANDO DESPUES DE OR
                if (op == OR)
                {
                    if (
                        Actual() != ID &&
                        Actual() != NUM &&
                        Actual() != NUMREAL &&
                        Actual() != CADENA_TXT &&
                        Actual() != VERDADERO &&
                        Actual() != FALSO &&
                        Actual() != PAR_ABRE &&
                        Actual() != NOT)
                    {
                        throw new Exception(
                            $"Error sintáctico en línea {LineaActual()}: " +
                            $"Se esperaba expresión después de 'Or'");
                    }
                }

                Termino();
            }
        }
        // TERMINO DIAGRAMA 24
        void Termino()
        {
            Factor();

            while (
                Actual() == 109 || // *
                Actual() == 110 || // /
                Actual() == MOD ||
                Actual() == POT ||
                Actual() == DIVENTERA ||
                Actual() == AND)
            {
                int op = Actual();

                indice++;
                // VALIDAR OPERANDO DESPUES DE AND
                if (op == AND)
                {
                    if (
                        Actual() != ID &&
                        Actual() != NUM &&
                        Actual() != NUMREAL &&
                        Actual() != CADENA_TXT &&
                        Actual() != VERDADERO &&
                        Actual() != FALSO &&
                        Actual() != PAR_ABRE &&
                        Actual() != NOT)
                    {
                        throw new Exception(
                            $"Error sintáctico en línea {LineaActual()}: " +
                            $"Se esperaba expresión después de 'And'");

                    }
                }

                Factor();
            }
        }

        // FACTOR DIAGRAMA 25
        void Factor()
        {
            if (Actual() == OR)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Se esperaba expresión después de 'Or'");
            }

            if (Actual() == AND)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Se esperaba expresión después de 'And'");
            }
            // ID
            if (Actual() == ID)
            {
                // llamada funcion
                if (indice + 1 < listaTokens.Count &&
                    listaTokens[indice + 1] == PAR_ABRE)
                {
                    LlamadaFuncion();
                }
                else
                {
                    Recibir(ID);

                    // id++
                    if (Actual() == 119)
                    {
                        Recibir(119);
                    }

                    // id--
                    else if (Actual() == 120)
                    {
                        Recibir(120);
                    }
                }
            }
            // NUMEROS Y CADENAS
            else if (
                Actual() == NUM ||
                Actual() == NUMREAL ||
                Actual() == CADENA_TXT ||
                Actual() == VERDADERO ||
                Actual() == FALSO)
            {
                indice++;
            }
            // NOT
            else if (Actual() == NOT)
            {
                Recibir(NOT);
                // VALIDAR OPERANDO DESPUES DE NOT
                if (
                    Actual() != ID &&
                    Actual() != NUM &&
                    Actual() != NUMREAL &&
                    Actual() != CADENA_TXT &&
                    Actual() != VERDADERO &&
                    Actual() != FALSO &&
                    Actual() != PAR_ABRE &&
                    Actual() != NOT)
                {
                    throw new Exception(
                        $"Error sintáctico en línea {LineaActual()}: " +
                        $"Se esperaba expresión después de 'Not'");
                }

                Expresion();
            }

            // ( EXPRESION )
            else if (Actual() == PAR_ABRE)
            {
                Recibir(PAR_ABRE);

                Expresion();

                Recibir(PAR_CIERRA);
            }
            // ERROR
            else
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}: " +
                    $"Factor inválido cerca de '{LexActual()}'");
            }
        }

        // BLOQUE INS DIAGRAMA 27
        void BloqueINS()
        {
            int lineaInicio = LineaActual();

            if (Actual() != LLAVE_ABRE)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Se esperaba '{{' para iniciar un bloque.");
            }

            Recibir(LLAVE_ABRE);

            while (Actual() != LLAVE_CIERRA)
            {
                // FIN DEL ARCHIVO
                if (Actual() == -1)
                {
                    throw new Exception(
                        $"Error sintáctico:\n" +
                        $"Falta '}}' para cerrar el bloque iniciado en la línea {lineaInicio}.");
                }

                // APARECIÓ FIN ANTES DE }
                if (Actual() == FIN)
                {
                    throw new Exception(
                        $"Error sintáctico en línea {LineaActual()}:\n" +
                        $"Falta '}}' para cerrar el bloque iniciado en la línea {lineaInicio}.");
                }

                // APARECIÓ SINO ANTES DE }
                if (Actual() == SINO)
                {
                    throw new Exception(
                        $"Error sintáctico en línea {LineaActual()}:\n" +
                        $"Falta '}}' para cerrar el bloque iniciado en la línea {lineaInicio}.");
                }

                Instruccion();
            }
            Recibir(LLAVE_CIERRA);
        }

        // LLAMADA FUNCION
        void LlamadaFuncion()
        {
            Recibir(ID);

            Recibir(PAR_ABRE);

            if (Actual() != PAR_CIERRA)
            {
                Expresion();

                while (Actual() == COMA)
                {
                    Recibir(COMA);

                    Expresion();
                }
            }
            Recibir(PAR_CIERRA);
        }

        // DECISION
        void Decision()
        {
            Recibir(SI);

            if (Actual() != PAR_ABRE)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Se esperaba '(' después de 'si'.");
            }

            Recibir(PAR_ABRE);

            Expresion();

            if (Actual() != PAR_CIERRA)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Falta ')' para cerrar la condición del SI.");
            }

            Recibir(PAR_CIERRA);

            if (Actual() != ENTONCES)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Falta la palabra reservada 'entonces'.");
            }

            Recibir(ENTONCES);

            // ENTONCES -> instrucción o bloque
            if (Actual() == LLAVE_ABRE)
            {
                BloqueINS();
            }
            else
            {
                Instruccion();
            }

            // SINO opcional
            if (Actual() == SINO)
            {
                Recibir(SINO);

                // SINO -> instrucción o bloque
                if (Actual() == LLAVE_ABRE)
                {
                    BloqueINS();
                }
                else
                {
                    Instruccion();
                }
            }
        }

        // BOTON ABRIR
        private void btnAbrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrir =
                new OpenFileDialog();

            abrir.Filter =
                "Archivos TXT|*.txt";

            if (abrir.ShowDialog() ==
                DialogResult.OK)
            {
                txtCadena.Text =
                    File.ReadAllText(abrir.FileName);
            }
        }
    }
}