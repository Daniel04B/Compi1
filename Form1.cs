//using System;
////using System.Text.RegularExpressions;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Security.Cryptography.X509Certificates;
//using System.Windows.Forms;

//namespace Compi1
//{
//    public partial class Form1 : Form
//    {

//        #region FORM1

//        public Form1()
//        {
//            InitializeComponent();

//            #region NumLineas
//            // Asegura que no haya ajuste de línea
//            txtCadena.WordWrap = false;

//            //eventos que pueden mover el texto
//            txtCadena.VScroll += ActualizaNumeros;
//            txtCadena.HScroll += ActualizaNumeros;
//            txtCadena.TextChanged += ActualizaNumeros;
//            txtCadena.SelectionChanged += ActualizaNumeros;
//            txtCadena.Resize += ActualizaNumeros;
//            txtCadena.FontChanged += ActualizaNumeros;
//            // Evento para pintar el panel
//            pnlNumerosLinea.Paint += pnlNumerosLinea_Paint;

//            // Evita el parpadeo al redibujar
//            typeof(Panel).InvokeMember("DoubleBuffered",
//                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
//                null, pnlNumerosLinea, new object[] { true });
//            #endregion
//        }

//        // FORM LOAD
//        private void Form1_Load(object sender, EventArgs e)
//        {
//            dgvTokens.Columns.Add("Lexema", "Lexema");
//            dgvTokens.Columns.Add("Token", "Token");
//            dgvTokens.Columns.Add("Linea", "Linea");
//            //Agregar columnas para la SEMANTICA EN EL dgvSemantica
//            dgvSemantica.Columns.Add("Nombre", "Nombre");
//            dgvSemantica.Columns.Add("Categoria", "Categoria");
//            dgvSemantica.Columns.Add("Tipo", "Tipo");
//            dgvSemantica.Columns.Add("Ambito", "Ambito");
//            dgvSemantica.Columns.Add("Arreglo", "Arreglo");
//            dgvSemantica.Columns.Add("Linea", "Linea");
//            //Agregar columnas para el POLISH EN EL dgvPolish
//            dgvPolish.Columns.Add("colDir", "Dirección");
//            dgvPolish.Columns.Add("colMne", "Mnemónico");
//            dgvPolish.Columns.Add("colOp", "Operando");
//            #region  area de notificacion
//            notifyIcon1.Text = " CompiladorJD";
//            notifyIcon1.BalloonTipTitle = " #Hello World";
//            notifyIcon1.BalloonTipText = "Bienvenido a CompiladorJD";
//            notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
//            this.Click += new EventHandler(notifyIcon1_Click);

//            notifyIcon1.Visible = true;
//            notifyIcon1.ShowBalloonTip(3000);
//            #endregion

//        }

//        #endregion

//        #region VARIABLES Y CONSTANTES

//        //variables globales
//        // LISTAS5

//        List<int> listaTokens = new List<int>(); //almacena el token que fue reconocido
//        List<string> listaLexemas = new List<string>();//almacena el texto del que fue reconocido
//        List<int> listaLineas = new List<int>(); //guarda la linea en la que fue reconocido el token/lexema

//        int indice = 0; //Posicion del token que se esta analizando en el parser

//        Stack<List<int>> pilaBreaks = new Stack<List<int>>();
//        private GeneradorPolish polish = new GeneradorPolish();
//        private int dirSaltoPrincipal = -1; // Dirección de salto al final del programa principal

//        #region PALABRAS RESERVADAS
//        // PALABRAS RESERVADAS
//        const int PROYECTO = 200;
//        const int INICIO = 201;
//        const int FIN = 202;
//        const int ENTERO = 203;
//        const int REAL_TIPO = 204;
//        const int CADENA = 205;
//        const int LOGICO = 206;
//        const int VACIA = 207;
//        const int FUNCION = 208;

//        const int DESDE = 210;
//        const int HASTA = 211;
//        const int HACER = 212;
//        const int MIENTRAS = 213;
//        const int LEER = 214;
//        const int ESCRIBIR = 215;
//        const int ROMPER = 216;
//        const int REGRESA = 217;

//        const int OR = 218;
//        const int AND = 219;
//        const int NOT = 220;

//        const int FALSO = 221;
//        const int VERDADERO = 222;

//        const int SI = 223;
//        const int ENTONCES = 224;
//        const int SINO = 225;
//        #endregion

//        #region tokens y simbolos
//        // TOKENS
//        const int ID = 101;
//        const int NUM = 102;
//        const int NUMREAL = 103;
//        const int CADENA_TXT = 104;
//        // SÍMBOLOS
//        const int PUNTOCOMA = 300;
//        const int COMA = 301;
//        const int MOD = 302;
//        const int POT = 303;
//        const int DIVENTERA = 304;

//        const int PAR_ABRE = 400;
//        const int PAR_CIERRA = 401;
//        const int LLAVE_ABRE = 402;
//        const int LLAVE_CIERRA = 403;
//        //SEMANTICA: AGREGUE LOS CORCHETES PARA LOS ARREGLOS
//        const int CORCHETE_ABRE = 404;
//        const int CORCHETE_CIERRA = 405;
//        #endregion

//        // PALABRAS RESERVADAS = PR
//        //Dictionary<string, int> PR = new Dictionary<string, int>()
//        Dictionary<string, int> PR = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
//        {
//           {"Proyecto", PROYECTO},
//           {"inicio", INICIO},
//           {"fin", FIN},
//           {"entero", ENTERO},
//           {"real", REAL_TIPO},
//           {"cadena", CADENA},
//           {"logico", LOGICO},
//           {"vacia", VACIA},
//           {"funcion", FUNCION},
//           {"desde", DESDE},
//           {"hasta", HASTA},
//           {"hacer", HACER},
//           {"mientras", MIENTRAS},
//           {"leer", LEER},
//           {"escribir", ESCRIBIR},
//           {"romper", ROMPER},
//           {"regresa", REGRESA},

//           {"Or", OR},
//           {"And", AND},
//           {"Not", NOT},

//           {"falso", FALSO},
//           {"verdadero", VERDADERO},
//           {"si", SI},
//           {"entonces", ENTONCES},
//           {"sino", SINO}
//        };

//        // MATRIZ
//        int[,] matriz = new int[22, 20]
//        {
//         //a...z/A...Z 0...9   _   .   e   +   -   ¡	!	#	/	=	>	<	*	EOL	EOF	O.C	TAB	ESP
//            { 1,4,0,0,1,15,16,10,0,11,17,18,19,20,21,0,0,0,0,0 },
//            { 1,1,2,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101 },
//            { 3,3,2,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1 },
//            { 3,3,2,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101 },
//            { 102,4,102,5,7,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102 },
//            { -2,6,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2 },
//            { 103,6,103,103,7,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103 },
//            { -3,9,-3,-3,-3,8,8,-3,-3,-3,-3,-3,-3,-3,-3,-3,-3,-3,-3,-3 },
//            { -2,9,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2,-2 },
//            { 103,9,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103 },
//            { 10,10,10,10,10,10,10,10,104,10,10,10,10,10,10,-4,-4,10,-4,-4 },
//            { 14,14,14,14,14,14,14,14,14,12,14,14,14,14,14,105,105,14,14,14 },
//            { 12,12,12,12,12,12,12,12,12,13,12,12,12,12,12,12,-5,12,12,12 },
//            { 12,12,12,12,12,12,12,12,12,106,12,12,12,12,12,12,-5,12,12,12 },
//            { 14,14,14,14,14,14,14,14,14,14,14,14,14,14,14,105,105,14,14,14 },
//            { 107,107,107,107,107,119,107,107,107,107,107,115,107,107,107,107,107,107,107,107 },
//            { 108,108,108,108,108,108,120,108,108,108,108,116,108,108,108,108,108,108,108,108 },
//            { 110,110,110,110,110,110,110,110,110,110,110,118,110,110,110,110,110,110,110,110 },
//            { 114,114,114,114,114,114,114,114,114,114,114,121,114,114,114,114,114,114,114,114 },
//            { 123,123,123,123,123,123,123,123,123,123,123,125,123,123,123,123,123,123,123,123 },
//            { 124,124,124,124,124,124,124,124,124,124,124,126,122,124,124,124,124,124,124,124 },
//            { 109,109,109,109,109,109,109,109,109,109,109,117,109,109,109,109,109,109,109,109 }
//        };

//        #endregion

//        #region TABLA DE SÍMBOLOS Y ESTRUCTURAS SEMÁNTICAS

//        //SEMANTICA: Se agrego para la semantica clase para la tabla de simbolos
//        class Simbolo /// Almacena variables y arreglos (tipo, línea y dimensiones)
//        {
//            public string Nombre { get; set; }
//            public int Tipo { get; set; }
//            public int Linea { get; set; }
//            //SEMANTICA: Agregue el tipo de dato para los arreglos, para poder declarar arreglos de hasta 2 dimensiones
//            public bool EsArreglo { get; set; }
//            public List<int> Dimensiones { get; set; }
//            public object Valor { get; set; } // Almacena el valor de la variable o arreglo
//        }

//        class FuncionSimbolo // Registra la firma de una función y su diccionario de ámbito local
//        {
//            public string Nombre { get; set; }
//            public int TipoRetorno { get; set; }
//            public int Linea { get; set; }
//            public List<Simbolo> Parametros { get; set; }

//            public Dictionary<string, Simbolo> Locales { get; set; } =
//                new Dictionary<string, Simbolo>(StringComparer.OrdinalIgnoreCase);

//        }

//        class ResultadoExpresion// Retorna el tipo y dimensiones al evaluar un argumento o expresion, para poder verificar la compatibilidad de tipos y dimensiones en asignaciones y llamadas a funciones
//        {
//            public int Tipo { get; set; }
//            public bool EsArreglo { get; set; }
//            public List<int> Dimensiones { get; set; }
//        }
//        // Tabla para variables de alcance global 
//        Dictionary<string, Simbolo> tablaSimbolos = new Dictionary<string, Simbolo>(StringComparer.OrdinalIgnoreCase);
//        // Registro global de funciones declaradas en el programa
//        Dictionary<string, FuncionSimbolo> tablaFunciones = new Dictionary<string, FuncionSimbolo>(StringComparer.OrdinalIgnoreCase);
//        // Apunta en el diccionario de variables locales de la función actual (null en ámbito global)
//        Dictionary<string, Simbolo> tablaLocal = null;
//        //tipo de retorno de la funcion en analisis
//        int TipoRetornoActual = VACIA;
//        //True si hubo regresa
//        bool huboRegresa = false;
//        //si esta dentro de un ciclo
//        int nivelCiclo = 0;

//        // Valida que el identificador no exista en el ámbito local y lo registra 
//        void DeclararSimboloLocal(string nombre, int tipo, int linea, bool esArreglo, List<int> dimensiones = null)
//        {
//            if (tablaLocal == null)
//            {
//                throw new Exception(
//                    $"Error semantico en linea {linea}:\n" +
//                    $"No se puede declarar un símbolo fuera de una función.");
//            }
//            if (tablaLocal.ContainsKey(nombre))
//            {
//                Simbolo anterior = tablaLocal[nombre];
//                throw new Exception(
//                    $"Error semantico en linea {linea}:\n" +
//                    $"El identificador '{nombre}' ya ha sido declarado en esta función en la línea {anterior.Linea}.");
//            }
//            tablaLocal.Add(nombre, new Simbolo
//            {
//                Nombre = nombre,
//                Tipo = tipo,
//                Linea = linea,
//                EsArreglo = esArreglo,
//                Dimensiones = dimensiones ?? new List<int>()
//            });
//        }

//        #endregion

//        #region ANALIZADOR LÉXICO (LEXER)

//        // GET COLUMNA
//        int GetColumna(char c, int estado)
//        {
//            if (c == '\n') return 15;
//            if (c == '\0') return 16;
//            if (c == '\t') return 18;
//            if (c == ' ') return 19;
//            if (c == '\r') return 19;
//            if (c == 'e' || c == 'E')
//            {
//                if (estado == 4 || estado == 6)
//                    return 4;
//            }
//            if (char.IsLetter(c)) return 0;
//            if (char.IsDigit(c)) return 1;

//            switch (c)
//            {
//                case '_': return 2;
//                case '.': return 3;
//                case '+': return 5;
//                case '-': return 6;
//                case '¡': return 7;
//                case '!': return 8;
//                case '#': return 9;
//                case '/': return 10;
//                case '=': return 11;
//                case '>': return 12;
//                case '<': return 13;
//                case '*': return 14;
//            }
//            return 17;
//        }

//        // ADD TOKEN: Agrega un token a la lista y al DataGridView
//        void Add(string lex, int tok, int linea)
//        {
//            dgvTokens.Rows.Add(lex, tok, linea);
//            //dgvSemantica.Rows.Add(lex, NombreToken(tok), linea);
//            listaLexemas.Add(lex);
//            listaTokens.Add(tok);
//            listaLineas.Add(linea);
//        }

//        #endregion

//        #region ANALIZADOR SINTÁCTICO (PARSER)

//        // UTILIDADES PARSER
//        int Actual()
//        {
//            if (indice < listaTokens.Count)
//                return listaTokens[indice];

//            return -1;
//        }

//        string LexActual()
//        {
//            if (indice < listaLexemas.Count)
//                return listaLexemas[indice];

//            return "EOF";
//        }

//        int LineaActual()
//        {
//            if (indice < listaLineas.Count)
//                return listaLineas[indice];

//            return 1;
//        }

//        string NombreToken(int token)
//        {
//            switch (token)
//            {
//                case ID: return "identificador";
//                case NUM: return "número entero";
//                case NUMREAL: return "número real";
//                case CADENA_TXT: return "cadena";

//                case PROYECTO: return "Proyecto";
//                case INICIO: return "inicio";
//                case FIN: return "fin";

//                case ENTERO: return "entero";
//                case REAL_TIPO: return "real";
//                case CADENA: return "cadena";
//                case LOGICO: return "logico";
//                case VACIA: return "vacia";

//                case FUNCION: return "funcion";

//                case SI: return "si";
//                case ENTONCES: return "entonces";
//                case SINO: return "sino";

//                case MIENTRAS: return "mientras";
//                case HACER: return "hacer";
//                case DESDE: return "desde";
//                case HASTA: return "hasta";

//                case LEER: return "leer";
//                case ESCRIBIR: return "escribir";

//                case REGRESA: return "regresa";
//                case ROMPER: return "romper";

//                case PAR_ABRE: return "(";
//                case PAR_CIERRA: return ")";
//                case LLAVE_ABRE: return "{";
//                case LLAVE_CIERRA: return "}";
//                // SEMANTICA: agregue los corchetes para los arreglos
//                case CORCHETE_ABRE: return "[";
//                case CORCHETE_CIERRA: return "]";

//                case PUNTOCOMA: return ";";
//                case COMA: return ",";

//                case OR: return "Or";
//                case AND: return "And";
//                case NOT: return "Not";

//                case 107: return "+";
//                case 108: return "-";
//                case 109: return "*";
//                case 110: return "/";

//                case 114: return "=";

//                case 115: return "+=";
//                case 116: return "-=";
//                case 117: return "*=";
//                case 118: return "/=";

//                case 119: return "++";
//                case 120: return "--";

//                case 121: return "==";
//                case 122: return "<>";
//                case 123: return ">";
//                case 124: return "<";
//                case 125: return ">=";
//                case 126: return "<=";

//                default:
//                    return token.ToString();
//            }
//        }

//        #region RecibirDato
//        void Recibir(int esperado)
//        {
//            if (Actual() == esperado)
//            {
//                indice++;
//                return;
//            }

//            throw new Exception(
//                $"Error sintáctico en línea {LineaActual()}:\n" +
//                $"Token encontrado : '{LexActual()}'\n" +
//                $"Token esperado   : '{NombreToken(esperado)}'");
//        }
//        #endregion

//        #region ERRORES;()
//        void ErrorPuntoComa()
//        {
//            throw new Exception(
//                $"Error sintáctico en línea {LineaActual()}:\n" +
//                $"Falta ';'.");
//        }

//        void ErrorParentesisAbre(string contexto)
//        {
//            throw new Exception(
//                $"Error sintáctico en línea {LineaActual()}:\n" +
//                $"Se esperaba '(' después de {contexto}.");
//        }

//        void ErrorParentesisCierra(string contexto)
//        {
//            throw new Exception(
//                $"Error sintáctico en línea {LineaActual()}:\n" +
//                $"Falta ')' para cerrar {contexto}.");
//        }
//        #endregion


//        #endregion

//        #region ANALIZADOR SINTÁCTICO - REGLAS DE LA GRAMÁTICA

//        // PROGRAMA DIAGRAMA 14
//        void Programa()
//        {
//            Recibir(PROYECTO);
//            Recibir(ID);
//            Recibir(PUNTOCOMA);

//            // --- NUEVO: pasada 1 ---
//            int indiceGuardado = indice;
//            RecolectarFirmasFunciones();
//            indice = indiceGuardado;
//            // -----------------------

//            //POLISH Direccion 000 hace brinco incondicional al bloque principal
//            dirSaltoPrincipal = -1;

//            while (Actual() != INICIO && Actual() != -1)
//            {
//                if (Actual() == ID)
//                {
//                    throw new Exception(
//                        $"Error sintáctico en línea {LineaActual()}: " +
//                        $"Se esperaba '#' para comentario");
//                }

//                if (EsTipo())
//                    DeclaracionVar();
//                else if (Actual() == FUNCION)
//                {
//                    // POLISH: salta las funciones solo una vez, después de inicializar globales
//                    if (dirSaltoPrincipal == -1)
//                        dirSaltoPrincipal = polish.Emitir("JMP", "???");

//                    Funcion();
//                }
//                else
//                    throw new Exception(
//                        $"Error sintáctico en línea {LineaActual()}: " +
//                        $"Token inválido cerca de '{LexActual()}'");
//            }

//            BloquePrincipal();
//        }

//        // BLOQUE PRINCIPAL DIAGRAMA 15
//        void BloquePrincipal()
//        {
//            Recibir(INICIO);

//            //POLISH:Parcha la direccion 000 con la direccion actual donde inicia el bloque principal
//            //polish.Parchar(dirSaltoPrincipal, polish.DirActual);
//            if (dirSaltoPrincipal != -1)
//                polish.Parchar(dirSaltoPrincipal, polish.DirActual); // usa el nombre real de tu método
//            while (Actual() != -1)
//            {
//                if (Actual() == FIN)
//                    break;

//                Instruccion();
//            }

//            Recibir(FIN);

//            //POLISH: Finaliza la ejecucion del programa
//            polish.Emitir("HALT");
//        }

//        // DECLARACION DE VARIABLES DIAGRAMA 16
//        //AGREGRAR SEMANTICA, MODIFICAR PARA QUE PERMITA DECLARAR ARREGLOS DE HASTA 2 DIMENSIONES Y SE PUEDAN INICIALIZAR AL MOMENTO DE DECLARARLOS
//        //se tiene Tipo de dato - Id - tamaño PE: entero arreglo [2];
//        //falta inicializar tipo de dato - id - tamaño - = - declaracion 
//        //PE para un arreglo: entero arreglo[3] = {1,2,3,4,5}
//        // o dos arreglos: entero arreglo[3][2] = {{1,2,3}, {1,2}}
//        void DeclaracionVar()
//        {

//            int tipo = Actual();

//            TipoDato();

//            // Primer identificador
//            string nombre = LexActual();
//            int linea = LineaActual();

//            Recibir(ID);

//            // Lee las dimensiones del arreglo
//            List<int> dimensiones = LeerDimensionesArreglo();
//            bool esArreglo = dimensiones.Count > 0;

//            // Regla 1 Semántica: verificar identificador duplicado
//            if (tablaLocal != null)
//            {
//                DeclararSimboloLocal(nombre, tipo, linea, esArreglo, dimensiones);
//            }
//            else
//            {
//                DeclararSimbolo(nombre, tipo, linea, esArreglo, dimensiones);
//            }

//            // Inicialización 
//            if (Actual() == 114)
//            {
//                Recibir(114);

//                if (esArreglo)
//                {
//                    InicializarArreglo(nombre, tipo, dimensiones);
//                }
//                else
//                {
//                    // Guardar el valor inicial cuando sea
//                    // una variable entera con un numero entero.
//                    if (tipo == ENTERO && Actual() == NUM)
//                    {
//                        int valorInicial = int.Parse(LexActual());

//                        Simbolo simboloActual = ObtenerSimbolo(nombre);
//                        simboloActual.Valor = valorInicial;
//                    }

//                    int tipoExpresion = Expresion();

//                    if (!TiposCompatiblesAsignacion(tipo, tipoExpresion))
//                    {
//                        throw new Exception(
//                            $"Error semantico en linea {LineaActual()}:\n" +
//                            $"No se puede asignar un valor de tipo " +
//                            $"'{NombreTipo(tipoExpresion)}' a una variable de tipo " +
//                            $"'{NombreTipo(tipo)}'.");
//                    }
//                    polish.Emitir("STORE", nombre); //POLISH: guarda el valor inicial en la variable
//                }
//            }

//            // Siguientes identificadores
//            while (Actual() == COMA)
//            {
//                Recibir(COMA);

//                nombre = LexActual();
//                linea = LineaActual();

//                Recibir(ID);

//                // Cada identificador puede tener sus propias dimensiones
//                dimensiones = LeerDimensionesArreglo();
//                esArreglo = dimensiones.Count > 0;

//                // Regla 1 Semántica
//                if (tablaLocal != null)
//                {
//                    DeclararSimboloLocal(nombre, tipo, linea, esArreglo, dimensiones);
//                }
//                else
//                {
//                    DeclararSimbolo(nombre, tipo, linea, esArreglo, dimensiones);
//                }

//                // Inicialización
//                // Inicialización
//                if (Actual() == 114)
//                {
//                    Recibir(114);

//                    if (esArreglo)
//                    {
//                        InicializarArreglo(nombre, tipo, dimensiones);
//                    }
//                    else
//                    {
//                        // Guardar el valor inicial
//                        if (tipo == ENTERO && Actual() == NUM)
//                        {
//                            int valorInicial = int.Parse(LexActual());

//                            Simbolo simboloActual = ObtenerSimbolo(nombre);
//                            simboloActual.Valor = valorInicial;
//                        }

//                        int tipoExpresion = Expresion();

//                        if (!TiposCompatiblesAsignacion(tipo, tipoExpresion))
//                        {
//                            throw new Exception(
//                                $"Error semantico en linea {LineaActual()}:\n" +
//                                $"No se puede asignar un valor de tipo " +
//                                $"'{NombreTipo(tipoExpresion)}' a una variable de tipo " +
//                                $"'{NombreTipo(tipo)}'.");
//                        }
//                        polish.Emitir("STORE", nombre);
//                    }
//                }
//            }
//            Recibir(PUNTOCOMA);
//        }

//        // TIPO DE DATO DIAGRAMA 17
//        void TipoDato()
//        {
//            if (EsTipo())
//            {
//                indice++;
//            }
//            else
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}: " +
//                    $"Tipo inválido");
//            }
//        } 
//        bool EsTipo()
//        {
//            return Actual() == ENTERO ||
//                   Actual() == REAL_TIPO ||
//                   Actual() == CADENA ||
//                   Actual() == LOGICO ||
//                   Actual() == VACIA;
//        }

//        // FUNCION DIAGRAMA 18
//        //SEMANTICA REALICE CAMBIOS
//        void Funcion()
//        {
//            int lineaFuncion = LineaActual();

//            Recibir(FUNCION);

//            int tipoRetorno = Actual();
//            TipoDato();

//            string nombre = LexActual();
//            Recibir(ID);

//            Recibir(PAR_ABRE);
//            List<Simbolo> parametros = new List<Simbolo>();
//            if (EsTipo())
//                parametros = Parametros();
//            Recibir(PAR_CIERRA);

//            // La firma ya se registró en la pasada 1
//            if (!tablaFunciones.ContainsKey(nombre))
//            {
//                tablaFunciones.Add(nombre, new FuncionSimbolo
//                {
//                    Nombre = nombre,
//                    TipoRetorno = tipoRetorno,
//                    Linea = lineaFuncion,
//                    Parametros = parametros
//                });
//            }

//            tablaLocal = tablaFunciones[nombre].Locales;
//            tablaLocal.Clear();

//            TipoRetornoActual = tablaFunciones[nombre].TipoRetorno;
//            huboRegresa = false;

//            foreach (Simbolo parametro in tablaFunciones[nombre].Parametros)
//            {
//                if (tablaLocal.ContainsKey(parametro.Nombre))
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {parametro.Linea}:\n" +
//                        $"El parametro '{parametro.Nombre}' ya fue declarado en esta funcion");
//                }
//                tablaLocal.Add(parametro.Nombre, parametro);
//            }
//            // POLISH: marca el inicio de la función y recibe los parámetros desde la pila
//            polish.Emitir("FUNC", nombre);
//            var listaParams = tablaFunciones[nombre].Parametros;
//            for (int k = listaParams.Count - 1; k >= 0; k--)
//            {
//                polish.Emitir("STORE", listaParams[k].Nombre);
//            }

//            BloqueFuncion();

//            // Función no vacía debe tener al menos un regresa
//            if (TipoRetornoActual != VACIA && !huboRegresa)
//            {
//                throw new Exception(
//                    $"Error semantico en linea {LineaActual()}:\n" +
//                    $"La función '{nombre}' de tipo '{NombreTipo(TipoRetornoActual)}' " +
//                    $"debe contener al menos una instrucción 'regresa'.");
//            }
//            // POLISH: asegura el retorno al final de funciones vacías
//            if (TipoRetornoActual == VACIA)
//            {
//                polish.Emitir("RET");
//            }

//            TipoRetornoActual = VACIA;
//            huboRegresa = false;
//            tablaLocal = null;
//        }

//        // BLOQUE FUNCION DIAGRAMA 29
//        //AGREGAR SEMANTICA, PERMITIR QUE SE PUEDAN DECLARAR VARIABLES EN CUALQUIER LUGAR DE LA FUNCION
//        void BloqueFuncion()
//        {
//            Recibir(INICIO);

//            while (Actual() != FIN && Actual() != -1)
//            {
//                if (EsTipo())
//                {
//                    DeclaracionVar();
//                }
//                else
//                {
//                    Instruccion();
//                }
//            }

//            Recibir(FIN);
//        }

//        // PARAMETROS DIAGRAMA 19
//        //AGREGAR SEMANTICA, QUE PERMITA PODER RECIBIR ARREGLOS COMO PARAMETROS.
//        List<Simbolo> Parametros()
//        {
//            // Lista donde se almacenarán los parámetros
//            List<Simbolo> parametros = new List<Simbolo>();

//            // PRIMER PARAMETRO
//            int tipo = Actual();

//            TipoDato();

//            string nombre = LexActual();
//            int linea = LineaActual();

//            Recibir(ID);

//            // Permitir arreglo como parámetro
//            List<int> dimensiones = LeerDimensionesArreglo();
//            bool esArreglo = dimensiones.Count > 0;

//            // Guardar parámetro
//            parametros.Add(new Simbolo
//            {
//                Nombre = nombre,
//                Tipo = tipo,
//                Linea = linea,
//                EsArreglo = esArreglo,
//                Dimensiones = dimensiones
//            });

//            // SIGUIENTES PARAMETROS
//            while (Actual() == PUNTOCOMA)
//            {
//                Recibir(PUNTOCOMA);

//                tipo = Actual();

//                TipoDato();

//                nombre = LexActual();
//                linea = LineaActual();

//                Recibir(ID);

//                // Permitir arreglo como parámetro
//                dimensiones = LeerDimensionesArreglo();
//                esArreglo = dimensiones.Count > 0;

//                // Guardar parámetro
//                parametros.Add(new Simbolo
//                {
//                    Nombre = nombre,
//                    Tipo = tipo,
//                    Linea = linea,
//                    EsArreglo = esArreglo,
//                    Dimensiones = dimensiones
//                });
//            }

//            return parametros;
//        }

//        // INSTRUCCIONES DIAGRAMA 20
//        void Instruccion()
//        {
//            if (EsTipo())
//            {
//                DeclaracionVar();
//            }

//            else if (Actual() == ID)
//            {
//                if (indice + 1 < listaTokens.Count &&
//                    listaTokens[indice + 1] == PAR_ABRE)
//                {
//                    //LlamadaFuncion();
//                    int tipoRetorno = LlamadaFuncion();
//                    if (tipoRetorno != VACIA)
//                    {
//                        polish.Emitir("POP"); //POLISH: descarta el entorno no usado
//                    }
//                    Recibir(PUNTOCOMA);
//                }
//                else
//                {
//                    Asignacion();
//                }
//            }

//            else if (Actual() == DESDE)
//            {
//                For();
//            }
//            else if (Actual() == HACER)
//            {
//                DoWhile();
//            }
//            else if (Actual() == LEER)
//            {
//                Lectura();
//            }
//            else if (Actual() == ESCRIBIR)
//            {
//                Escritura();
//            }
//            else if (Actual() == ROMPER)
//            {
//                if (nivelCiclo == 0)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"'romper' solo puede usarse dentro de un ciclo.");
//                }
//                Recibir(ROMPER);

//                EmitirRomper(); // POLISH: emitir salto pendiente y registrarlo en el ciclo actual

//                Recibir(PUNTOCOMA);
//            }

//            else if (Actual() == REGRESA)
//            {
//                Recibir(REGRESA);

//                if (tablaLocal == null)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"'regresa' solo puede usarse dentro de una función.");
//                }

//                if (TipoRetornoActual == VACIA)
//                {
//                    // vacia: solo "regresa;" sin expresión
//                    if (Actual() != PUNTOCOMA)
//                    {
//                        throw new Exception(
//                            $"Error semantico en linea {LineaActual()}:\n" +
//                            $"Una función de tipo 'vacia' no puede devolver un valor.");
//                    }
//                    Recibir(PUNTOCOMA);
//                    polish.Emitir("RET"); // POLISH
//                    huboRegresa = true;
//                    //polish.Emitir("RET"); // POLISH
//                }
//                else
//                {
//                    // debe devolver expresión compatible con el tipo de retorno
//                    int tipoExpresion = Expresion();

//                    if (!TiposCompatiblesAsignacion(TipoRetornoActual, tipoExpresion))
//                    {
//                        throw new Exception(
//                            $"Error semantico en linea {LineaActual()}:\n" +
//                            $"No se puede regresar un valor de tipo '{NombreTipo(tipoExpresion)}' " +
//                            $"en una función de tipo '{NombreTipo(TipoRetornoActual)}'.");
//                    }

//                    Recibir(PUNTOCOMA);
//                    polish.Emitir("RET"); // POLISH: regresa dejando el valor en la pila
//                    huboRegresa = true;
//                    //polish.Emitir("RET"); // POLISH: regresa dejando el valor en la pila
//                }
//            }
//            else if (Actual() == MIENTRAS)
//            {
//                While();
//            }
//            else if (Actual() == SI)
//            {
//                Decision();
//            }


//            else if (Actual() == LLAVE_ABRE)
//            {
//                BloqueINS();
//            }
//            else if (Actual() == FIN)
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"La palabra reservada 'fin' no es válida en esta posición.");
//            }
//            else if (Actual() == SINO)
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"La palabra reservada 'sino' apareció sin un bloque SI válido.");
//            }
//            else if (Actual() == LLAVE_CIERRA)
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"Se encontró una llave de cierre '}}' sin una llave de apertura correspondiente.");
//            }
//            else if (Actual() == PAR_CIERRA)
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"Se encontró ')' sin una apertura correspondiente.");
//            }
//            else
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"Instrucción inválida cerca de '{LexActual()}'.");
//            }
//        }

//        // LECTURA DIAGRAMA 20
//        //SEMANTICA: MODIFICAR PARA QUE PERMITA LEER ARREGLOS DE HASTA 2 DIMENSIONES
//        void Lectura()
//        {
//            Recibir(LEER);

//            if (Actual() != PAR_ABRE)
//                ErrorParentesisAbre("de leer");

//            Recibir(PAR_ABRE);

//            // Cadena opcional que se muestra antes de leer
//            if (Actual() == CADENA_TXT)
//            {
//                string mensaje = LexActual();//POLISH
//                Recibir(CADENA_TXT);
//                Recibir(COMA);
//                polish.Emitir("PUSH", mensaje);//POLISH
//                polish.Emitir("PRINT");//POLISH
//            }

//            // PRIMER IDENTIFICADOR
//            if (Actual() != ID)
//            {
//                throw new Exception(
//                    $"Error sintactico en linea {LineaActual()}:\n" +
//                    $"Se esperaba un identificador en la instruccion leer.");
//            }

//            string nombre = LexActual();
//            Simbolo simbolo = ObtenerSimbolo(nombre);

//            Recibir(ID);

//            // Si utiliza índices, es acceso a arreglo
//            if (Actual() == CORCHETE_ABRE)
//            {
//                LeerIndicesArreglo(simbolo);
//                polish.Emitir("READARR", nombre);//POLISH: lee y guarda en el arreglo
//            }
//            else
//            {
//                // Un arreglo no se puede leer sin índices
//                if (simbolo.EsArreglo)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El arreglo '{nombre}' requiere " +
//                        $"{simbolo.Dimensiones.Count} indice(s).");
//                }
//                polish.Emitir("READ", nombre);//POLISH: lee y guarda en variable simple
//            }

//            // SIGUIENTES IDENTIFICADORES
//            while (Actual() == COMA)
//            {
//                Recibir(COMA);

//                if (Actual() != ID)
//                {
//                    throw new Exception(
//                        $"Error sintactico en linea {LineaActual()}:\n" +
//                        $"Se esperaba un identificador despues de ','.");
//                }

//                nombre = LexActual();
//                simbolo = ObtenerSimbolo(nombre); // local o global

//                Recibir(ID);

//                if (Actual() == CORCHETE_ABRE)
//                {
//                    LeerIndicesArreglo(simbolo);
//                    polish.Emitir("READARR", nombre); // POLISH
//                }
//                else
//                {
//                    if (simbolo.EsArreglo)
//                    {
//                        throw new Exception(
//                            $"Error semantico en linea {LineaActual()}:\n" +
//                            $"El arreglo '{nombre}' requiere " +
//                            $"{simbolo.Dimensiones.Count} indice(s).");
//                    }
//                    polish.Emitir("READ", nombre); // POLISH
//                }
//            }

//            // CIERRE DE LEER
//            if (Actual() != PAR_CIERRA)
//                ErrorParentesisCierra("la instrucción leer");

//            Recibir(PAR_CIERRA);

//            if (Actual() == PAR_CIERRA)
//            {
//                throw new Exception(
//                    $"Error sintactico en linea {LineaActual()}:\n" +
//                    $"Se encontro ')' sin una apertura correspondiente.");
//            }

//            if (Actual() != PUNTOCOMA)
//                ErrorPuntoComa();

//            Recibir(PUNTOCOMA);
//        }

//        // ESCRITURA
//        void Escritura()
//        {
//            Recibir(ESCRIBIR);

//            if (Actual() != PAR_ABRE)
//                ErrorParentesisAbre("de escribir");

//            Recibir(PAR_ABRE);

//            Expresion();
//            polish.Emitir("PRINT"); // POLISH

//            while (Actual() == COMA)
//            {
//                Recibir(COMA);
//                Expresion();
//                polish.Emitir("PRINT"); // POLISH
//            }

//            if (Actual() != PAR_CIERRA)
//                ErrorParentesisCierra("la instrucción escribir");

//            Recibir(PAR_CIERRA);

//            if (Actual() == PAR_CIERRA)
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"Se encontró ')' sin una apertura correspondiente.");
//            }

//            if (Actual() != PUNTOCOMA)
//            {
//                ErrorPuntoComa();
//            }

//            Recibir(PUNTOCOMA);
//        }

//        // WHILE
//        void While()
//        {
//            Recibir(MIENTRAS);

//            if (Actual() != PAR_ABRE)
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"Se esperaba '(' después de 'mientras'.");
//            }

//            Recibir(PAR_ABRE);
//            int dirInicio = polish.DirActual; // POLISH: inicio de la condición
//            int tipoCondicion = Expresion();

//            if (tipoCondicion != LOGICO)
//            {
//                throw new Exception(
//                    $"Error semantico en linea {LineaActual()}:\n" +
//                    $"La condición de 'mientras' debe ser de tipo logico, " +
//                    $"pero se obtuvo '{NombreTipo(tipoCondicion)}'.");
//            }

//            if (Actual() != PAR_CIERRA)
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"Falta ')' para cerrar la condición de 'mientras'.");
//            }

//            Recibir(PAR_CIERRA);
//            int dirSaltoFalso = polish.Emitir("JMPF", "???"); // POLISH: sale si es falso
//            if (Actual() != LLAVE_ABRE)
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"Se esperaba '{{' para iniciar el bloque del MIENTRAS.");
//            }
//            AbrirMarcoBreaks();
//            nivelCiclo++;
//           // pilaBreaks.Push(new List<int>());
//            BloqueINS();
//            nivelCiclo--;

//            polish.Emitir("JMP", dirInicio.ToString("D3")); // POLISH: regresa a evaluar
//            int dirSalida = polish.DirActual;
//            polish.Parchar(dirSaltoFalso, dirSalida); // POLISH: salida del ciclo
//            CerrarMarcoBreaks(dirSalida);
//            //foreach (int pos in pilaBreaks.Pop())
//            //{
//            //    polish.Parchar(pos, polish.DirActual);
//            //}
//        }

//        // DO WHILE
//        void DoWhile()
//        {
//            Recibir(HACER);

//            if (Actual() != LLAVE_ABRE)
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"Se esperaba '{{' para iniciar el bloque del HACER.");
//            }
//            int dirInicio = polish.DirActual; // POLISH: inicio del cuerpo
//            AbrirMarcoBreaks();
//            nivelCiclo++;
//            //pilaBreaks.Push(new List<int>()); // <-- AGREGAR AQUÍ

//            BloqueINS();
//            nivelCiclo--;

//            Recibir(MIENTRAS);

//            if (Actual() != PAR_ABRE)
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"Se esperaba '(' después de 'mientras'.");
//            }

//            Recibir(PAR_ABRE);

//            int tipoCondicion = Expresion();

//            if (tipoCondicion != LOGICO)
//            {
//                throw new Exception(
//                    $"Error semantico en linea {LineaActual()}:\n" +
//                    $"La condición de 'mientras' debe ser de tipo logico, " +
//                    $"pero se obtuvo '{NombreTipo(tipoCondicion)}'.");
//            }

//            if (Actual() != PAR_CIERRA)
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"Falta ')' para cerrar la condición de 'mientras'.");
//            }

//            Recibir(PAR_CIERRA);
//            polish.Emitir("JMPT", dirInicio.ToString("D3")); // POLISH: repite si es verdadero
//            int dirSalida = polish.DirActual;
//            CerrarMarcoBreaks(dirSalida);
//            //foreach (int pos in pilaBreaks.Pop())
//            //{
//            //    polish.Parchar(pos, polish.DirActual);
//            //}
//        }

//        // FOR
//        void For()
//        {
//            Recibir(DESDE);

//            string variable = LexActual(); // POLISH: guarda el nombre de la variable de control

//            Recibir(ID);

//            Recibir(114);

//            Expresion();

//            polish.Emitir("STORE", variable); // POLISH: asigna el valor inicial

//            Recibir(HASTA);

//            int dirInicio = polish.DirActual; // POLISH: inicio de la condición
//            polish.Emitir("PUSH", variable);  // POLISH: mete la variable de control

//            Expresion();

//            polish.Emitir("LE"); // POLISH: compara variable <= limite
//            int dirSaltoFalso = polish.Emitir("JMPF", "???"); // POLISH: sale si ya superó el límite
//            AbrirMarcoBreaks();
//            nivelCiclo++;
//            //pilaBreaks.Push(new List<int>());
//            if (Actual() == LLAVE_ABRE)
//            {
//                BloqueINS();
//            }
//            else
//            {
//                Instruccion();
//            }
//            nivelCiclo--;

//            // POLISH: incremento automático (variable = variable + 1)
//            polish.Emitir("PUSH", variable);
//            polish.Emitir("PUSH", "1");
//            polish.Emitir("ADD");
//            polish.Emitir("STORE", variable);

//            polish.Emitir("JMP", dirInicio.ToString("D3")); // POLISH: regresa a evaluar
//            int dirSalida = polish.DirActual;
//            polish.Parchar(dirSaltoFalso, dirSalida); // POLISH: salida del ciclo
//            CerrarMarcoBreaks(dirSalida);
//            //foreach (int pos in pilaBreaks.Pop())
//            //{
//            //    polish.Parchar(pos, polish.DirActual);
//            //}
//        }

//        //// ASIGNACION DIAGRAMA 21
//        ////AGREGAR SEMANTICA, PERMITIR EL USO DE ARREGLOS.
//        void Asignacion()
//        {
//            // Guarda la información del identificador
//            string nombre = LexActual();
//            int linea = LineaActual();

//            Simbolo simbolo = ObtenerSimbolo(nombre);
//            bool esAccesoArreglo = false; // POLISH
//            int inicioIndices = -1; // POLISH: guarda dónde empiezan los corchetes

//            Recibir(ID);

//            // ACCESO AL ARREGLO
//            if (Actual() == CORCHETE_ABRE)
//            {
//                // Debe ser un arreglo
//                if (!simbolo.EsArreglo)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El identificador '{nombre}' no es un arreglo.");
//                }
//                esAccesoArreglo = true; // POLISH
//                inicioIndices = indice; // guarda la posición de '['
//                // Lee los indices
//                LeerIndicesArreglo(simbolo);
//            }
//            else
//            {
//                // Si es arreglo, no puede asignarse directamente sin indicar sus indices
//                if (simbolo.EsArreglo)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El arreglo '{nombre}' requiere " +
//                        $"{simbolo.Dimensiones.Count} indice(s).");
//                }
//            }

//            // Helper local: vuelve a emitir los índices para LDARR dejando los primeros para STARR
//            void ReemitirIndices()
//            {
//                if (!esAccesoArreglo) return;
//                int posActual = indice;
//                indice = inicioIndices;
//                LeerIndicesArreglo(simbolo);
//                indice = posActual;
//            }

//            // ++
//            if (Actual() == 119)
//            {
//                // ++ solamente puede aplicarse a números
//                if (simbolo.Tipo != ENTERO &&
//                    simbolo.Tipo != REAL_TIPO)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El operador '++' requiere una variable numerica.");
//                }

//                Recibir(119);

//                // POLISH: x = x + 1
//                ReemitirIndices();
//                polish.Emitir(esAccesoArreglo ? "LDARR" : "PUSH", nombre);
//                polish.Emitir("PUSH", "1");
//                polish.Emitir("ADD");
//                polish.Emitir(esAccesoArreglo ? "STARR" : "STORE", nombre);
//            }

//            // --
//            else if (Actual() == 120)
//            {
//                // -- solamente puede aplicarse a números
//                if (simbolo.Tipo != ENTERO &&
//                    simbolo.Tipo != REAL_TIPO)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El operador '--' requiere una variable numerica.");
//                }

//                Recibir(120);

//                // POLISH: x = x - 1
//                ReemitirIndices();
//                polish.Emitir(esAccesoArreglo ? "LDARR" : "PUSH", nombre);
//                polish.Emitir("PUSH", "1");
//                polish.Emitir("SUB");
//                polish.Emitir(esAccesoArreglo ? "STARR" : "STORE", nombre);
//            }

//            // =
//            else if (Actual() == 114)
//            {
//                Recibir(114);

//                int tipoExpresion = Expresion();

//                if (!TiposCompatiblesAsignacion(
//                    simbolo.Tipo,
//                    tipoExpresion))
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"No se puede asignar un valor de tipo " +
//                        $"'{NombreTipo(tipoExpresion)}' a una variable de tipo " +
//                        $"'{NombreTipo(simbolo.Tipo)}'.");
//                }
//                // POLISH: guarda el resultado de la expresión
//                polish.Emitir(esAccesoArreglo ? "STARR" : "STORE", nombre);
//            }

//            // +=
//            else if (Actual() == 115)
//            {
//                Recibir(115);
//                ReemitirIndices();
//                polish.Emitir(esAccesoArreglo ? "LDARR" : "PUSH", nombre); // POLISH: valor actual
//                int tipoExpresion = Expresion();

//                // += requiere tipos numéricos
//                if (simbolo.Tipo != ENTERO &&
//                    simbolo.Tipo != REAL_TIPO)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El operador '+=' requiere una variable numerica.");
//                }

//                if (!EsNumerico(tipoExpresion))
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El operador '+=' requiere una expresion numerica.");
//                }
//                polish.Emitir("ADD"); // POLISH
//                polish.Emitir(esAccesoArreglo ? "STARR" : "STORE", nombre); // POLISH
//            }

//            // -=
//            else if (Actual() == 116)
//            {
//                Recibir(116);
//                ReemitirIndices();
//                polish.Emitir(esAccesoArreglo ? "LDARR" : "PUSH", nombre); // POLISH
//                int tipoExpresion = Expresion();

//                if (simbolo.Tipo != ENTERO &&
//                    simbolo.Tipo != REAL_TIPO)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El operador '-=' requiere una variable numerica.");
//                }

//                if (!EsNumerico(tipoExpresion))
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El operador '-=' requiere una expresion numerica.");
//                }
//                polish.Emitir("SUB"); // POLISH
//                polish.Emitir(esAccesoArreglo ? "STARR" : "STORE", nombre); // POLISH
//            }

//            // *=
//            else if (Actual() == 117)
//            {
//                Recibir(117);
//                ReemitirIndices();
//                polish.Emitir(esAccesoArreglo ? "LDARR" : "PUSH", nombre); // POLISH
//                int tipoExpresion = Expresion();

//                if (simbolo.Tipo != ENTERO &&
//                    simbolo.Tipo != REAL_TIPO)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El operador '*=' requiere una variable numerica.");
//                }

//                if (!EsNumerico(tipoExpresion))
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El operador '*=' requiere una expresion numerica.");
//                }
//                polish.Emitir("MUL"); // POLISH
//                polish.Emitir(esAccesoArreglo ? "STARR" : "STORE", nombre); // POLISH
//            }

//            // /=
//            else if (Actual() == 118)
//            {
//                Recibir(118);
//                ReemitirIndices();
//                polish.Emitir(esAccesoArreglo ? "LDARR" : "PUSH", nombre); // POLISH
//                int tipoExpresion = Expresion();

//                if (simbolo.Tipo != ENTERO &&
//                    simbolo.Tipo != REAL_TIPO)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El operador '/=' requiere una variable numerica.");
//                }

//                if (!EsNumerico(tipoExpresion))
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El operador '/=' requiere una expresion numerica.");
//                }
//                polish.Emitir("DIV"); // POLISH
//                polish.Emitir(esAccesoArreglo ? "STARR" : "STORE", nombre); // POLISH
//            }

//            else
//            {
//                throw new Exception(
//                    $"Error sintactico en linea {LineaActual()}: " +
//                    $"Asignacion invalida cerca de '{LexActual()}'");
//            }

//            Recibir(PUNTOCOMA);
//        }

//        // EXPRESION DIAGRAMA 22
//        //SEMANTICA
//        int Expresion()
//        {

//            int tipoIzq = ExpresionSimple();

//            while (
//                Actual() == 121 || // ==
//                Actual() == 122 || // <>
//                Actual() == 123 || // >
//                Actual() == 124 || // <
//                Actual() == 125 || // >=
//                Actual() == 126)   // <=
//            {
//                int operador = Actual();
//                indice++;

//                int tipoDer = ExpresionSimple();

//                // > < >= <= solamente números
//                if (operador == 123 ||
//                    operador == 124 ||
//                    operador == 125 ||
//                    operador == 126)
//                {
//                    if (!EsNumerico(tipoIzq) ||
//                        !EsNumerico(tipoDer))
//                    {
//                        throw new Exception(
//                            $"Error semántico en línea {LineaActual()}:\n" +
//                            $"El operador '{NombreToken(operador)}' " +
//                            $"requiere valores numéricos.");
//                    }
//                }

//                // == y <>
//                else
//                {
//                    bool compatibles =
//                        tipoIzq == tipoDer ||
//                        (EsNumerico(tipoIzq) &&
//                         EsNumerico(tipoDer));

//                    if (!compatibles)
//                    {
//                        throw new Exception(
//                            $"Error semántico en línea {LineaActual()}:\n" +
//                            $"No se pueden comparar los tipos " +
//                            $"'{NombreTipo(tipoIzq)}' y " +
//                            $"'{NombreTipo(tipoDer)}'.");
//                    }
//                }

//                //POLISH: Emitir la instrucción correspondiente al operador de comparación
//                switch (operador)
//                {
//                    case 121: polish.Emitir("EQ"); break;// ==
//                    case 122: polish.Emitir("NEQ"); break;// <>
//                    case 123: polish.Emitir("GT"); break;// >
//                    case 124: polish.Emitir("LT"); break;// <
//                    case 125: polish.Emitir("GE"); break;// >=
//                    case 126: polish.Emitir("LE"); break;// <=
//                }
//                // CUALQUIER COMPARACIÓN PRODUCE LÓGICO
//                tipoIzq = LOGICO;
//            }

//            return tipoIzq;
//        }

//        // EXPRESION SIMPLE DIAGRAMA 23
//        int ExpresionSimple()
//        {
//            int tipoIzq = Termino();

//            while (
//                Actual() == 107 || // +
//                Actual() == 108 || // -
//                Actual() == OR)
//            {
//                int operador = Actual();
//                indice++;

//                int tipoDer = Termino();

//                // OR
//                if (operador == OR)
//                {
//                    if (tipoIzq != LOGICO ||
//                        tipoDer != LOGICO)
//                    {
//                        throw new Exception(
//                            $"Error semántico en línea {LineaActual()}:\n" +
//                            $"El operador 'Or' requiere dos expresiones lógicas.");
//                    }

//                    polish.Emitir("OR"); //POLISH
//                    tipoIzq = LOGICO;
//                }

//                // + -
//                else
//                {
//                    if (!EsNumerico(tipoIzq) ||
//                        !EsNumerico(tipoDer))
//                    {
//                        throw new Exception(
//                            $"Error semántico en línea {LineaActual()}:\n" +
//                            $"El operador '{NombreToken(operador)}' " +
//                            $"requiere operandos numéricos.");
//                    }
//                    polish.Emitir(operador == 107 ? "ADD" : "SUB"); //POLISH
//                    tipoIzq = TipoNumericoResultante(
//                        tipoIzq,
//                        tipoDer);
//                }
//            }

//            return tipoIzq;
//        }

//        // TERMINO DIAGRAMA 24
//        int Termino()
//        {
//            int tipoIzq = Factor();
//            while (
//                Actual() == 109 ||
//                Actual() == 110 ||
//                Actual() == MOD ||
//                Actual() == POT ||
//                Actual() == DIVENTERA ||
//                Actual() == AND)
//            {
//                int operador = Actual();
//                indice++;
//                int tipoDer = Factor();
//                //AND
//                if (operador == AND)
//                {
//                    if (tipoIzq != LOGICO || tipoDer != LOGICO)
//                    {
//                        throw new Exception(
//                            $"Error semantico en linea {LineaActual()}:\n" +
//                            $"El operador 'And' requiere dos expresiones logicas.");
//                    }

//                    polish.Emitir("AND"); //POLISH
//                    tipoIzq = LOGICO;
//                }
//                //OPERADORES ARITMETICOS
//                else
//                {
//                    if (!EsNumerico(tipoIzq) || !EsNumerico(tipoDer))
//                    {
//                        throw new Exception(
//                            $"Error semantico en linea {LineaActual()}:\n" +
//                            $"El operador '{NombreToken(operador)}' " +
//                            $"requiere operandos numericos.");
//                    }

//                    //POLISH: Emitir la instrucción correspondiente al operador aritmético
//                    if(operador==109) polish.Emitir("MUL"); // *
//                    else if(operador==110) polish.Emitir("DIV"); // /
//                    else if(operador==MOD) polish.Emitir("MOD"); // mod
//                    else if(operador==POT) polish.Emitir("POW"); // ^
//                    else if(operador==DIVENTERA) polish.Emitir("IDIV"); // div

//                    tipoIzq = TipoNumericoResultante(
//                        tipoIzq, tipoDer);
//                }
//            }
//            return tipoIzq;
//        }

//        // FACTOR DIAGRAMA 25
//        int Factor()
//        {
//            if (Actual() == 107 || Actual() == 108) // + o -
//            {
//                int operador = Actual();
//                indice++; // consume + o -

//                int tipo = Factor(); // el operando

//                if (!EsNumerico(tipo))
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El operador unario '{NombreToken(operador)}' " +
//                        $"requiere un operando numérico.");
//                }
//                //POLISH: niega el tope de la pila
//                if (operador == 108) polish.Emitir("NEG"); //POLISH

//                return tipo; // +x y -x mantienen el tipo (entero o real)
//            }
//            //ID
//            if (Actual() == ID)
//            {
//                string nombre = LexActual();
//                //Llamada a funcion
//                if (indice + 1 < listaTokens.Count && listaTokens[indice + 1] == PAR_ABRE)
//                {
//                    return LlamadaFuncion();
//                }
//                //VErifica que el id exista
//                int tipo = ObtenerTipoID(nombre);

//                //SEMANTICA: AGREGUE Obtener el simbolo completo
//                Simbolo simbolo = ObtenerSimbolo(nombre);

//                Recibir(ID);

//                //Uso de arreglo: A[i] o B[i][j]
//                if (Actual() == CORCHETE_ABRE)
//                {
//                    LeerIndicesArreglo(simbolo);
//                    polish.Emitir("LDARR", nombre); //POLISH: Cargar el elemento del arreglo
//                }
//                else
//                {
//                    //Si es un arreglo pero no escribieron inidces no se puede usar directamente como valor.
//                    if (simbolo.EsArreglo)
//                    {
//                        throw new Exception(
//                            $"Error semantico en linea {LineaActual()}:\n" +
//                            $"El arreglo '{nombre}' requiere " +
//                            $"{simbolo.Dimensiones.Count} indice(s).");
//                    }
//                    polish.Emitir("PUSH", nombre); //POLISH:variable simple Cargar el valor de la variable
//                }
//                //++
//                if (Actual() == 119)
//                {
//                    //++ solamente puede aplicarse a numeros
//                    if (tipo != ENTERO && tipo != REAL_TIPO)
//                    {
//                        throw new Exception(
//                            $"Error semantico en linea {LineaActual()}:\n" +
//                            $"El operador '++' requiere una variable numerica.");
//                    }
//                    Recibir(119);
//                    //POLISH: incrementa y guarda
//                    polish.Emitir("PUSH", "1");
//                    polish.Emitir("ADD");
//                    polish.Emitir("STORE", nombre);
//                }
//                //--
//                else if (Actual() == 120)
//                {
//                    if (tipo != ENTERO && tipo != REAL_TIPO)
//                    {
//                        throw new Exception(
//                            $"Error semantico en linea {LineaActual()}:\n" +
//                            $"El operador '--' requiere una variable numerica");
//                    }
//                    Recibir(120);
//                    //POLISH:decrementa y guarda
//                    polish.Emitir("PUSH", "1");
//                    polish.Emitir("SUB");
//                    polish.Emitir("STORE", nombre);
//                }
//                return tipo;
//            }

//            //Entero
//            else if (Actual() == NUM)
//            {
//                string valor = LexActual();//POLISH
//                Recibir(NUM);
//                polish.Emitir("PUSH", valor);//POLISH
//                return ENTERO;
//            }
//            //REAl
//            else if (Actual() == NUMREAL)
//            {
//                string valor = LexActual();//POLISH
//                Recibir(NUMREAL);
//                polish.Emitir("PUSH", valor);//POLISH
//                return REAL_TIPO;
//            }
//            //CADENA
//            else if (Actual() == CADENA_TXT)
//            {
//                string valor = LexActual(); // POLISH
//                Recibir(CADENA_TXT);
//                polish.Emitir("PUSH", valor); // POLISH
//                return CADENA;
//            }
//            //BOOLEANOS
//            else if (Actual() == VERDADERO || Actual() == FALSO)
//            {
//                string valor = (Actual() == VERDADERO) ? "1" : "0"; // POLISH
//                indice++;
//                polish.Emitir("PUSH", valor); // POLISH
//                return LOGICO;
//            }
//            //NOT
//            else if (Actual() == NOT)
//            {
//                Recibir(NOT);
//                int tipo = Factor();
//                if (tipo != LOGICO)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El operador 'Not' solamente puede aplicarse a expresiones logicas.");
//                }
//                polish.Emitir("NOT"); // POLISH
//                return LOGICO;
//            }
//            //EXPRESION
//            else if (Actual() == PAR_ABRE)
//            {
//                Recibir(PAR_ABRE);
//                int tipo = Expresion();
//                Recibir(PAR_CIERRA);
//                return tipo;
//            }
//            throw new Exception(
//                $"Error sintactico en linea {LineaActual()}:\n" +
//                $"Facor invalido cerca de '{LineaActual()}'.");
//        }

//        // BLOQUE INS DIAGRAMA 27
//        void BloqueINS()
//        {
//            int lineaInicio = LineaActual();

//            if (Actual() != LLAVE_ABRE)
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"Se esperaba '{{' para iniciar un bloque.");
//            }

//            Recibir(LLAVE_ABRE);

//            while (Actual() != LLAVE_CIERRA)
//            {
//                if (Actual() == -1)
//                {
//                    throw new Exception(
//                        $"Error sintáctico:\n" +
//                        $"Falta '}}' para cerrar el bloque iniciado en la línea {lineaInicio}.");
//                }

//                if (Actual() == FIN)
//                {
//                    throw new Exception(
//                        $"Error sintáctico en línea {LineaActual()}:\n" +
//                        $"Falta '}}' para cerrar el bloque iniciado en la línea {lineaInicio}.");
//                }

//                // NO tratar SINO aquí como "falta }"
//                // Instruccion() lanzará: sino sin bloque SI válido

//                Instruccion();
//            }

//            Recibir(LLAVE_CIERRA);
//        }

//        ResultadoExpresion ArgumentoFuncion()
//        {
//            // si el argumento comienza con un id, se necesita distinguie variable, arreglo completo o elemento de arreglo
//            if (Actual() == ID)
//            {
//                string nombre = LexActual();

//                Simbolo simbolo = ObtenerSimbolo(nombre);

//                Recibir(ID);
//                //es arreglo
//                if (simbolo.EsArreglo)
//                {
//                    //Si tiene corchetes es un elemento del arreglo
//                    if (Actual() == CORCHETE_ABRE)
//                    {
//                        LeerIndicesArreglo(simbolo);
//                        polish.Emitir("LDARR", nombre); // POLISH: mete el elemento del arreglo
//                        return new ResultadoExpresion
//                        {
//                            Tipo = simbolo.Tipo,
//                            EsArreglo = false,
//                            Dimensiones = new List<int>()
//                        };
//                    }
//                    //sin indices, se esta pasando el arreglo completo
//                    polish.Emitir("PUSH", nombre); // POLISH: mete la referencia del arreglo
//                    return new ResultadoExpresion
//                    {
//                        Tipo = simbolo.Tipo,
//                        EsArreglo = true,
//                        Dimensiones = new List<int>(simbolo.Dimensiones)
//                    };
//                }
//                //variable normal
//                polish.Emitir("PUSH", nombre); // POLISH: mete la variable
//                return new ResultadoExpresion
//                {
//                    Tipo = simbolo.Tipo,
//                    EsArreglo = false,
//                    Dimensiones = new List<int>()
//                };
//            }

//            //Para otro argumento utiliza el analizador normal de expresiones
//            int tipoArgumento = Expresion();
//            return new ResultadoExpresion

//            {
//                Tipo = tipoArgumento,
//                EsArreglo = false,
//                Dimensiones = new List<int>()
//            };
//        }

//        // DIAGRAMA 28 LLAMADAS DE FUNCIONES
//        //AGREGAR SEMANTICA, PERMITIR DEL USO DE ARREGLOS 
//        int LlamadaFuncion()
//        {
//            //obtiene el nombre de la funcion
//            string nombre = LexActual();

//            //busca funcion en la tabla de funciones
//            FuncionSimbolo funcion = ObtenerFuncion(nombre);

//            Recibir(ID);

//            Recibir(PAR_ABRE);

//            //contador de argumentos recibidos
//            int cantidadArgumentos = 0;

//            if (Actual() != PAR_CIERRA)
//            {
//                ResultadoExpresion argumento = ArgumentoFuncion();
//                ////obtiene el tipo del primer argumento
//                if (cantidadArgumentos >= funcion.Parametros.Count)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"La función '{nombre}' no acepta tantos parametros.");
//                }

//                Simbolo parametro = funcion.Parametros[cantidadArgumentos];
//                //valida el primer argrumento
//                ValidarParametro(parametro, argumento.Tipo, argumento.EsArreglo, argumento.Dimensiones);
//                cantidadArgumentos++;

//                //siguientes argumentos
//                while (Actual() == COMA)
//                {
//                    Recibir(COMA);
//                    argumento = ArgumentoFuncion();

//                    if (cantidadArgumentos >= funcion.Parametros.Count)
//                    {
//                        throw new Exception(
//                            $"Error semantico en linea {LineaActual()}:\n" +
//                            $"La función '{nombre}' no acepta tantos parametros.");
//                    }

//                    parametro = funcion.Parametros[cantidadArgumentos];
//                    ValidarParametro(parametro, argumento.Tipo, argumento.EsArreglo, argumento.Dimensiones);
//                    cantidadArgumentos++;
//                    //Expresion();
//                }
//            }
//            Recibir(PAR_CIERRA);

//            //verifica si faltaron argumentos
//            if (cantidadArgumentos != funcion.Parametros.Count)
//            {
//                throw new Exception(
//                    $"Error semantico en linea {LineaActual()}:\n" +
//                    $"La función '{nombre}' requiere" +
//                    $"{funcion.Parametros.Count} parametro(s)," +
//                    $"pero se recibieron {cantidadArgumentos}.");
//            }
//            polish.Emitir("CALL", nombre); // POLISH: invoca la función
//            //devuelve el tipo real de retorno
//            return funcion.TipoRetorno;
//        }

//        // DIAGRAMA 28 DECISIONES
//        void Decision()
//        {
//            Recibir(SI);

//            if (Actual() != PAR_ABRE)
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"Se esperaba '(' después de 'si'.");
//            }

//            Recibir(PAR_ABRE);
//            int tipoCondicion = Expresion();
//            if (tipoCondicion != LOGICO)
//            {
//                throw new Exception(
//                    $"Error semantico en linea {LineaActual()}:\n" +
//                    $"La condicion de 'si' debe ser de tipo logico, " +
//                    $"pero se obtuvo '{NombreTipo(tipoCondicion)}´."
//                    );
//            }
//            //Expresion();

//            if (Actual() != PAR_CIERRA)
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"Falta ')' para cerrar la condición del SI.");
//            }

//            if (Actual() != PAR_CIERRA)
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"Falta ')' para cerrar la condición del SI.");
//            }

//            Recibir(PAR_CIERRA);

//            if (Actual() != ENTONCES)
//            {
//                throw new Exception(
//                    $"Error sintáctico en línea {LineaActual()}:\n" +
//                    $"Falta la palabra reservada 'entonces'.");
//            }

//            Recibir(ENTONCES);

//            int dirSaltoFalso = polish.Emitir("JMPF", "???"); // POLISH: salta si la condición es falsa

//            // ENTONCES -> instrucción o bloque
//            if (Actual() == LLAVE_ABRE)
//            {
//                BloqueINS();
//            }
//            else
//            {
//                Instruccion();
//            }

//            // SINO opcional
//            if (Actual() == SINO)
//            {
//                int dirSaltoFin = polish.Emitir("JMP", "???");   // POLISH: brinca el SINO
//                polish.Parchar(dirSaltoFalso, polish.DirActual); // POLISH: aquí empieza el SINO

//                Recibir(SINO);

//                // SINO -> instrucción o bloque
//                if (Actual() == LLAVE_ABRE)
//                {
//                    BloqueINS();
//                }
//                else
//                {
//                    Instruccion();
//                }
//                polish.Parchar(dirSaltoFin, polish.DirActual); // POLISH: fin del SI-SINO            }
//            }
//            else
//            {
//                polish.Parchar(dirSaltoFalso, polish.DirActual); // POLISH: fin del SI sin SINO
//            }
//        }

//                #endregion

//        #region SEMÁNTICA - DECLARACIÓN Y VALIDACIÓN DE SÍMBOLOS

//                //SEMANTICA: Metodo para verificar que el ID no exista(Semantica), AGREGUE ESARREGLO Y DIMENSIONES
//                void DeclararSimbolo(string nombre, int tipo, int linea, bool esArreglo = false, List<int> dimensiones = null)
//                {
//                    if (tablaSimbolos.ContainsKey(nombre))
//                    {
//                        Simbolo anterior = tablaSimbolos[nombre];
//                        throw new Exception(
//                            $"Error semantico en linea {linea}:\n" +
//                            $"El identificador '{nombre}' ya fue declarado.\n" +
//                            $"Declaracion anterior en linea {anterior.Linea}.");
//                    }
//                    tablaSimbolos.Add(nombre, new Simbolo
//                    {
//                        Nombre = nombre,
//                        Tipo = tipo,
//                        Linea = linea,
//                        //SEMANTICA: AGREGUE ESARARREGLO Y DIMENSIONES
//                        EsArreglo = esArreglo,
//                        Dimensiones = dimensiones ?? new List<int>()
//                    });
//                }

//        //SEMANTICA: 
//        //Busca un símbolo primero en el ámbito local activo y luego en el global
//        Simbolo ObtenerSimbolo(string nombre)
//        {
//            //Primero buscara en el ambito local
//            if (tablaLocal != null && tablaLocal.ContainsKey(nombre))
//            {
//                return tablaLocal[nombre];
//            }
//            //Luego busca en el ambito global
//            if (tablaSimbolos.ContainsKey(nombre))
//            {
//                return tablaSimbolos[nombre];
//            }

//            ////si no encuentra 
//            if (tablaFunciones.ContainsKey(nombre))
//            {
//                throw new Exception(
//                    $"Error semantico en linea {LineaActual()}:\n" +
//                    $"'{nombre}' es una función; se esperaba una llamada con paréntesis.");
//            }
//            throw new Exception(
//                $"Error semantico en linea {LineaActual()}:\n" +
//                $"El identificador '{nombre}' no ha sido declarado.");
//        }

//        //SEMANTICA: Metodo para obtener el tipo de una variable
//        private int ObtenerTipoID(string nombre)
//        {
//            Simbolo simbolo = ObtenerSimbolo(nombre);
//            return simbolo.Tipo;
//        }

//        //SEMANTICA:
//        // Obtiene los datos de una función registrada en la tabla global
//        FuncionSimbolo ObtenerFuncion(string nombre)
//        {
//            if (!tablaFunciones.ContainsKey(nombre))
//            {
//                throw new Exception(
//                    $"Error semantico en linea {LineaActual()}:\n" +
//                    $"La funcion '{nombre}' no ha sido declarada.");
//            }
//            return tablaFunciones[nombre];
//        }

//        // Comprueba que los argumentos pasados a una función coincidan en tipo y dimensiones con sus parámetros
//        void ValidarParametro(Simbolo parametro, int tipoArgumento, bool esArregloArgumento, List<int> dimensionesArgumento)
//        {
//            if (parametro.EsArreglo != esArregloArgumento)
//            {
//                throw new Exception(
//                    $"Error semantico en linea {LineaActual()}:\n" +
//                    $"El parametro '{parametro.Nombre}' " +
//                    $"requiere {(parametro.EsArreglo ? "un arreglo" : "un valor")}, " +
//                    $"pero se proporcionó {(esArregloArgumento ? "un arreglo" : "un valor")}.");
//            }

//            if (parametro.EsArreglo)
//            {
//                if (dimensionesArgumento == null)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El parametro '{parametro.Nombre}' requiere dimensiones, " +
//                        $"pero no se proporcionaron.");
//                }

//                if (parametro.Dimensiones.Count != dimensionesArgumento.Count)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El parametro '{parametro.Nombre}' " +
//                        $"requiere {parametro.Dimensiones.Count} dimensiones, " +
//                        $"pero se proporcionaron {dimensionesArgumento.Count}.");
//                }

//                // Tipo del elemento del arreglo
//                if (!TiposCompatiblesAsignacion(parametro.Tipo, tipoArgumento))
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El parametro '{parametro.Nombre}' es un arreglo de tipo " +
//                        $"'{NombreTipo(parametro.Tipo)}', pero se recibio un arreglo de tipo " +
//                        $"'{NombreTipo(tipoArgumento)}'.");
//                }
//                return;
//            }

//            // Valor escalar
//            if (!TiposCompatiblesAsignacion(parametro.Tipo, tipoArgumento))
//            {
//                throw new Exception(
//                    $"Error semantico en linea {LineaActual()}:\n" +
//                    $"El parametro '{parametro.Nombre}' es de tipo " +
//                    $"'{NombreTipo(parametro.Tipo)}', pero se recibio un argumento de tipo " +
//                    $"'{NombreTipo(tipoArgumento)}'.");
//            }
//        }

//        //SEMANTICA: nombre legible de los tipos
//        string NombreTipo(int tipo)
//        {
//            switch (tipo)
//            {
//                case ENTERO: return "entero";
//                case REAL_TIPO: return "real";
//                case CADENA: return "cadena";
//                case LOGICO: return "logico";
//                case VACIA: return "vacia";
//                default: return "desconocido";
//            }
//        }

//        //SEMANTICA: Compatibilidad para asignaciones 
//        // Compara si la asignación es compatible (mismo tipo o entero asignable a real)
//        bool TiposCompatiblesAsignacion(int destino, int origen)
//        {
//            //mismo tipo
//            if (destino == origen) return true;
//            //Un entero si puede convertirse a real
//            if (destino == REAL_TIPO && origen == ENTERO) return true;
//            //un real si puede convertirse a entero (Se ignora la parte decimal)
//            if (destino == ENTERO && origen == REAL_TIPO) return true;

//            return false;
//        }
//        // Verifica tipos numéricos para operaciones aritméticas e incrementos (++, --, +=, etc.)
//        bool EsNumerico(int tipo)
//        {
//            return tipo == ENTERO || tipo == REAL_TIPO;
//        }
//        // Determina si el tipo resultante de una operación debe ser entero o real
//        int TipoNumericoResultante(int tipo1, int tipo2)
//        {
//            if (tipo1 == REAL_TIPO || tipo2 == REAL_TIPO)
//            {
//                return REAL_TIPO;
//            }
//            return ENTERO;
//        }

//        //SEMANTICA: AGREGUE LEER DIMENSIONES
//        // Procesa sintaxis de arreglos, con un limite maximo de 2 dimensiones y valida tamaños enteros mayores a 0
//        List<int> LeerDimensionesArreglo()
//        {
//            List<int> dimensiones = new List<int>();

//            while (Actual() == CORCHETE_ABRE)
//            {
//                if (dimensiones.Count == 2)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"Los arreglos no pueden tener mas de dos dimensiones.");
//                }

//                Recibir(CORCHETE_ABRE);

//                int tamano;

//                // Tamaño escrito directamente:
//                // arreglo[10]
//                if (Actual() == NUM)
//                {
//                    tamano = int.Parse(LexActual());

//                    Recibir(NUM);
//                }

//                // Tamaño mediante una variable:
//                // arreglo[num]
//                else if (Actual() == ID)
//                {
//                    string nombreDimension = LexActual();

//                    Simbolo simboloDimension =
//                        ObtenerSimbolo(nombreDimension);

//                    // La variable utilizada como tamaño debe ser entero
//                    if (simboloDimension.Tipo != ENTERO)
//                    {
//                        throw new Exception(
//                            $"Error semantico en linea {LineaActual()}:\n" +
//                            $"La variable '{nombreDimension}' utilizada " +
//                            $"como tamaño del arreglo debe ser de tipo entero.");
//                    }

//                    // Debe tener un valor conocido
//                    if (simboloDimension.Valor == null)
//                    {
//                        throw new Exception(
//                            $"Error semantico en linea {LineaActual()}:\n" +
//                            $"La variable '{nombreDimension}' debe tener " +
//                            $"un valor asignado para utilizarse como tamaño del arreglo.");
//                    }

//                    tamano = Convert.ToInt32(simboloDimension.Valor);

//                    Recibir(ID);
//                }

//                else
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El tamaño del arreglo debe ser un numero entero " +
//                        $"o una variable entera con valor asignado.");
//                }

//                // El tamaño debe ser mayor que cero
//                if (tamano <= 0)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El tamaño del arreglo debe ser mayor que cero.");
//                }

//                dimensiones.Add(tamano);

//                Recibir(CORCHETE_CIERRA);
//            }

//            return dimensiones;
//        }

//        //SEMANTICA: AGREGUE LeerIndicesArreglo
//        // Verifica que los accesos por índice [i][j] coincidan en tipo (entero) y dimensión con la variable
//        void LeerIndicesArreglo(Simbolo simbolo)
//        {
//            int cantidadIndices = 0;

//            while (Actual() == CORCHETE_ABRE)
//            {
//                if (!simbolo.EsArreglo)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El identificador '{simbolo.Nombre}' no es un arreglo.");
//                }

//                if (cantidadIndices >= simbolo.Dimensiones.Count)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El arreglo '{simbolo.Nombre}' tiene " +
//                        $"{simbolo.Dimensiones.Count} dimension(es), " +
//                        $"pero se estan usando mas indices de los permitidos.");
//                }

//                Recibir(CORCHETE_ABRE);

//                int? valorIndice = null;

//                if (Actual() == NUM &&
//                    indice + 1 < listaTokens.Count &&
//                    listaTokens[indice + 1] == CORCHETE_CIERRA)
//                {
//                    // Caso: A[2]
//                    valorIndice = int.Parse(LexActual());
//                }
//                else if (Actual() == 108 && // -
//                         indice + 1 < listaTokens.Count &&
//                         listaTokens[indice + 1] == NUM &&
//                         indice + 2 < listaTokens.Count &&
//                         listaTokens[indice + 2] == CORCHETE_CIERRA)
//                {
//                    // Caso: A[-2]
//                    valorIndice = -int.Parse(listaLexemas[indice + 1]);
//                }
//                else if (Actual() == 107 && // +
//                         indice + 1 < listaTokens.Count &&
//                         listaTokens[indice + 1] == NUM &&
//                         indice + 2 < listaTokens.Count &&
//                         listaTokens[indice + 2] == CORCHETE_CIERRA)
//                {
//                    // Caso: A[+2]
//                    valorIndice = int.Parse(listaLexemas[indice + 1]);
//                }

//                int tipoIndice = Expresion();

//                if (tipoIndice != ENTERO)
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El indice del arreglo '{simbolo.Nombre}' debe ser de tipo entero.");
//                }

//                if (valorIndice.HasValue)
//                {
//                    int tamano = simbolo.Dimensiones[cantidadIndices];

//                    if (valorIndice.Value < 0 || valorIndice.Value >= tamano)
//                    {
//                        throw new Exception(
//                            $"Error semantico en linea {LineaActual()}:\n" +
//                            $"El índice {valorIndice.Value} está fuera de rango para el arreglo '{simbolo.Nombre}'.\n" +
//                            $"La dimensión {cantidadIndices + 1} tiene tamaño {tamano} " +
//                            $"(valores válidos: 0..{tamano - 1}).");
//                    }
//                }

//                Recibir(CORCHETE_CIERRA);
//                cantidadIndices++;
//            }

//            // Verificar que se hayan utilizado todas las dimensiones necesarias
//            if (simbolo.EsArreglo &&
//                cantidadIndices != simbolo.Dimensiones.Count)
//            {
//                throw new Exception(
//                    $"Error semantico en linea {LineaActual()}:\n" +
//                    $"El arreglo '{simbolo.Nombre}' requiere " +
//                    $"{simbolo.Dimensiones.Count} indice(s) " +
//                    $"para acceder a un elemento.");
//            }
//        }
//        // SEMANTICA: inicializacion de arreglos
//        // Permite: entero A[3] = {1,2,3}; y entero M[2][2] = {{1,2},{3,4}};
//        void InicializarArreglo(string nombre, int tipo, List<int> dimensiones)
//        {
//            if (dimensiones.Count == 0)
//            {
//                throw new Exception(
//                    $"Error semantico en linea {LineaActual()}:\n" +
//                    "La inicializacion con llaves solamente puede utilizarse con arreglos.");
//            }

//            // Solo se permiten arreglos de hasta 2 dimensiones
//            if (dimensiones.Count > 2)
//            {
//                throw new Exception(
//                    $"Error semantico en linea {LineaActual()}:\n" +
//                    "Los arreglos solamente pueden tener hasta 2 dimensiones.");
//            }

//            Recibir(LLAVE_ABRE);

//            // ARREGLO DE UNA DIMENSION
//            if (dimensiones.Count == 1)
//            {
//                int cantidad = 0;

//                // Arreglo vacío
//                if (Actual() != LLAVE_CIERRA)
//                {
//                    while (true)
//                    {
//                        // POLISH: empujar índice antes del valor
//                        polish.Emitir("PUSH", cantidad.ToString());

//                        int tipoElemento = Expresion();

//                        if (!TiposCompatiblesAsignacion(tipo, tipoElemento))
//                        {
//                            throw new Exception(
//                                $"Error semantico en linea {LineaActual()}:\n" +
//                                $"El elemento del arreglo es de tipo " +
//                                $"'{NombreTipo(tipoElemento)}' y se esperaba " +
//                                $"'{NombreTipo(tipo)}'.");
//                        }

//                        // POLISH: guardar en nombre[cantidad]
//                        polish.Emitir("STARR", nombre);
//                        cantidad++;

//                        if (Actual() == COMA)
//                        {
//                            Recibir(COMA);
//                            continue;
//                        }

//                        break;
//                    }
//                }

//                Recibir(LLAVE_CIERRA);

//                // Validar cantidad de elementos
//                if (cantidad != dimensiones[0])
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"El arreglo requiere {dimensiones[0]} elemento(s), " +
//                        $"pero se proporcionaron {cantidad}.");
//                }

//                return;
//            }

//            // ARREGLO DE DOS DIMENSIONES
//            int filas = 0;

//            if (Actual() != LLAVE_ABRE)
//            {
//                throw new Exception(
//                    $"Error sintactico en linea {LineaActual()}:\n" +
//                    "Se esperaba '{' para iniciar la primera fila del arreglo.");
//            }

//            while (true)
//            {
//                Recibir(LLAVE_ABRE);

//                int columnas = 0;

//                if (Actual() != LLAVE_CIERRA)
//                {
//                    while (true)
//                    {
//                        // POLISH: empujar fila y columna antes del valor
//                        polish.Emitir("PUSH", filas.ToString());
//                        polish.Emitir("PUSH", columnas.ToString());

//                        int tipoElemento = Expresion();

//                        if (!TiposCompatiblesAsignacion(tipo, tipoElemento))
//                        {
//                            throw new Exception(
//                                $"Error semantico en linea {LineaActual()}:\n" +
//                                $"El elemento del arreglo es de tipo " +
//                                $"'{NombreTipo(tipoElemento)}' y se esperaba " +
//                                $"'{NombreTipo(tipo)}'.");
//                        }
//                        // POLISH: guardar en nombre[filas][columnas]
//                        polish.Emitir("STARR", nombre);

//                        columnas++;

//                        if (Actual() == COMA)
//                        {
//                            Recibir(COMA);
//                            continue;
//                        }

//                        break;
//                    }
//                }

//                Recibir(LLAVE_CIERRA);

//                // Validar columnas
//                if (columnas != dimensiones[1])
//                {
//                    throw new Exception(
//                        $"Error semantico en linea {LineaActual()}:\n" +
//                        $"La dimensión 2 requiere {dimensiones[1]} elemento(s) " +
//                        $"por fila, pero se proporcionaron {columnas}.");
//                }

//                filas++;

//                if (Actual() == COMA)
//                {
//                    Recibir(COMA);

//                    if (Actual() != LLAVE_ABRE)
//                    {
//                        throw new Exception(
//                            $"Error sintactico en linea {LineaActual()}:\n" +
//                            "Se esperaba '{' para iniciar la siguiente fila.");
//                    }

//                    continue;
//                }

//                break;
//            }

//            Recibir(LLAVE_CIERRA);

//            // Validar filas
//            if (filas != dimensiones[0])
//            {
//                throw new Exception(
//                    $"Error semantico en linea {LineaActual()}:\n" +
//                    $"La dimensión 1 requiere {dimensiones[0]} fila(s), " +
//                    $"pero se proporcionaron {filas}.");
//            }
//        }

//        //Semantica:
//        // Transfiere el contenido de las tablas semánticas al DataGridView de la interfaz
//        void LlenarTablaSimbolos()
//        {
//            dgvSemantica.Rows.Clear();
//            //VariablesGlobales
//            foreach (Simbolo s in tablaSimbolos.Values)
//            {
//                string arreglo = s.EsArreglo ? string.Join("", s.Dimensiones.ConvertAll(d => $"[{d}]")) : "No";
//                dgvSemantica.Rows.Add(s.Nombre,"Variable", NombreTipo(s.Tipo), "Global", arreglo, s.Linea);
//            }
//            //Funciones y dentro de cada una: parametros y variables locales.
//            foreach (FuncionSimbolo f in tablaFunciones.Values)
//            {
//                dgvSemantica.Rows.Add(f.Nombre, "Funcion", NombreTipo(f.TipoRetorno), "Global", "No", f.Linea);
//                foreach (Simbolo s in f.Locales.Values)
//                {
//                    bool esParametro = f.Parametros.Exists(p => string.Equals(p.Nombre, s.Nombre, StringComparison.OrdinalIgnoreCase));
//                    string categoria = esParametro ? "Parametro" : "Variable Local";
//                    string arreglo = s.EsArreglo ? string.Join("", s.Dimensiones.ConvertAll(d => $"[{d}]")) : "No";
//                    dgvSemantica.Rows.Add(s.Nombre, categoria, NombreTipo(s.Tipo), f.Nombre, arreglo, s.Linea);
//                }
//            }
//        }

//        #endregion

//        #region POLISH
//        public class InstruccionPolish
//        {
//            public int Direccion { get; set; }
//            public string Mnemonico { get; set; }
//            public string Operando { get; set; }

//            public InstruccionPolish(int dir, string mnemonico, string operando = "")
//            {
//                Direccion = dir;
//                Mnemonico = mnemonico;
//                Operando = operando;
//            }
//        }

//        public class GeneradorPolish
//        {
//            public List<InstruccionPolish> Memoria { get; private set; } = new List<InstruccionPolish>();

//            public int DirActual => Memoria.Count;

//            public int Emitir(string mnemonico, string operando = "")
//            {
//                int dir = Memoria.Count;
//                Memoria.Add(new InstruccionPolish(dir, mnemonico, operando));
//                return dir;
//            }

//            public void Parchar(int dirInstruccion, int dirDestino)
//            {
//                if (dirInstruccion >= 0 && dirInstruccion < Memoria.Count)
//                    Memoria[dirInstruccion].Operando = dirDestino.ToString("D3");
//            }

//            public void Limpiar() => Memoria.Clear();
//        }

//        private void LlenarPolish()
//        {
//            dgvPolish.Rows.Clear();

//            foreach (var inst in polish.Memoria)
//            {
//                dgvPolish.Rows.Add(
//                    inst.Direccion.ToString("D3"),
//                    inst.Mnemonico,
//                    inst.Operando
//                );
//            }
//        }

//        void AbrirMarcoBreaks()
//        {
//            pilaBreaks.Push(new List<int>());
//        }

//        void CerrarMarcoBreaks(int dirSalida)
//        {
//            if (pilaBreaks.Count == 0) return;

//            List<int> breaks = pilaBreaks.Pop();
//            foreach (int dir in breaks)
//                polish.Parchar(dir, dirSalida);
//        }

//        void EmitirRomper()
//        {
//            if (pilaBreaks.Count == 0)
//            {
//                throw new Exception(
//                    $"Error semantico en linea {LineaActual()}:\n" +
//                    $"'romper' solo puede usarse dentro de un ciclo.");
//            }

//            // JMP a parchar cuando se conozca la salida del ciclo
//            int dir = polish.Emitir("JMP", "???");
//            pilaBreaks.Peek().Add(dir);
//        }
//        #endregion

//        #region BOTÓN ANALIZAR (LÉXICO, SINTÁCTICO Y SEMÁNTICO)

//        // BOTON ANALIZAR
//        private void btnAnalizar_Click_1(object sender, EventArgs e)
//        {
//            try
//            {
//                dgvTokens.Rows.Clear();
//                dgvSemantica.Rows.Clear();
//                dgvPolish.Rows.Clear();

//                listaTokens.Clear();
//                listaLexemas.Clear();
//                listaLineas.Clear();

//                tablaSimbolos.Clear();//limpia la tabla cada ve que analiza (Semantica) 
//                tablaLocal = null;

//                polish.Limpiar();
//                dirSaltoPrincipal = -1;
//                pilaBreaks.Clear();

//                indice = 0;

//                string texto = txtCadena.Text + "\0";
//                int i = 0;
//                int lineaActual = 1;

//                while (i < texto.Length - 1)
//                {
//                    char c = texto[i];

//                    // ESPACIOS
//                    if (char.IsWhiteSpace(c))
//                    {
//                        if (c == '\n')
//                            lineaActual++;
//                        i++;
//                        continue;
//                    }

//                    // COMENTARIO MULTILINEA
//                    if (c == '#' &&
//                        i + 1 < texto.Length &&
//                        texto[i + 1] == '#')
//                    {
//                        int lineaInicio = lineaActual;

//                        i += 2;

//                        bool cerrado = false;

//                        while (i < texto.Length - 1)
//                        {
//                            if (texto[i] == '\n')
//                                lineaActual++;

//                            if (texto[i] == '#' &&
//                                texto[i + 1] == '#')
//                            {
//                                cerrado = true;
//                                i += 2;
//                                break;
//                            }

//                            i++;
//                        }

//                        if (!cerrado)
//                        {
//                            throw new Exception(
//                                $"Error léxico en línea {lineaInicio}: " +
//                                $"Comentario multilinea sin cerrar");
//                        }

//                        continue;
//                    }

//                    // COMENTARIO LINEA
//                    if (c == '#')
//                    {
//                        while (i < texto.Length &&
//                               texto[i] != '\n')
//                        {
//                            i++;
//                        }

//                        continue;
//                    }

//                    // CADENAS
//                    if (c == '¡')
//                    {
//                        int lineaInicio = lineaActual;

//                        string cadena = "¡";

//                        i++;

//                        bool cerrar = false;

//                        while (i < texto.Length)
//                        {
//                            if (texto[i] == '\n')
//                            {
//                                throw new Exception(
//                                    $"Error léxico en línea {lineaInicio}: " +
//                                    $"Se esperaba '!'");
//                            }

//                            cadena += texto[i];

//                            if (texto[i] == '!')
//                            {
//                                cerrar = true;
//                                i++;
//                                break;
//                            }

//                            i++;
//                        }

//                        if (!cerrar)
//                        {
//                            throw new Exception(
//                                $"Error léxico en línea {lineaInicio}: " +
//                                $"Cadena sin cerrar");
//                        }

//                        Add(cadena, CADENA_TXT, lineaInicio);

//                        continue;
//                    }

//                    // SIMBOLOS DIRECTOS
//                    switch (c)
//                    {
//                        case ';':
//                            Add(";", PUNTOCOMA, lineaActual);
//                            i++;
//                            continue;

//                        case ',':
//                            Add(",", COMA, lineaActual);
//                            i++;
//                            continue;

//                        case '(':
//                            Add("(", PAR_ABRE, lineaActual);
//                            i++;
//                            continue;

//                        case ')':
//                            Add(")", PAR_CIERRA, lineaActual);
//                            i++;
//                            continue;

//                        case '%':
//                            Add("%", MOD, lineaActual);
//                            i++;
//                            continue;

//                        case '^':
//                            Add("^", POT, lineaActual);
//                            i++;
//                            continue;

//                        case '\\':
//                            Add("\\", DIVENTERA, lineaActual);
//                            i++;
//                            continue;

//                        case '{':
//                            Add("{", LLAVE_ABRE, lineaActual);
//                            i++;
//                            continue;

//                        case '}':
//                            Add("}", LLAVE_CIERRA, lineaActual);
//                            i++;
//                            continue;
//                        //SEMANTICA: Agregue los corchetes para los arreglos
//                        case '[':
//                            Add("[", CORCHETE_ABRE, lineaActual);
//                            i++;
//                            continue;
//                        case ']':
//                            Add("]", CORCHETE_CIERRA, lineaActual);
//                            i++;
//                            continue;
//                    }

//                    // AFD
//                    int estado = 0;
//                    string lexema = "";
//                    bool aceptar = false;

//                    while (!aceptar)
//                    {
//                        char actual =
//                            (i < texto.Length)
//                            ? texto[i]
//                            : '\0';

//                        int columna =
//                            GetColumna(actual, estado);

//                        int sig =
//                            matriz[estado, columna];

//                        // ERRORES
//                        if (sig < 0)
//                        {
//                            switch (sig)
//                            {
//                                case -1:
//                                    throw new Exception(
//                                        $"Error léxico en línea {lineaActual}: " +
//                                        $"Número mal formado");

//                                case -2:
//                                    throw new Exception(
//                                        $"Error léxico en línea {lineaActual}: " +
//                                        $"Número real inválido");

//                                case -3:
//                                    throw new Exception(
//                                        $"Error léxico en línea {lineaActual}: " +
//                                        $"Notación científica inválida");

//                                case -4:
//                                    throw new Exception(
//                                        $"Error léxico en línea {lineaActual}: " +
//                                        $"Cadena sin cerrar");

//                                case -5:
//                                    throw new Exception(
//                                        $"Error léxico en línea {lineaActual}: " +
//                                        $"Comentario multilinea sin cerrar");
//                            }
//                        }

//                        // ACEPTACION
//                        else if (sig >= 101)
//                        {
//                            // OPERADORES DOBLES
//                            if (sig == 119 ||
//                                sig == 120 ||
//                                sig == 121 ||
//                                sig == 122 ||
//                                sig == 125 ||
//                                sig == 126)
//                            {
//                                lexema += actual;
//                                i++;
//                            }

//                            // IDs Y NUMEROS
//                            else if (
//                                estado == 1 ||
//                                estado == 3 ||
//                                estado == 4 ||
//                                estado == 6 ||
//                                estado == 9)
//                            {
//                                // No consume el caracter actual
//                            }

//                            // OPERADORES SIMPLES
//                            else if (
//                                sig == 107 || // +
//                                sig == 108 || // -
//                                sig == 109 || // *
//                                sig == 110 || // /
//                                sig == 114 || // =
//                                sig == 123 || // >
//                                sig == 124)   // <
//                            {
//                                // No agrega el siguiente caracter
//                            }

//                            // DEMAS TOKENS
//                            else
//                            {
//                                lexema += actual;
//                                i++;
//                            }

//                            int tokenFinal = sig;

//                            // PALABRAS RESERVADAS
//                            if (sig == ID)
//                            {
//                                if (PR.ContainsKey(lexema))
//                                {
//                                    tokenFinal = PR[lexema];
//                                }
//                            }

//                            Add(lexema, tokenFinal, lineaActual);

//                            aceptar = true;
//                        }

//                        // TRANSICION NORMAL
//                        else
//                        {
//                            lexema += actual;
//                            estado = sig;
//                            i++;
//                        }
//                    }
//                }

//                // PARSER

//                tablaSimbolos.Clear();
//                tablaFunciones.Clear();
//                pilaBreaks.Clear();
//                tablaLocal = null; 

//                indice = 0;

//                Programa();

//                if (indice < listaTokens.Count)
//                {
//                    throw new Exception(
//                        $"Error sintáctico en línea {LineaActual()}: " +
//                        $"Token inesperado '{LexActual()}'");
//                }

//                LlenarTablaSimbolos();
//                LlenarPolish();

//                MessageBox.Show("Sintaxis correcta");
//            }
//            catch (Exception ex)
//            {

//                MessageBox.Show(ex.Message);
//            }
//        }

//        // PASADA 1: solo registra firmas de funciones (sin analizar el cuerpo)
//        void RecolectarFirmasFunciones()
//        {
//            int i = indice;
//            //int i = matriz[8,8] + indice;

//            while (i < listaTokens.Count && listaTokens[i] != INICIO)
//            {
//                if (listaTokens[i] == FUNCION)
//                {
//                    indice = i;

//                    int lineaFuncion = LineaActual();
//                    Recibir(FUNCION);

//                    int tipoRetorno = Actual();
//                    TipoDato();

//                    string nombre = LexActual();
//                    Recibir(ID);

//                    Recibir(PAR_ABRE);
//                    List<Simbolo> parametros = new List<Simbolo>();
//                    if (EsTipo())
//                        parametros = Parametros();
//                    Recibir(PAR_CIERRA);

//                    if (tablaFunciones.ContainsKey(nombre))
//                    {
//                        throw new Exception(
//                            $"Error semantico en linea {lineaFuncion}:\n" +
//                            $"La función '{nombre}' ya ha sido declarada.");
//                    }

//                    tablaFunciones.Add(nombre, new FuncionSimbolo
//                    {
//                        Nombre = nombre,
//                        TipoRetorno = tipoRetorno,
//                        Linea = lineaFuncion,
//                        Parametros = parametros
//                    });

//                    // Saltar cuerpo: inicio ... fin
//                    Recibir(INICIO);
//                    while (Actual() != FIN && Actual() != -1)
//                        indice++;
//                    if (Actual() == FIN)
//                        Recibir(FIN);

//                    i = indice;
//                }
//                else
//                {
//                    i++;
//                }
//            }
//        }
//        #endregion

//        #region EVENTOS DE LA INTERFAZ

//        // BOTON ABRIR
//        private void btnAbrir_Click(object sender, EventArgs e)
//        {
//            OpenFileDialog abrir =
//                new OpenFileDialog();

//            abrir.Filter =
//                "Archivos TXT|*.txt";

//            if (abrir.ShowDialog() ==
//                DialogResult.OK)
//            {
//                txtCadena.Text =
//                    File.ReadAllText(abrir.FileName);
//            }
//        }

//        //borra todo el contenido del txtCadena
//        private void btnLimpiar_Click_1(object sender, EventArgs e)
//        {
//            txtCadena.Clear();
//        }

//        #region LINEAS DE CODIGO
//        private void ActualizaNumeros(object sender, EventArgs e)
//        {
//            // Invalida el panel para forzar a ejecutarse el pnlNumerosLinea_Paint
//            pnlNumerosLinea.Invalidate();
//        }


//        private void pnlNumerosLinea_Paint(object sender, PaintEventArgs e)
//        {
//            e.Graphics.Clear(txtCadena.BackColor);

//            // Si el editor está vacío, dibuja al menos la línea 1
//            if (string.IsNullOrEmpty(txtCadena.Text))
//            {
//                using (Brush brush = new SolidBrush(Color.FromArgb(133,133,133))) //color de los numeros de linea
//                {
//                    SizeF sz = e.Graphics.MeasureString("1", txtCadena.Font);
//                    e.Graphics.DrawString("1", txtCadena.Font,brush, pnlNumerosLinea.Width - sz.Width - 6, 1);
//                }
//                return;
//            }

//            // Obtener el índice del primer y último carácter visible en pantalla
//            int primerChar = txtCadena.GetCharIndexFromPosition(new Point(0, 0));
//            int primeraLinea = txtCadena.GetLineFromCharIndex(primerChar);

//            int ultimoChar = txtCadena.GetCharIndexFromPosition(new Point(txtCadena.ClientRectangle.Width, txtCadena.ClientRectangle.Height));
//            int ultimaLinea = txtCadena.GetLineFromCharIndex(ultimoChar);
//            // Dibujar cada número de línea en su coordenada Y exacta
//            using (Brush brush = new SolidBrush(Color.FromArgb(133,133,133))) //color de los numeros de linea
//            {
//                for (int i = primeraLinea; i <= ultimaLinea; i++)
//                {
//                    int primerCharDeLinea = txtCadena.GetFirstCharIndexFromLine(i);
//                    Point pos = txtCadena.GetPositionFromCharIndex(primerCharDeLinea);

//                    string numTexto = (i + 1).ToString();
//                    SizeF size = e.Graphics.MeasureString(numTexto, txtCadena.Font);
//                    // Alineación a la derecha dentro del panel
//                    float x = pnlNumerosLinea.Width - size.Width - 6;

//                    // pos.Y es la posición real donde el RichTextBox renderiza esa línea
//                    e.Graphics.DrawString(numTexto, txtCadena.Font, brush, x, pos.Y);
//                }
//            }
//        }

//        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
//        {
//            DialogResult dialogo = MessageBox.Show("¿Desea cerrar CompiladorJD ?", "Cerrar Compilador", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
//            if (dialogo != DialogResult.OK)
//            {
//                e.Cancel = true;

//            }

//        }
//        #endregion

//        private void notifyIcon1_Click(object sender, EventArgs e)
//        {
//            if (this.WindowState == FormWindowState.Minimized)
//                this.WindowState = FormWindowState.Maximized;

//            this.Activate();
//        }

//        #endregion

//    }
//}
using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;

namespace Compi1
{
    public partial class Form1 : Form
    {

        #region FORM1

        public Form1()
        {
            InitializeComponent();
            #region NumLineas
            // Asegura que no haya ajuste de línea
            txtCadena.WordWrap = false;

            //eventos que pueden mover el texto
            txtCadena.VScroll += ActualizaNumeros;
            txtCadena.HScroll += ActualizaNumeros;
            txtCadena.TextChanged += ActualizaNumeros;
            txtCadena.SelectionChanged += ActualizaNumeros;
            txtCadena.Resize += ActualizaNumeros;
            txtCadena.FontChanged += ActualizaNumeros;
            // Evento para pintar el panel
            pnlNumerosLinea.Paint += pnlNumerosLinea_Paint;

            // Evita el parpadeo al redibujar
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, pnlNumerosLinea, new object[] { true });
            #endregion
        }

        // FORM LOAD
        private void Form1_Load(object sender, EventArgs e)
        {
            dgvTokens.Columns.Add("Lexema", "Lexema");
            dgvTokens.Columns.Add("Token", "Token");
            dgvTokens.Columns.Add("Linea", "Linea");
            //Agregar columnas para la SEMANTICA EN EL dgvSemantica
            dgvSemantica.Columns.Add("Nombre", "Nombre");
            dgvSemantica.Columns.Add("Categoria", "Categoria");
            dgvSemantica.Columns.Add("Tipo", "Tipo");
            dgvSemantica.Columns.Add("Ambito", "Ambito");
            dgvSemantica.Columns.Add("Arreglo", "Arreglo");
            dgvSemantica.Columns.Add("Linea", "Linea");
            //Agregar columnas para el POLISH EN EL dgvPolish
            dgvPolish.Columns.Add("colDir", "Dirección");
            dgvPolish.Columns.Add("colMne", "Mnemónico");
            dgvPolish.Columns.Add("colOp", "Operando");
            
            #region  area de notificacion
            
            notifyIcon1.Text = " CompiladorJD";
            notifyIcon1.BalloonTipTitle = " #Hello World";
            notifyIcon1.BalloonTipText = "Bienvenido a CompiladorJD";
            notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
            this.Click += new EventHandler(notifyIcon1_Click);
            notifyIcon1.Visible = true;
            notifyIcon1.ShowBalloonTip(3000);
            #endregion

        }

        #endregion

        #region VARIABLES Y CONSTANTES

        //variables globales
        // LISTAS5

        List<int> listaTokens = new List<int>(); //almacena el token que fue reconocido
        List<string> listaLexemas = new List<string>();//almacena el texto del que fue reconocido
        List<int> listaLineas = new List<int>(); //guarda la linea en la que fue reconocido el token/lexema

        int indice = 0; //Posicion del token que se esta analizando en el parser

        Stack<List<int>> pilaBreaks = new Stack<List<int>>();
        private GeneradorPolish polish = new GeneradorPolish();
        private int dirSaltoPrincipal = -1; // Dirección de salto al final del programa principal

        #region PALABRAS RESERVADAS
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
        #endregion

        #region tokens y simbolos
        // TOKENS
        const int ID = 101;
        const int NUM = 102;
        const int NUMREAL = 103;
        const int CADENA_TXT = 104;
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
        //SEMANTICA: AGREGUE LOS CORCHETES PARA LOS ARREGLOS
        const int CORCHETE_ABRE = 404;
        const int CORCHETE_CIERRA = 405;
        #endregion

        // PALABRAS RESERVADAS = PR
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

        #endregion

        #region TABLA DE SÍMBOLOS Y ESTRUCTURAS SEMÁNTICAS

        //SEMANTICA: Se agrego para la semantica clase para la tabla de simbolos
        class Simbolo /// Almacena variables y arreglos (tipo, línea y dimensiones)
        {
            public string Nombre { get; set; }
            public int Tipo { get; set; }
            public int Linea { get; set; }
            //SEMANTICA: Agregue el tipo de dato para los arreglos, para poder declarar arreglos de hasta 2 dimensiones
            public bool EsArreglo { get; set; }
            public List<int> Dimensiones { get; set; }
            public object Valor { get; set; } // Almacena el valor de la variable o arreglo
        }

        class FuncionSimbolo // Registra la firma de una función y su diccionario de ámbito local
        {
            public string Nombre { get; set; }
            public int TipoRetorno { get; set; }
            public int Linea { get; set; }
            public List<Simbolo> Parametros { get; set; }

            public Dictionary<string, Simbolo> Locales { get; set; } =
                new Dictionary<string, Simbolo>(StringComparer.OrdinalIgnoreCase);

        }

        class ResultadoExpresion// Retorna el tipo y dimensiones al evaluar un argumento o expresion, para poder verificar la compatibilidad de tipos y dimensiones en asignaciones y llamadas a funciones
        {
            public int Tipo { get; set; }
            public bool EsArreglo { get; set; }
            public List<int> Dimensiones { get; set; }
        }
        // Tabla para variables de alcance global 
        Dictionary<string, Simbolo> tablaSimbolos = new Dictionary<string, Simbolo>(StringComparer.OrdinalIgnoreCase);
        // Registro global de funciones declaradas en el programa
        Dictionary<string, FuncionSimbolo> tablaFunciones = new Dictionary<string, FuncionSimbolo>(StringComparer.OrdinalIgnoreCase);
        // Apunta en el diccionario de variables locales de la función actual (null en ámbito global)
        Dictionary<string, Simbolo> tablaLocal = null;
        // POLISH: nombre de la función en análisis (null en ámbito global)
        string funcionActual = null;

        // POLISH: nombre con el que aparece una variable en el Polish.
        // Locales y parámetros llevan el prefijo de su función (ej. sumar.n)
        string NombreEmitir(string nombre)
        {
            if (tablaLocal != null && tablaLocal.TryGetValue(nombre, out Simbolo local))
                return funcionActual + "." + local.Nombre;

            return tablaSimbolos.TryGetValue(nombre, out Simbolo global) ? global.Nombre : nombre;
        }
        //tipo de retorno de la funcion en analisis
        int TipoRetornoActual = VACIA;
        //True si hubo regresa
        bool huboRegresa = false;
        //si esta dentro de un ciclo
        int nivelCiclo = 0;

        // Valida que el identificador no exista en el ámbito local y lo registra 
        void DeclararSimboloLocal(string nombre, int tipo, int linea, bool esArreglo, List<int> dimensiones = null)
        {
            if (tablaLocal == null)
            {
                throw new Exception(
                    $"Error semantico en linea {linea}:\n" +
                    $"No se puede declarar un símbolo fuera de una función.");
            }
            if (tablaLocal.ContainsKey(nombre))
            {
                Simbolo anterior = tablaLocal[nombre];
                throw new Exception(
                    $"Error semantico en linea {linea}:\n" +
                    $"El identificador '{nombre}' ya ha sido declarado en esta función en la línea {anterior.Linea}.");
            }
            tablaLocal.Add(nombre, new Simbolo
            {
                Nombre = nombre,
                Tipo = tipo,
                Linea = linea,
                EsArreglo = esArreglo,
                Dimensiones = dimensiones ?? new List<int>()
            });
        }

        #endregion

        #region ANALIZADOR LÉXICO (LEXER)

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

        // ADD TOKEN: Agrega un token a la lista y al DataGridView
        void Add(string lex, int tok, int linea)
        {
            dgvTokens.Rows.Add(lex, tok, linea);
            //dgvSemantica.Rows.Add(lex, NombreToken(tok), linea);
            listaLexemas.Add(lex);
            listaTokens.Add(tok);
            listaLineas.Add(linea);
        }

        #endregion

        #region ANALIZADOR SINTÁCTICO (PARSER)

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
                // SEMANTICA: agregue los corchetes para los arreglos
                case CORCHETE_ABRE: return "[";
                case CORCHETE_CIERRA: return "]";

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

        #region RecibirDato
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
        #endregion

        #region ERRORES;()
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
        #endregion


        #endregion

        #region ANALIZADOR SINTÁCTICO - REGLAS DE LA GRAMÁTICA

        // PROGRAMA DIAGRAMA 14
        void Programa()
        {
            Recibir(PROYECTO);
            Recibir(ID);
            Recibir(PUNTOCOMA);

            // --- NUEVO: pasada 1 ---
            int indiceGuardado = indice;
            RecolectarFirmasFunciones();
            indice = indiceGuardado;
            // -----------------------

            //POLISH Direccion 000 hace brinco incondicional al bloque principal
            dirSaltoPrincipal = -1;

            while (Actual() != INICIO && Actual() != -1)
            {
                if (Actual() == ID)
                {
                    throw new Exception(
                        $"Error sintáctico en línea {LineaActual()}: " +
                        $"Se esperaba '#' para comentario");
                }

                if (EsTipo())
                {
                    // POLISH: el JMP al principal ya se emitió; un init global aquí nunca se ejecutaría
                    if (dirSaltoPrincipal != -1)
                        throw new Exception(
                            $"Error semantico en linea {LineaActual()}:\n" +
                            $"Las variables globales deben declararse antes de las funciones.");
                    DeclaracionVar();
                }
                else if (Actual() == FUNCION)
                {
                    // POLISH: salta las funciones solo una vez, después de inicializar globales
                    if (dirSaltoPrincipal == -1)
                        dirSaltoPrincipal = polish.Emitir("JMP", "???");

                    Funcion();
                }
                else
                    throw new Exception(
                        $"Error sintáctico en línea {LineaActual()}: " +
                        $"Token inválido cerca de '{LexActual()}'");
            }

            BloquePrincipal();
        }

        // BLOQUE PRINCIPAL DIAGRAMA 15
        void BloquePrincipal()
        {
            Recibir(INICIO);

            //POLISH:Parcha la direccion 000 con la direccion actual donde inicia el bloque principal
            //polish.Parchar(dirSaltoPrincipal, polish.DirActual);
            if (dirSaltoPrincipal != -1)
                polish.Parchar(dirSaltoPrincipal, polish.DirActual); // usa el nombre real de tu método
            while (Actual() != -1)
            {
                if (Actual() == FIN)
                    break;

                Instruccion();
            }

            Recibir(FIN);

            //POLISH: Finaliza la ejecucion del programa
            polish.Emitir("HALT");
        }

        // DECLARACION DE VARIABLES DIAGRAMA 16
        //AGREGRAR SEMANTICA, MODIFICAR PARA QUE PERMITA DECLARAR ARREGLOS DE HASTA 2 DIMENSIONES Y SE PUEDAN INICIALIZAR AL MOMENTO DE DECLARARLOS
        //se tiene Tipo de dato - Id - tamaño PE: entero arreglo [2];
        //falta inicializar tipo de dato - id - tamaño - = - declaracion 
        //PE para un arreglo: entero arreglo[3] = {1,2,3,4,5}
        // o dos arreglos: entero arreglo[3][2] = {{1,2,3}, {1,2}}
        void DeclaracionVar()
        {

            int tipo = Actual();

            TipoDato();

            // Primer identificador
            string nombre = LexActual();
            int linea = LineaActual();

            Recibir(ID);

            // Lee las dimensiones del arreglo
            List<int> dimensiones = LeerDimensionesArreglo();
            bool esArreglo = dimensiones.Count > 0;

            // Regla 1 Semántica: verificar identificador duplicado
            if (tablaLocal != null)
            {
                DeclararSimboloLocal(nombre, tipo, linea, esArreglo, dimensiones);
            }
            else
            {
                DeclararSimbolo(nombre, tipo, linea, esArreglo, dimensiones);
            }

            // POLISH: reserva el arreglo antes de inicializarlo
            if (esArreglo)
                polish.Emitir("DIM", NombreEmitir(nombre) +
                    string.Join("", dimensiones.ConvertAll(d => "[" + d + "]")));

            // Inicialización 
            if (Actual() == 114)
            {
                Recibir(114);

                if (esArreglo)
                {
                    InicializarArreglo(nombre, tipo, dimensiones);
                }
                else
                {
                    // Guardar el valor inicial cuando sea
                    // una variable entera con un numero entero.
                    if (tipo == ENTERO && Actual() == NUM)
                    {
                        int valorInicial = int.Parse(LexActual());

                        Simbolo simboloActual = ObtenerSimbolo(nombre);
                        simboloActual.Valor = valorInicial;
                    }

                    int tipoExpresion = Expresion();

                    if (!TiposCompatiblesAsignacion(tipo, tipoExpresion))
                    {
                        throw new Exception(
                            $"Error semantico en linea {LineaActual()}:\n" +
                            $"No se puede asignar un valor de tipo " +
                            $"'{NombreTipo(tipoExpresion)}' a una variable de tipo " +
                            $"'{NombreTipo(tipo)}'.");
                    }
                    polish.Emitir("STORE", NombreEmitir(nombre)); //POLISH: guarda el valor inicial en la variable
                }
            }

            // Siguientes identificadores
            while (Actual() == COMA)
            {
                Recibir(COMA);

                nombre = LexActual();
                linea = LineaActual();

                Recibir(ID);

                // Cada identificador puede tener sus propias dimensiones
                dimensiones = LeerDimensionesArreglo();
                esArreglo = dimensiones.Count > 0;

                // Regla 1 Semántica
                if (tablaLocal != null)
                {
                    DeclararSimboloLocal(nombre, tipo, linea, esArreglo, dimensiones);
                }
                else
                {
                    DeclararSimbolo(nombre, tipo, linea, esArreglo, dimensiones);
                }

                // POLISH: reserva el arreglo antes de inicializarlo
                if (esArreglo)
                    polish.Emitir("DIM", NombreEmitir(nombre) +
                        string.Join("", dimensiones.ConvertAll(d => "[" + d + "]")));

                // Inicialización
                // Inicialización
                if (Actual() == 114)
                {
                    Recibir(114);

                    if (esArreglo)
                    {
                        InicializarArreglo(nombre, tipo, dimensiones);
                    }
                    else
                    {
                        // Guardar el valor inicial
                        if (tipo == ENTERO && Actual() == NUM)
                        {
                            int valorInicial = int.Parse(LexActual());

                            Simbolo simboloActual = ObtenerSimbolo(nombre);
                            simboloActual.Valor = valorInicial;
                        }

                        int tipoExpresion = Expresion();

                        if (!TiposCompatiblesAsignacion(tipo, tipoExpresion))
                        {
                            throw new Exception(
                                $"Error semantico en linea {LineaActual()}:\n" +
                                $"No se puede asignar un valor de tipo " +
                                $"'{NombreTipo(tipoExpresion)}' a una variable de tipo " +
                                $"'{NombreTipo(tipo)}'.");
                        }
                        polish.Emitir("STORE", NombreEmitir(nombre));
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
        //SEMANTICA REALICE CAMBIOS
        void Funcion()
        {
            int lineaFuncion = LineaActual();

            Recibir(FUNCION);

            int tipoRetorno = Actual();
            TipoDato();

            string nombre = LexActual();
            Recibir(ID);

            Recibir(PAR_ABRE);
            List<Simbolo> parametros = new List<Simbolo>();
            if (EsTipo())
                parametros = Parametros();
            Recibir(PAR_CIERRA);

            // La firma ya se registró en la pasada 1
            if (!tablaFunciones.ContainsKey(nombre))
            {
                tablaFunciones.Add(nombre, new FuncionSimbolo
                {
                    Nombre = nombre,
                    TipoRetorno = tipoRetorno,
                    Linea = lineaFuncion,
                    Parametros = parametros
                });
            }

            tablaLocal = tablaFunciones[nombre].Locales;
            tablaLocal.Clear();
            funcionActual = tablaFunciones[nombre].Nombre; // POLISH

            TipoRetornoActual = tablaFunciones[nombre].TipoRetorno;
            huboRegresa = false;

            foreach (Simbolo parametro in tablaFunciones[nombre].Parametros)
            {
                if (tablaLocal.ContainsKey(parametro.Nombre))
                {
                    throw new Exception(
                        $"Error semantico en linea {parametro.Linea}:\n" +
                        $"El parametro '{parametro.Nombre}' ya fue declarado en esta funcion");
                }
                tablaLocal.Add(parametro.Nombre, parametro);
            }
            // POLISH: marca el inicio de la función y recibe los parámetros desde la pila
            polish.Emitir("FUNC", nombre);
            var listaParams = tablaFunciones[nombre].Parametros;
            for (int k = listaParams.Count - 1; k >= 0; k--)
            {
                polish.Emitir("STORE", NombreEmitir(listaParams[k].Nombre));
            }

            BloqueFuncion();

            // Función no vacía debe tener al menos un regresa
            //if (TipoRetornoActual != VACIA && !huboRegresa)
            //{
            //    throw new Exception(
            //        $"Error semantico en linea {LineaActual()}:\n" +
            //        $"La función '{nombre}' de tipo '{NombreTipo(TipoRetornoActual)}' " +
            //        $"debe contener al menos una instrucción 'regresa'.");
            //}
            //// POLISH: RET al final de TODA función, para que nunca se "caiga" a la siguiente
            //polish.Emitir("RET"); //AQUI RET SE REPITE, DESCOMENTAR SI ES NECESARIO 

            //TipoRetornoActual = VACIA;
            //huboRegresa = false;
            //tablaLocal = null;
            //funcionActual = null; // POLISH
            // Función no vacía debe tener al menos un regresa
            if (TipoRetornoActual != VACIA && !huboRegresa)
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    $"La función '{nombre}' de tipo '{NombreTipo(TipoRetornoActual)}' " +
                    $"debe contener al menos una instrucción 'regresa'.");
            }

            // POLISH: las vacía siempre terminan con RET (evita caer a la siguiente FUNC)
            // Las que devuelven valor ya emitieron RET en cada 'regresa'
            if (TipoRetornoActual == VACIA)
            {
                polish.Emitir("RET");
            }

            TipoRetornoActual = VACIA;
            huboRegresa = false;
            tablaLocal = null;
            funcionActual = null;
        }

        // BLOQUE FUNCION DIAGRAMA 29
        //AGREGAR SEMANTICA, PERMITIR QUE SE PUEDAN DECLARAR VARIABLES EN CUALQUIER LUGAR DE LA FUNCION
        void BloqueFuncion()
        {
            Recibir(INICIO);

            while (Actual() != FIN && Actual() != -1)
            {
                if (EsTipo())
                {
                    DeclaracionVar();
                }
                else
                {
                    Instruccion();
                }
            }

            Recibir(FIN);
        }

        // PARAMETROS DIAGRAMA 19
        //AGREGAR SEMANTICA, QUE PERMITA PODER RECIBIR ARREGLOS COMO PARAMETROS.
        List<Simbolo> Parametros()
        {
            // Lista donde se almacenarán los parámetros
            List<Simbolo> parametros = new List<Simbolo>();

            // PRIMER PARAMETRO
            int tipo = Actual();

            TipoDato();

            string nombre = LexActual();
            int linea = LineaActual();

            Recibir(ID);

            // Permitir arreglo como parámetro
            List<int> dimensiones = LeerDimensionesArreglo();
            bool esArreglo = dimensiones.Count > 0;

            // Guardar parámetro
            parametros.Add(new Simbolo
            {
                Nombre = nombre,
                Tipo = tipo,
                Linea = linea,
                EsArreglo = esArreglo,
                Dimensiones = dimensiones
            });

            // SIGUIENTES PARAMETROS
            while (Actual() == PUNTOCOMA)
            {
                Recibir(PUNTOCOMA);

                tipo = Actual();

                TipoDato();

                nombre = LexActual();
                linea = LineaActual();

                Recibir(ID);

                // Permitir arreglo como parámetro
                dimensiones = LeerDimensionesArreglo();
                esArreglo = dimensiones.Count > 0;

                // Guardar parámetro
                parametros.Add(new Simbolo
                {
                    Nombre = nombre,
                    Tipo = tipo,
                    Linea = linea,
                    EsArreglo = esArreglo,
                    Dimensiones = dimensiones
                });
            }

            return parametros;
        }

        // INSTRUCCIONES DIAGRAMA 20
        void Instruccion()
        {
            if (EsTipo())
            {
                DeclaracionVar();
            }

            else if (Actual() == ID)
            {
                if (indice + 1 < listaTokens.Count &&
                    listaTokens[indice + 1] == PAR_ABRE)
                {
                    //LlamadaFuncion();
                    int tipoRetorno = LlamadaFuncion();
                    if (tipoRetorno != VACIA)
                    {
                        polish.Emitir("POP"); //POLISH: descarta el entorno no usado
                    }
                    Recibir(PUNTOCOMA);
                }
                else
                {
                    Asignacion();
                }
            }

            else if (Actual() == DESDE)
            {
                For();
            }
            else if (Actual() == HACER)
            {
                DoWhile();
            }
            else if (Actual() == LEER)
            {
                Lectura();
            }
            else if (Actual() == ESCRIBIR)
            {
                Escritura();
            }
            else if (Actual() == ROMPER)
            {
                if (nivelCiclo == 0)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"'romper' solo puede usarse dentro de un ciclo.");
                }
                Recibir(ROMPER);

                EmitirRomper(); // POLISH: emitir salto pendiente y registrarlo en el ciclo actual

                Recibir(PUNTOCOMA);
            }

            else if (Actual() == REGRESA)
            {
                Recibir(REGRESA);

                if (tablaLocal == null)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"'regresa' solo puede usarse dentro de una función.");
                }

                if (TipoRetornoActual == VACIA)
                {
                    // vacia: solo "regresa;" sin expresión
                    if (Actual() != PUNTOCOMA)
                    {
                        throw new Exception(
                            $"Error semantico en linea {LineaActual()}:\n" +
                            $"Una función de tipo 'vacia' no puede devolver un valor.");
                    }
                    Recibir(PUNTOCOMA);
                    polish.Emitir("RET"); // POLISH
                    huboRegresa = true;
                    //polish.Emitir("RET"); // POLISH
                }
                else
                {
                    // debe devolver expresión compatible con el tipo de retorno
                    int tipoExpresion = Expresion();

                    if (!TiposCompatiblesAsignacion(TipoRetornoActual, tipoExpresion))
                    {
                        throw new Exception(
                            $"Error semantico en linea {LineaActual()}:\n" +
                            $"No se puede regresar un valor de tipo '{NombreTipo(tipoExpresion)}' " +
                            $"en una función de tipo '{NombreTipo(TipoRetornoActual)}'.");
                    }

                    Recibir(PUNTOCOMA);
                    polish.Emitir("RET"); // POLISH: regresa dejando el valor en la pila
                    huboRegresa = true;
                    //polish.Emitir("RET"); // POLISH: regresa dejando el valor en la pila
                }
            }
            else if (Actual() == MIENTRAS)
            {
                While();
            }
            else if (Actual() == SI)
            {
                Decision();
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

        // LECTURA DIAGRAMA 20
        //SEMANTICA: MODIFICAR PARA QUE PERMITA LEER ARREGLOS DE HASTA 2 DIMENSIONES
        void Lectura()
        {
            Recibir(LEER);

            if (Actual() != PAR_ABRE)
                ErrorParentesisAbre("de leer");

            Recibir(PAR_ABRE);

            // Cadena opcional que se muestra antes de leer
            if (Actual() == CADENA_TXT)
            {
                string mensaje = LexActual();//POLISH
                Recibir(CADENA_TXT);
                Recibir(COMA);
                polish.Emitir("PUSH", mensaje);//POLISH
                polish.Emitir("PRINT");//POLISH
            }

            // PRIMER IDENTIFICADOR
            if (Actual() != ID)
            {
                throw new Exception(
                    $"Error sintactico en linea {LineaActual()}:\n" +
                    $"Se esperaba un identificador en la instruccion leer.");
            }

            string nombre = LexActual();
            Simbolo simbolo = ObtenerSimbolo(nombre);

            Recibir(ID);

            // Si utiliza índices, es acceso a arreglo
            if (Actual() == CORCHETE_ABRE)
            {
                LeerIndicesArreglo(simbolo);
                polish.Emitir("READARR", NombreEmitir(nombre));//POLISH: lee y guarda en el arreglo
            }
            else
            {
                // Un arreglo no se puede leer sin índices
                if (simbolo.EsArreglo)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El arreglo '{nombre}' requiere " +
                        $"{simbolo.Dimensiones.Count} indice(s).");
                }
                polish.Emitir("READ", NombreEmitir(nombre));//POLISH: lee y guarda en variable simple
            }

            // SIGUIENTES IDENTIFICADORES
            while (Actual() == COMA)
            {
                Recibir(COMA);

                if (Actual() != ID)
                {
                    throw new Exception(
                        $"Error sintactico en linea {LineaActual()}:\n" +
                        $"Se esperaba un identificador despues de ','.");
                }

                nombre = LexActual();
                simbolo = ObtenerSimbolo(nombre); // local o global

                Recibir(ID);

                if (Actual() == CORCHETE_ABRE)
                {
                    LeerIndicesArreglo(simbolo);
                    polish.Emitir("READARR", NombreEmitir(nombre)); // POLISH
                }
                else
                {
                    if (simbolo.EsArreglo)
                    {
                        throw new Exception(
                            $"Error semantico en linea {LineaActual()}:\n" +
                            $"El arreglo '{nombre}' requiere " +
                            $"{simbolo.Dimensiones.Count} indice(s).");
                    }
                    polish.Emitir("READ", NombreEmitir(nombre)); // POLISH
                }
            }

            // CIERRE DE LEER
            if (Actual() != PAR_CIERRA)
                ErrorParentesisCierra("la instrucción leer");

            Recibir(PAR_CIERRA);

            if (Actual() == PAR_CIERRA)
            {
                throw new Exception(
                    $"Error sintactico en linea {LineaActual()}:\n" +
                    $"Se encontro ')' sin una apertura correspondiente.");
            }

            if (Actual() != PUNTOCOMA)
                ErrorPuntoComa();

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
            polish.Emitir("PRINT"); // POLISH

            while (Actual() == COMA)
            {
                Recibir(COMA);
                Expresion();
                polish.Emitir("PRINT"); // POLISH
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
            int dirInicio = polish.DirActual; // POLISH: inicio de la condición
            int tipoCondicion = Expresion();

            if (tipoCondicion != LOGICO)
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    $"La condición de 'mientras' debe ser de tipo logico, " +
                    $"pero se obtuvo '{NombreTipo(tipoCondicion)}'.");
            }

            if (Actual() != PAR_CIERRA)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Falta ')' para cerrar la condición de 'mientras'.");
            }

            Recibir(PAR_CIERRA);
            int dirSaltoFalso = polish.Emitir("JMPF", "???"); // POLISH: sale si es falso
            if (Actual() != LLAVE_ABRE)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Se esperaba '{{' para iniciar el bloque del MIENTRAS.");
            }
            AbrirMarcoBreaks();
            nivelCiclo++;
            // pilaBreaks.Push(new List<int>());
            BloqueINS();
            nivelCiclo--;

            polish.Emitir("JMP", dirInicio.ToString("D3")); // POLISH: regresa a evaluar
            int dirSalida = polish.DirActual;
            polish.Parchar(dirSaltoFalso, dirSalida); // POLISH: salida del ciclo
            CerrarMarcoBreaks(dirSalida);
            //foreach (int pos in pilaBreaks.Pop())
            //{
            //    polish.Parchar(pos, polish.DirActual);
            //}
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
            int dirInicio = polish.DirActual; // POLISH: inicio del cuerpo
            AbrirMarcoBreaks();
            nivelCiclo++;
            //pilaBreaks.Push(new List<int>()); // <-- AGREGAR AQUÍ

            BloqueINS();
            nivelCiclo--;

            Recibir(MIENTRAS);

            if (Actual() != PAR_ABRE)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Se esperaba '(' después de 'mientras'.");
            }

            Recibir(PAR_ABRE);

            int tipoCondicion = Expresion();

            if (tipoCondicion != LOGICO)
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    $"La condición de 'mientras' debe ser de tipo logico, " +
                    $"pero se obtuvo '{NombreTipo(tipoCondicion)}'.");
            }

            if (Actual() != PAR_CIERRA)
            {
                throw new Exception(
                    $"Error sintáctico en línea {LineaActual()}:\n" +
                    $"Falta ')' para cerrar la condición de 'mientras'.");
            }

            Recibir(PAR_CIERRA);
            polish.Emitir("JMPT", dirInicio.ToString("D3")); // POLISH: repite si es verdadero
            int dirSalida = polish.DirActual;
            CerrarMarcoBreaks(dirSalida);
            //foreach (int pos in pilaBreaks.Pop())
            //{
            //    polish.Parchar(pos, polish.DirActual);
            //}
        }

        // FOR
        void For()
        {
            Recibir(DESDE);

            string variable = LexActual(); // POLISH: guarda el nombre de la variable de control

            // La variable de control debe estar declarada y ser numérica (no arreglo)
            Simbolo simboloControl = ObtenerSimbolo(variable);
            if (simboloControl.EsArreglo || !EsNumerico(simboloControl.Tipo))
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    $"La variable de control '{variable}' de 'desde' debe ser numerica.");
            }

            Recibir(ID);

            Recibir(114);

            int tipoInicio = Expresion();
            if (!EsNumerico(tipoInicio))
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    $"El valor inicial de 'desde' debe ser numerico.");
            }

            polish.Emitir("STORE", NombreEmitir(variable)); // POLISH: asigna el valor inicial

            Recibir(HASTA);

            int dirInicio = polish.DirActual; // POLISH: inicio de la condición
            polish.Emitir("PUSH", NombreEmitir(variable));  // POLISH: mete la variable de control

            int tipoLimite = Expresion();
            if (!EsNumerico(tipoLimite))
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    $"El limite de 'desde' debe ser numerico.");
            }

            polish.Emitir("LE"); // POLISH: compara variable <= limite
            int dirSaltoFalso = polish.Emitir("JMPF", "???"); // POLISH: sale si ya superó el límite
            AbrirMarcoBreaks();
            nivelCiclo++;
            //pilaBreaks.Push(new List<int>());
            if (Actual() == LLAVE_ABRE)
            {
                BloqueINS();
            }
            else
            {
                Instruccion();
            }
            nivelCiclo--;

            // POLISH: incremento automático (variable = variable + 1)
            polish.Emitir("PUSH", NombreEmitir(variable));
            polish.Emitir("PUSH", "1");
            polish.Emitir("ADD");
            polish.Emitir("STORE", NombreEmitir(variable));

            polish.Emitir("JMP", dirInicio.ToString("D3")); // POLISH: regresa a evaluar
            int dirSalida = polish.DirActual;
            polish.Parchar(dirSaltoFalso, dirSalida); // POLISH: salida del ciclo
            CerrarMarcoBreaks(dirSalida);
            //foreach (int pos in pilaBreaks.Pop())
            //{
            //    polish.Parchar(pos, polish.DirActual);
            //}
        }

        //// ASIGNACION DIAGRAMA 21
        ////AGREGAR SEMANTICA, PERMITIR EL USO DE ARREGLOS.
        void Asignacion()
        {
            // Guarda la información del identificador
            string nombre = LexActual();
            int linea = LineaActual();

            Simbolo simbolo = ObtenerSimbolo(nombre);
            string nombrePolish = NombreEmitir(nombre); // POLISH: nombre calificado para emitir
            bool esAccesoArreglo = false; // POLISH
            int inicioIndices = -1; // POLISH: guarda dónde empiezan los corchetes

            Recibir(ID);

            // ACCESO AL ARREGLO
            if (Actual() == CORCHETE_ABRE)
            {
                // Debe ser un arreglo
                if (!simbolo.EsArreglo)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El identificador '{nombre}' no es un arreglo.");
                }
                esAccesoArreglo = true; // POLISH
                inicioIndices = indice; // guarda la posición de '['
                // Lee los indices
                LeerIndicesArreglo(simbolo);
            }
            else
            {
                // Si es arreglo, no puede asignarse directamente sin indicar sus indices
                if (simbolo.EsArreglo)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El arreglo '{nombre}' requiere " +
                        $"{simbolo.Dimensiones.Count} indice(s).");
                }
            }

            // Helper local: vuelve a emitir los índices para LDARR dejando los primeros para STARR
            void ReemitirIndices()
            {
                if (!esAccesoArreglo) return;
                int posActual = indice;
                indice = inicioIndices;
                LeerIndicesArreglo(simbolo);
                indice = posActual;
            }

            // ++
            if (Actual() == 119)
            {
                // ++ solamente puede aplicarse a números
                if (simbolo.Tipo != ENTERO &&
                    simbolo.Tipo != REAL_TIPO)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El operador '++' requiere una variable numerica.");
                }

                Recibir(119);

                // POLISH: x = x + 1
                ReemitirIndices();
                polish.Emitir(esAccesoArreglo ? "LDARR" : "PUSH", nombrePolish);
                polish.Emitir("PUSH", "1");
                polish.Emitir("ADD");
                polish.Emitir(esAccesoArreglo ? "STARR" : "STORE", nombrePolish);
            }

            // --
            else if (Actual() == 120)
            {
                // -- solamente puede aplicarse a números
                if (simbolo.Tipo != ENTERO &&
                    simbolo.Tipo != REAL_TIPO)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El operador '--' requiere una variable numerica.");
                }

                Recibir(120);

                // POLISH: x = x - 1
                ReemitirIndices();
                polish.Emitir(esAccesoArreglo ? "LDARR" : "PUSH", nombrePolish);
                polish.Emitir("PUSH", "1");
                polish.Emitir("SUB");
                polish.Emitir(esAccesoArreglo ? "STARR" : "STORE", nombrePolish);
            }

            // =
            else if (Actual() == 114)
            {
                Recibir(114);

                int tipoExpresion = Expresion();

                if (!TiposCompatiblesAsignacion(
                    simbolo.Tipo,
                    tipoExpresion))
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"No se puede asignar un valor de tipo " +
                        $"'{NombreTipo(tipoExpresion)}' a una variable de tipo " +
                        $"'{NombreTipo(simbolo.Tipo)}'.");
                }
                // POLISH: guarda el resultado de la expresión
                polish.Emitir(esAccesoArreglo ? "STARR" : "STORE", nombrePolish);
            }

            // +=
            else if (Actual() == 115)
            {
                Recibir(115);
                ReemitirIndices();
                polish.Emitir(esAccesoArreglo ? "LDARR" : "PUSH", nombrePolish); // POLISH: valor actual
                int tipoExpresion = Expresion();

                // += requiere tipos numéricos
                if (simbolo.Tipo != ENTERO &&
                    simbolo.Tipo != REAL_TIPO)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El operador '+=' requiere una variable numerica.");
                }

                if (!EsNumerico(tipoExpresion))
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El operador '+=' requiere una expresion numerica.");
                }
                polish.Emitir("ADD"); // POLISH
                polish.Emitir(esAccesoArreglo ? "STARR" : "STORE", nombrePolish); // POLISH
            }

            // -=
            else if (Actual() == 116)
            {
                Recibir(116);
                ReemitirIndices();
                polish.Emitir(esAccesoArreglo ? "LDARR" : "PUSH", nombrePolish); // POLISH
                int tipoExpresion = Expresion();

                if (simbolo.Tipo != ENTERO &&
                    simbolo.Tipo != REAL_TIPO)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El operador '-=' requiere una variable numerica.");
                }

                if (!EsNumerico(tipoExpresion))
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El operador '-=' requiere una expresion numerica.");
                }
                polish.Emitir("SUB"); // POLISH
                polish.Emitir(esAccesoArreglo ? "STARR" : "STORE", nombrePolish); // POLISH
            }

            // *=
            else if (Actual() == 117)
            {
                Recibir(117);
                ReemitirIndices();
                polish.Emitir(esAccesoArreglo ? "LDARR" : "PUSH", nombrePolish); // POLISH
                int tipoExpresion = Expresion();

                if (simbolo.Tipo != ENTERO &&
                    simbolo.Tipo != REAL_TIPO)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El operador '*=' requiere una variable numerica.");
                }

                if (!EsNumerico(tipoExpresion))
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El operador '*=' requiere una expresion numerica.");
                }
                polish.Emitir("MUL"); // POLISH
                polish.Emitir(esAccesoArreglo ? "STARR" : "STORE", nombrePolish); // POLISH
            }

            // /=
            else if (Actual() == 118)
            {
                Recibir(118);
                ReemitirIndices();
                polish.Emitir(esAccesoArreglo ? "LDARR" : "PUSH", nombrePolish); // POLISH
                int tipoExpresion = Expresion();

                if (simbolo.Tipo != ENTERO &&
                    simbolo.Tipo != REAL_TIPO)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El operador '/=' requiere una variable numerica.");
                }

                if (!EsNumerico(tipoExpresion))
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El operador '/=' requiere una expresion numerica.");
                }
                polish.Emitir("DIV"); // POLISH
                polish.Emitir(esAccesoArreglo ? "STARR" : "STORE", nombrePolish); // POLISH
            }

            else
            {
                throw new Exception(
                    $"Error sintactico en linea {LineaActual()}: " +
                    $"Asignacion invalida cerca de '{LexActual()}'");
            }

            Recibir(PUNTOCOMA);
        }

        // EXPRESION DIAGRAMA 22
        //SEMANTICA
        int Expresion()
        {

            int tipoIzq = ExpresionSimple();

            while (
                Actual() == 121 || // ==
                Actual() == 122 || // <>
                Actual() == 123 || // >
                Actual() == 124 || // <
                Actual() == 125 || // >=
                Actual() == 126)   // <=
            {
                int operador = Actual();
                indice++;

                int tipoDer = ExpresionSimple();

                // > < >= <= solamente números
                if (operador == 123 ||
                    operador == 124 ||
                    operador == 125 ||
                    operador == 126)
                {
                    if (!EsNumerico(tipoIzq) ||
                        !EsNumerico(tipoDer))
                    {
                        throw new Exception(
                            $"Error semántico en línea {LineaActual()}:\n" +
                            $"El operador '{NombreToken(operador)}' " +
                            $"requiere valores numéricos.");
                    }
                }

                // == y <>
                else
                {
                    bool compatibles =
                        tipoIzq == tipoDer ||
                        (EsNumerico(tipoIzq) &&
                         EsNumerico(tipoDer));

                    if (!compatibles)
                    {
                        throw new Exception(
                            $"Error semántico en línea {LineaActual()}:\n" +
                            $"No se pueden comparar los tipos " +
                            $"'{NombreTipo(tipoIzq)}' y " +
                            $"'{NombreTipo(tipoDer)}'.");
                    }
                }

                //POLISH: Emitir la instrucción correspondiente al operador de comparación
                switch (operador)
                {
                    case 121: polish.Emitir("EQ"); break;// ==
                    case 122: polish.Emitir("NEQ"); break;// <>
                    case 123: polish.Emitir("GT"); break;// >
                    case 124: polish.Emitir("LT"); break;// <
                    case 125: polish.Emitir("GE"); break;// >=
                    case 126: polish.Emitir("LE"); break;// <=
                }
                // CUALQUIER COMPARACIÓN PRODUCE LÓGICO
                tipoIzq = LOGICO;
            }

            return tipoIzq;
        }

        // EXPRESION SIMPLE DIAGRAMA 23
        int ExpresionSimple()
        {
            int tipoIzq = Termino();

            while (
                Actual() == 107 || // +
                Actual() == 108 || // -
                Actual() == OR)
            {
                int operador = Actual();
                indice++;

                int tipoDer = Termino();

                // OR
                if (operador == OR)
                {
                    if (tipoIzq != LOGICO ||
                        tipoDer != LOGICO)
                    {
                        throw new Exception(
                            $"Error semántico en línea {LineaActual()}:\n" +
                            $"El operador 'Or' requiere dos expresiones lógicas.");
                    }

                    polish.Emitir("OR"); //POLISH
                    tipoIzq = LOGICO;
                }

                // + -
                else
                {
                    if (!EsNumerico(tipoIzq) ||
                        !EsNumerico(tipoDer))
                    {
                        throw new Exception(
                            $"Error semántico en línea {LineaActual()}:\n" +
                            $"El operador '{NombreToken(operador)}' " +
                            $"requiere operandos numéricos.");
                    }
                    polish.Emitir(operador == 107 ? "ADD" : "SUB"); //POLISH
                    tipoIzq = TipoNumericoResultante(
                        tipoIzq,
                        tipoDer);
                }
            }

            return tipoIzq;
        }

        // TERMINO DIAGRAMA 24
        int Termino()
        {
            int tipoIzq = Factor();
            while (
                Actual() == 109 ||
                Actual() == 110 ||
                Actual() == MOD ||
                Actual() == POT ||
                Actual() == DIVENTERA ||
                Actual() == AND)
            {
                int operador = Actual();
                indice++;
                int tipoDer = Factor();
                //AND
                if (operador == AND)
                {
                    if (tipoIzq != LOGICO || tipoDer != LOGICO)
                    {
                        throw new Exception(
                            $"Error semantico en linea {LineaActual()}:\n" +
                            $"El operador 'And' requiere dos expresiones logicas.");
                    }

                    polish.Emitir("AND"); //POLISH
                    tipoIzq = LOGICO;
                }
                //OPERADORES ARITMETICOS
                else
                {
                    if (!EsNumerico(tipoIzq) || !EsNumerico(tipoDer))
                    {
                        throw new Exception(
                            $"Error semantico en linea {LineaActual()}:\n" +
                            $"El operador '{NombreToken(operador)}' " +
                            $"requiere operandos numericos.");
                    }

                    //POLISH: Emitir la instrucción correspondiente al operador aritmético
                    if (operador == 109) polish.Emitir("MUL"); // *
                    else if (operador == 110) polish.Emitir("DIV"); // /
                    else if (operador == MOD) polish.Emitir("MOD"); // mod
                    else if (operador == POT) polish.Emitir("POW"); // ^
                    else if (operador == DIVENTERA) polish.Emitir("IDIV"); // div

                    tipoIzq = TipoNumericoResultante(
                        tipoIzq, tipoDer);
                }
            }
            return tipoIzq;
        }

        // FACTOR DIAGRAMA 25
        int Factor()
        {
            if (Actual() == 107 || Actual() == 108) // + o -
            {
                int operador = Actual();
                indice++; // consume + o -

                int tipo = Factor(); // el operando

                if (!EsNumerico(tipo))
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El operador unario '{NombreToken(operador)}' " +
                        $"requiere un operando numérico.");
                }
                //POLISH: niega el tope de la pila
                if (operador == 108) polish.Emitir("NEG"); //POLISH

                return tipo; // +x y -x mantienen el tipo (entero o real)
            }
            //ID
            if (Actual() == ID)
            {
                string nombre = LexActual();
                //Llamada a funcion
                if (indice + 1 < listaTokens.Count && listaTokens[indice + 1] == PAR_ABRE)
                {
                    return LlamadaFuncion();
                }
                //VErifica que el id exista
                int tipo = ObtenerTipoID(nombre);

                //SEMANTICA: AGREGUE Obtener el simbolo completo
                Simbolo simbolo = ObtenerSimbolo(nombre);

                Recibir(ID);

                //Uso de arreglo: A[i] o B[i][j]
                if (Actual() == CORCHETE_ABRE)
                {
                    LeerIndicesArreglo(simbolo);
                    polish.Emitir("LDARR", NombreEmitir(nombre)); //POLISH: Cargar el elemento del arreglo
                }
                else
                {
                    //Si es un arreglo pero no escribieron inidces no se puede usar directamente como valor.
                    if (simbolo.EsArreglo)
                    {
                        throw new Exception(
                            $"Error semantico en linea {LineaActual()}:\n" +
                            $"El arreglo '{nombre}' requiere " +
                            $"{simbolo.Dimensiones.Count} indice(s).");
                    }
                    polish.Emitir("PUSH", NombreEmitir(nombre)); //POLISH:variable simple Cargar el valor de la variable
                }
                //++
                //if (Actual() == 119)
                //{
                //    //++ solamente puede aplicarse a numeros
                //    if (tipo != ENTERO && tipo != REAL_TIPO)
                //    {
                //        throw new Exception(
                //            $"Error semantico en linea {LineaActual()}:\n" +
                //            $"El operador '++' requiere una variable numerica.");
                //    }
                //    Recibir(119);
                //    //POLISH: incrementa y guarda
                //    polish.Emitir("PUSH", "1");
                //    polish.Emitir("ADD");
                //    polish.Emitir("STORE", NombreEmitir(nombre));
                //}
                ////--
                //else if (Actual() == 120)
                //{
                //    if (tipo != ENTERO && tipo != REAL_TIPO)
                //    {
                //        throw new Exception(
                //            $"Error semantico en linea {LineaActual()}:\n" +
                //            $"El operador '--' requiere una variable numerica");
                //    }
                //    Recibir(120);
                //    //POLISH:decrementa y guarda
                //    polish.Emitir("PUSH", "1");
                //    polish.Emitir("SUB");
                //    polish.Emitir("STORE", NombreEmitir(nombre));
                //}
                //return tipo;
                // ++ / -- como expresión: solo variables simples (no arreglos)
                // Los arreglos se incrementan como instrucción en Asignacion()
                if (Actual() == 119) // ++
                {
                    if (simbolo.EsArreglo)
                    {
                        throw new Exception(
                            $"Error semantico en linea {LineaActual()}:\n" +
                            $"'++' sobre elemento de arreglo solo se permite como instrucción " +
                            $"(ej. {nombre}[i]++;), no dentro de una expresión.");
                    }
                    if (tipo != ENTERO && tipo != REAL_TIPO)
                    {
                        throw new Exception(
                            $"Error semantico en linea {LineaActual()}:\n" +
                            $"El operador '++' requiere una variable numerica.");
                    }
                    Recibir(119);
                    // valor ya está en pila → +1 → guardar → dejar resultado en pila
                    polish.Emitir("PUSH", "1");
                    polish.Emitir("ADD");
                    polish.Emitir("STORE", NombreEmitir(nombre));
                    polish.Emitir("PUSH", NombreEmitir(nombre));
                }
                else if (Actual() == 120) // --
                {
                    if (simbolo.EsArreglo)
                    {
                        throw new Exception(
                            $"Error semantico en linea {LineaActual()}:\n" +
                            $"'--' sobre elemento de arreglo solo se permite como instrucción " +
                            $"(ej. {nombre}[i]--;), no dentro de una expresión.");
                    }
                    if (tipo != ENTERO && tipo != REAL_TIPO)
                    {
                        throw new Exception(
                            $"Error semantico en linea {LineaActual()}:\n" +
                            $"El operador '--' requiere una variable numerica.");
                    }
                    Recibir(120);
                    polish.Emitir("PUSH", "1");
                    polish.Emitir("SUB");
                    polish.Emitir("STORE", NombreEmitir(nombre));
                    polish.Emitir("PUSH", NombreEmitir(nombre));
                }
                return tipo;
            }

            //Entero
            else if (Actual() == NUM)
            {
                string valor = LexActual();//POLISH
                Recibir(NUM);
                polish.Emitir("PUSH", valor);//POLISH
                return ENTERO;
            }
            //REAl
            else if (Actual() == NUMREAL)
            {
                string valor = LexActual();//POLISH
                Recibir(NUMREAL);
                polish.Emitir("PUSH", valor);//POLISH
                return REAL_TIPO;
            }
            //CADENA
            else if (Actual() == CADENA_TXT)
            {
                string valor = LexActual(); // POLISH
                Recibir(CADENA_TXT);
                polish.Emitir("PUSH", valor); // POLISH
                return CADENA;
            }
            //BOOLEANOS
            else if (Actual() == VERDADERO || Actual() == FALSO)
            {
                string valor = (Actual() == VERDADERO) ? "1" : "0"; // POLISH
                indice++;
                polish.Emitir("PUSH", valor); // POLISH
                return LOGICO;
            }
            //NOT
            else if (Actual() == NOT)
            {
                Recibir(NOT);
                int tipo = Factor();
                if (tipo != LOGICO)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El operador 'Not' solamente puede aplicarse a expresiones logicas.");
                }
                polish.Emitir("NOT"); // POLISH
                return LOGICO;
            }
            //EXPRESION
            else if (Actual() == PAR_ABRE)
            {
                Recibir(PAR_ABRE);
                int tipo = Expresion();
                Recibir(PAR_CIERRA);
                return tipo;
            }
            throw new Exception(
                $"Error sintactico en linea {LineaActual()}:\n" +
                $"Factor inválido cerca de '{LexActual()}'.");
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
                if (Actual() == -1)
                {
                    throw new Exception(
                        $"Error sintáctico:\n" +
                        $"Falta '}}' para cerrar el bloque iniciado en la línea {lineaInicio}.");
                }

                if (Actual() == FIN)
                {
                    throw new Exception(
                        $"Error sintáctico en línea {LineaActual()}:\n" +
                        $"Falta '}}' para cerrar el bloque iniciado en la línea {lineaInicio}.");
                }

                // NO tratar SINO aquí como "falta }"
                // Instruccion() lanzará: sino sin bloque SI válido

                Instruccion();
            }

            Recibir(LLAVE_CIERRA);
        }

        ResultadoExpresion ArgumentoFuncion()
        {
            // Único caso especial: un arreglo completo (nombre seguido de ',' o ')')
            if (Actual() == ID &&
                !(indice + 1 < listaTokens.Count && listaTokens[indice + 1] == PAR_ABRE))
            {
                string nombre = LexActual();
                Simbolo simbolo = ObtenerSimbolo(nombre);
                int sig = indice + 1 < listaTokens.Count ? listaTokens[indice + 1] : -1;

                if (simbolo.EsArreglo && (sig == COMA || sig == PAR_CIERRA))
                {
                    Recibir(ID);
                    polish.Emitir("PUSH", NombreEmitir(nombre)); // POLISH: referencia al arreglo
                    return new ResultadoExpresion
                    {
                        Tipo = simbolo.Tipo,
                        EsArreglo = true,
                        Dimensiones = new List<int>(simbolo.Dimensiones)
                    };
                }
            }

            // Variable, elemento de arreglo, llamada o expresión: lo resuelve Expresion()
            int tipoArgumento = Expresion();
            return new ResultadoExpresion
            {
                Tipo = tipoArgumento,
                EsArreglo = false,
                Dimensiones = new List<int>()
            };
        }

        // DIAGRAMA 28 LLAMADAS DE FUNCIONES
        //AGREGAR SEMANTICA, PERMITIR DEL USO DE ARREGLOS 
        int LlamadaFuncion()
        {
            //obtiene el nombre de la funcion
            string nombre = LexActual();

            //busca funcion en la tabla de funciones
            FuncionSimbolo funcion = ObtenerFuncion(nombre);

            Recibir(ID);

            Recibir(PAR_ABRE);

            //contador de argumentos recibidos
            int cantidadArgumentos = 0;

            if (Actual() != PAR_CIERRA)
            {
                ResultadoExpresion argumento = ArgumentoFuncion();
                ////obtiene el tipo del primer argumento
                if (cantidadArgumentos >= funcion.Parametros.Count)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"La función '{nombre}' no acepta tantos parametros.");
                }

                Simbolo parametro = funcion.Parametros[cantidadArgumentos];
                //valida el primer argrumento
                ValidarParametro(parametro, argumento.Tipo, argumento.EsArreglo, argumento.Dimensiones);
                cantidadArgumentos++;

                //siguientes argumentos
                while (Actual() == COMA)
                {
                    Recibir(COMA);
                    argumento = ArgumentoFuncion();

                    if (cantidadArgumentos >= funcion.Parametros.Count)
                    {
                        throw new Exception(
                            $"Error semantico en linea {LineaActual()}:\n" +
                            $"La función '{nombre}' no acepta tantos parametros.");
                    }

                    parametro = funcion.Parametros[cantidadArgumentos];
                    ValidarParametro(parametro, argumento.Tipo, argumento.EsArreglo, argumento.Dimensiones);
                    cantidadArgumentos++;
                    //Expresion();
                }
            }
            Recibir(PAR_CIERRA);

            //verifica si faltaron argumentos
            if (cantidadArgumentos != funcion.Parametros.Count)
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    $"La función '{nombre}' requiere " +
                    $"{funcion.Parametros.Count} parametro(s), " +
                    $"pero se recibieron {cantidadArgumentos}.");
            }
            polish.Emitir("CALL", nombre); // POLISH: invoca la función
            //devuelve el tipo real de retorno
            return funcion.TipoRetorno;
        }

        // DIAGRAMA 28 DECISIONES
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
            int tipoCondicion = Expresion();
            if (tipoCondicion != LOGICO)
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    $"La condicion de 'si' debe ser de tipo logico, " +
                    $"pero se obtuvo '{NombreTipo(tipoCondicion)}'.");
            }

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

            int dirSaltoFalso = polish.Emitir("JMPF", "???"); // POLISH: salta si la condición es falsa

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
                int dirSaltoFin = polish.Emitir("JMP", "???");   // POLISH: brinca el SINO
                polish.Parchar(dirSaltoFalso, polish.DirActual); // POLISH: aquí empieza el SINO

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
                polish.Parchar(dirSaltoFin, polish.DirActual); // POLISH: fin del SI-SINO            }
            }
            else
            {
                polish.Parchar(dirSaltoFalso, polish.DirActual); // POLISH: fin del SI sin SINO
            }
        }

        #endregion

        #region SEMÁNTICA - DECLARACIÓN Y VALIDACIÓN DE SÍMBOLOS

        //SEMANTICA: Metodo para verificar que el ID no exista(Semantica), AGREGUE ESARREGLO Y DIMENSIONES
        void DeclararSimbolo(string nombre, int tipo, int linea, bool esArreglo = false, List<int> dimensiones = null)
        {
            if (tablaSimbolos.ContainsKey(nombre))
            {
                Simbolo anterior = tablaSimbolos[nombre];
                throw new Exception(
                    $"Error semantico en linea {linea}:\n" +
                    $"El identificador '{nombre}' ya fue declarado.\n" +
                    $"Declaracion anterior en linea {anterior.Linea}.");
            }
            tablaSimbolos.Add(nombre, new Simbolo
            {
                Nombre = nombre,
                Tipo = tipo,
                Linea = linea,
                //SEMANTICA: AGREGUE ESARARREGLO Y DIMENSIONES
                EsArreglo = esArreglo,
                Dimensiones = dimensiones ?? new List<int>()
            });
        }

        //SEMANTICA: 
        //Busca un símbolo primero en el ámbito local activo y luego en el global
        Simbolo ObtenerSimbolo(string nombre)
        {
            //Primero buscara en el ambito local
            if (tablaLocal != null && tablaLocal.ContainsKey(nombre))
            {
                return tablaLocal[nombre];
            }
            //Luego busca en el ambito global
            if (tablaSimbolos.ContainsKey(nombre))
            {
                return tablaSimbolos[nombre];
            }

            ////si no encuentra 
            if (tablaFunciones.ContainsKey(nombre))
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    $"'{nombre}' es una función; se esperaba una llamada con paréntesis.");
            }
            throw new Exception(
                $"Error semantico en linea {LineaActual()}:\n" +
                $"El identificador '{nombre}' no ha sido declarado.");
        }

        //SEMANTICA: Metodo para obtener el tipo de una variable
        private int ObtenerTipoID(string nombre)
        {
            Simbolo simbolo = ObtenerSimbolo(nombre);
            return simbolo.Tipo;
        }

        //SEMANTICA:
        // Obtiene los datos de una función registrada en la tabla global
        FuncionSimbolo ObtenerFuncion(string nombre)
        {
            if (!tablaFunciones.ContainsKey(nombre))
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    $"La funcion '{nombre}' no ha sido declarada.");
            }
            return tablaFunciones[nombre];
        }

        // Comprueba que los argumentos pasados a una función coincidan en tipo y dimensiones con sus parámetros
        void ValidarParametro(Simbolo parametro, int tipoArgumento, bool esArregloArgumento, List<int> dimensionesArgumento)
        {
            if (parametro.EsArreglo != esArregloArgumento)
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    $"El parametro '{parametro.Nombre}' " +
                    $"requiere {(parametro.EsArreglo ? "un arreglo" : "un valor")}, " +
                    $"pero se proporcionó {(esArregloArgumento ? "un arreglo" : "un valor")}.");
            }

            if (parametro.EsArreglo)
            {
                if (dimensionesArgumento == null)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El parametro '{parametro.Nombre}' requiere dimensiones, " +
                        $"pero no se proporcionaron.");
                }

                if (parametro.Dimensiones.Count != dimensionesArgumento.Count)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El parametro '{parametro.Nombre}' " +
                        $"requiere {parametro.Dimensiones.Count} dimensiones, " +
                        $"pero se proporcionaron {dimensionesArgumento.Count}.");
                }

                // Tipo del elemento del arreglo
                if (!TiposCompatiblesAsignacion(parametro.Tipo, tipoArgumento))
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El parametro '{parametro.Nombre}' es un arreglo de tipo " +
                        $"'{NombreTipo(parametro.Tipo)}', pero se recibio un arreglo de tipo " +
                        $"'{NombreTipo(tipoArgumento)}'.");
                }
                return;
            }

            // Valor escalar
            if (!TiposCompatiblesAsignacion(parametro.Tipo, tipoArgumento))
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    $"El parametro '{parametro.Nombre}' es de tipo " +
                    $"'{NombreTipo(parametro.Tipo)}', pero se recibio un argumento de tipo " +
                    $"'{NombreTipo(tipoArgumento)}'.");
            }
        }

        //SEMANTICA: nombre legible de los tipos
        string NombreTipo(int tipo)
        {
            switch (tipo)
            {
                case ENTERO: return "entero";
                case REAL_TIPO: return "real";
                case CADENA: return "cadena";
                case LOGICO: return "logico";
                case VACIA: return "vacia";
                default: return "desconocido";
            }
        }

        //SEMANTICA: Compatibilidad para asignaciones 
        // Compara si la asignación es compatible (mismo tipo o entero asignable a real)
        bool TiposCompatiblesAsignacion(int destino, int origen)
        {
            //mismo tipo
            if (destino == origen) return true;
            //Un entero si puede convertirse a real
            if (destino == REAL_TIPO && origen == ENTERO) return true;
            //un real si puede convertirse a entero (Se ignora la parte decimal)
            if (destino == ENTERO && origen == REAL_TIPO) return true;

            return false;
        }
        // Verifica tipos numéricos para operaciones aritméticas e incrementos (++, --, +=, etc.)
        bool EsNumerico(int tipo)
        {
            return tipo == ENTERO || tipo == REAL_TIPO;
        }
        // Determina si el tipo resultante de una operación debe ser entero o real
        int TipoNumericoResultante(int tipo1, int tipo2)
        {
            if (tipo1 == REAL_TIPO || tipo2 == REAL_TIPO)
            {
                return REAL_TIPO;
            }
            return ENTERO;
        }

        //SEMANTICA: AGREGUE LEER DIMENSIONES
        // Procesa sintaxis de arreglos, con un limite maximo de 2 dimensiones y valida tamaños enteros mayores a 0
        List<int> LeerDimensionesArreglo()
        {
            List<int> dimensiones = new List<int>();

            while (Actual() == CORCHETE_ABRE)
            {
                if (dimensiones.Count == 2)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"Los arreglos no pueden tener mas de dos dimensiones.");
                }

                Recibir(CORCHETE_ABRE);

                int tamano;

                // Tamaño escrito directamente:
                // arreglo[10]
                if (Actual() == NUM)
                {
                    tamano = int.Parse(LexActual());

                    Recibir(NUM);
                }

                // Tamaño mediante una variable:
                // arreglo[num]
                else if (Actual() == ID)
                {
                    string nombreDimension = LexActual();

                    Simbolo simboloDimension =
                        ObtenerSimbolo(nombreDimension);

                    // La variable utilizada como tamaño debe ser entero
                    if (simboloDimension.Tipo != ENTERO)
                    {
                        throw new Exception(
                            $"Error semantico en linea {LineaActual()}:\n" +
                            $"La variable '{nombreDimension}' utilizada " +
                            $"como tamaño del arreglo debe ser de tipo entero.");
                    }

                    // Debe tener un valor conocido
                    if (simboloDimension.Valor == null)
                    {
                        throw new Exception(
                            $"Error semantico en linea {LineaActual()}:\n" +
                            $"La variable '{nombreDimension}' debe tener " +
                            $"un valor asignado para utilizarse como tamaño del arreglo.");
                    }

                    tamano = Convert.ToInt32(simboloDimension.Valor);

                    Recibir(ID);
                }

                else
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El tamaño del arreglo debe ser un numero entero " +
                        $"o una variable entera con valor asignado.");
                }

                // El tamaño debe ser mayor que cero
                if (tamano <= 0)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El tamaño del arreglo debe ser mayor que cero.");
                }

                dimensiones.Add(tamano);

                Recibir(CORCHETE_CIERRA);
            }

            return dimensiones;
        }

        //SEMANTICA: AGREGUE LeerIndicesArreglo
        // Verifica que los accesos por índice [i][j] coincidan en tipo (entero) y dimensión con la variable
        void LeerIndicesArreglo(Simbolo simbolo)
        {
            int cantidadIndices = 0;

            while (Actual() == CORCHETE_ABRE)
            {
                if (!simbolo.EsArreglo)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El identificador '{simbolo.Nombre}' no es un arreglo.");
                }

                if (cantidadIndices >= simbolo.Dimensiones.Count)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El arreglo '{simbolo.Nombre}' tiene " +
                        $"{simbolo.Dimensiones.Count} dimension(es), " +
                        $"pero se estan usando mas indices de los permitidos.");
                }

                Recibir(CORCHETE_ABRE);

                int? valorIndice = null;

                if (Actual() == NUM &&
                    indice + 1 < listaTokens.Count &&
                    listaTokens[indice + 1] == CORCHETE_CIERRA)
                {
                    // Caso: A[2]
                    valorIndice = int.Parse(LexActual());
                }
                else if (Actual() == 108 && // -
                         indice + 1 < listaTokens.Count &&
                         listaTokens[indice + 1] == NUM &&
                         indice + 2 < listaTokens.Count &&
                         listaTokens[indice + 2] == CORCHETE_CIERRA)
                {
                    // Caso: A[-2]
                    valorIndice = -int.Parse(listaLexemas[indice + 1]);
                }
                else if (Actual() == 107 && // +
                         indice + 1 < listaTokens.Count &&
                         listaTokens[indice + 1] == NUM &&
                         indice + 2 < listaTokens.Count &&
                         listaTokens[indice + 2] == CORCHETE_CIERRA)
                {
                    // Caso: A[+2]
                    valorIndice = int.Parse(listaLexemas[indice + 1]);
                }

                int tipoIndice = Expresion();

                if (tipoIndice != ENTERO)
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El indice del arreglo '{simbolo.Nombre}' debe ser de tipo entero.");
                }

                if (valorIndice.HasValue)
                {
                    int tamano = simbolo.Dimensiones[cantidadIndices];

                    if (valorIndice.Value < 0 || valorIndice.Value >= tamano)
                    {
                        throw new Exception(
                            $"Error semantico en linea {LineaActual()}:\n" +
                            $"El índice {valorIndice.Value} está fuera de rango para el arreglo '{simbolo.Nombre}'.\n" +
                            $"La dimensión {cantidadIndices + 1} tiene tamaño {tamano} " +
                            $"(valores válidos: 0..{tamano - 1}).");
                    }
                }

                Recibir(CORCHETE_CIERRA);
                cantidadIndices++;
            }

            // Verificar que se hayan utilizado todas las dimensiones necesarias
            if (simbolo.EsArreglo &&
                cantidadIndices != simbolo.Dimensiones.Count)
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    $"El arreglo '{simbolo.Nombre}' requiere " +
                    $"{simbolo.Dimensiones.Count} indice(s) " +
                    $"para acceder a un elemento.");
            }
        }
        // SEMANTICA: inicializacion de arreglos
        // Permite: entero A[3] = {1,2,3}; y entero M[2][2] = {{1,2},{3,4}};
        void InicializarArreglo(string nombre, int tipo, List<int> dimensiones)
        {
            if (dimensiones.Count == 0)
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    "La inicializacion con llaves solamente puede utilizarse con arreglos.");
            }

            // Solo se permiten arreglos de hasta 2 dimensiones
            if (dimensiones.Count > 2)
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    "Los arreglos solamente pueden tener hasta 2 dimensiones.");
            }

            Recibir(LLAVE_ABRE);

            // ARREGLO DE UNA DIMENSION
            if (dimensiones.Count == 1)
            {
                int cantidad = 0;

                // Arreglo vacío
                if (Actual() != LLAVE_CIERRA)
                {
                    while (true)
                    {
                        // POLISH: empujar índice antes del valor
                        polish.Emitir("PUSH", cantidad.ToString());

                        int tipoElemento = Expresion();

                        if (!TiposCompatiblesAsignacion(tipo, tipoElemento))
                        {
                            throw new Exception(
                                $"Error semantico en linea {LineaActual()}:\n" +
                                $"El elemento del arreglo es de tipo " +
                                $"'{NombreTipo(tipoElemento)}' y se esperaba " +
                                $"'{NombreTipo(tipo)}'.");
                        }

                        // POLISH: guardar en nombre[cantidad]
                        polish.Emitir("STARR", NombreEmitir(nombre));
                        cantidad++;

                        if (Actual() == COMA)
                        {
                            Recibir(COMA);
                            continue;
                        }

                        break;
                    }
                }

                Recibir(LLAVE_CIERRA);

                // Validar cantidad de elementos
                if (cantidad != dimensiones[0])
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"El arreglo requiere {dimensiones[0]} elemento(s), " +
                        $"pero se proporcionaron {cantidad}.");
                }

                return;
            }

            // ARREGLO DE DOS DIMENSIONES
            int filas = 0;

            if (Actual() != LLAVE_ABRE)
            {
                throw new Exception(
                    $"Error sintactico en linea {LineaActual()}:\n" +
                    "Se esperaba '{' para iniciar la primera fila del arreglo.");
            }

            while (true)
            {
                Recibir(LLAVE_ABRE);

                int columnas = 0;

                if (Actual() != LLAVE_CIERRA)
                {
                    while (true)
                    {
                        // POLISH: empujar fila y columna antes del valor
                        polish.Emitir("PUSH", filas.ToString());
                        polish.Emitir("PUSH", columnas.ToString());

                        int tipoElemento = Expresion();

                        if (!TiposCompatiblesAsignacion(tipo, tipoElemento))
                        {
                            throw new Exception(
                                $"Error semantico en linea {LineaActual()}:\n" +
                                $"El elemento del arreglo es de tipo " +
                                $"'{NombreTipo(tipoElemento)}' y se esperaba " +
                                $"'{NombreTipo(tipo)}'.");
                        }
                        // POLISH: guardar en nombre[filas][columnas]
                        polish.Emitir("STARR", NombreEmitir(nombre));

                        columnas++;

                        if (Actual() == COMA)
                        {
                            Recibir(COMA);
                            continue;
                        }

                        break;
                    }
                }

                Recibir(LLAVE_CIERRA);

                // Validar columnas
                if (columnas != dimensiones[1])
                {
                    throw new Exception(
                        $"Error semantico en linea {LineaActual()}:\n" +
                        $"La dimensión 2 requiere {dimensiones[1]} elemento(s) " +
                        $"por fila, pero se proporcionaron {columnas}.");
                }

                filas++;

                if (Actual() == COMA)
                {
                    Recibir(COMA);

                    if (Actual() != LLAVE_ABRE)
                    {
                        throw new Exception(
                            $"Error sintactico en linea {LineaActual()}:\n" +
                            "Se esperaba '{' para iniciar la siguiente fila.");
                    }

                    continue;
                }

                break;
            }

            Recibir(LLAVE_CIERRA);

            // Validar filas
            if (filas != dimensiones[0])
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    $"La dimensión 1 requiere {dimensiones[0]} fila(s), " +
                    $"pero se proporcionaron {filas}.");
            }
        }

        //Semantica:
        // Transfiere el contenido de las tablas semánticas al DataGridView de la interfaz
        void LlenarTablaSimbolos()
        {
            dgvSemantica.Rows.Clear();
            //VariablesGlobales
            foreach (Simbolo s in tablaSimbolos.Values)
            {
                string arreglo = s.EsArreglo ? string.Join("", s.Dimensiones.ConvertAll(d => $"[{d}]")) : "No";
                dgvSemantica.Rows.Add(s.Nombre, "Variable", NombreTipo(s.Tipo), "Global", arreglo, s.Linea);
            }
            //Funciones y dentro de cada una: parametros y variables locales.
            foreach (FuncionSimbolo f in tablaFunciones.Values)
            {
                dgvSemantica.Rows.Add(f.Nombre, "Funcion", NombreTipo(f.TipoRetorno), "Global", "No", f.Linea);
                foreach (Simbolo s in f.Locales.Values)
                {
                    bool esParametro = f.Parametros.Exists(p => string.Equals(p.Nombre, s.Nombre, StringComparison.OrdinalIgnoreCase));
                    string categoria = esParametro ? "Parametro" : "Variable Local";
                    string arreglo = s.EsArreglo ? string.Join("", s.Dimensiones.ConvertAll(d => $"[{d}]")) : "No";
                    dgvSemantica.Rows.Add(s.Nombre, categoria, NombreTipo(s.Tipo), f.Nombre, arreglo, s.Linea);
                }
            }
        }

        #endregion

        #region POLISH
        public class InstruccionPolish
        {
            public int Direccion { get; set; }
            public string Mnemonico { get; set; }
            public string Operando { get; set; }

            public InstruccionPolish(int dir, string mnemonico, string operando = "")
            {
                Direccion = dir;
                Mnemonico = mnemonico;
                Operando = operando;
            }
        }

        public class GeneradorPolish
        {
            public List<InstruccionPolish> Memoria { get; private set; } = new List<InstruccionPolish>();

            public int DirActual => Memoria.Count;

            public int Emitir(string mnemonico, string operando = "")
            {
                int dir = Memoria.Count;
                Memoria.Add(new InstruccionPolish(dir, mnemonico, operando));
                return dir;
            }

            public void Parchar(int dirInstruccion, int dirDestino)
            {
                if (dirInstruccion >= 0 && dirInstruccion < Memoria.Count)
                    Memoria[dirInstruccion].Operando = dirDestino.ToString("D3");
            }

            public void Limpiar() => Memoria.Clear();
        }

        private void LlenarPolish()
        {
            dgvPolish.Rows.Clear();

            foreach (var inst in polish.Memoria)
            {
                dgvPolish.Rows.Add(
                    inst.Direccion.ToString("D3"),
                    inst.Mnemonico,
                    inst.Operando
                );
            }
        }

        void AbrirMarcoBreaks()
        {
            pilaBreaks.Push(new List<int>());
        }

        void CerrarMarcoBreaks(int dirSalida)
        {
            if (pilaBreaks.Count == 0) return;

            List<int> breaks = pilaBreaks.Pop();
            foreach (int dir in breaks)
                polish.Parchar(dir, dirSalida);
        }

        void EmitirRomper()
        {
            if (pilaBreaks.Count == 0)
            {
                throw new Exception(
                    $"Error semantico en linea {LineaActual()}:\n" +
                    $"'romper' solo puede usarse dentro de un ciclo.");
            }

            // JMP a parchar cuando se conozca la salida del ciclo
            int dir = polish.Emitir("JMP", "???");
            pilaBreaks.Peek().Add(dir);
        }
        #endregion

        #region BOTÓN ANALIZAR (LÉXICO, SINTÁCTICO Y SEMÁNTICO)

        // BOTON ANALIZAR
        private void btnAnalizar_Click_1(object sender, EventArgs e)
        {
            try
            {
                dgvTokens.Rows.Clear();
                dgvSemantica.Rows.Clear();
                dgvPolish.Rows.Clear();

                listaTokens.Clear();
                listaLexemas.Clear();
                listaLineas.Clear();

                tablaSimbolos.Clear();//limpia la tabla cada ve que analiza (Semantica) 
                tablaLocal = null;
                funcionActual = null;
                nivelCiclo = 0;
                huboRegresa = false;
                TipoRetornoActual = VACIA;

                polish.Limpiar();
                dirSaltoPrincipal = -1;
                pilaBreaks.Clear();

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
                        //SEMANTICA: Agregue los corchetes para los arreglos
                        case '[':
                            Add("[", CORCHETE_ABRE, lineaActual);
                            i++;
                            continue;
                        case ']':
                            Add("]", CORCHETE_CIERRA, lineaActual);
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

                tablaSimbolos.Clear();
                tablaFunciones.Clear();
                pilaBreaks.Clear();
                tablaLocal = null;

                indice = 0;

                Programa();

                if (indice < listaTokens.Count)
                {
                    throw new Exception(
                        $"Error sintáctico en línea {LineaActual()}: " +
                        $"Token inesperado '{LexActual()}'");
                }

                LlenarTablaSimbolos();
                LlenarPolish();

                MessageBox.Show("Sintaxis correcta");
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        // PASADA 1: solo registra firmas de funciones (sin analizar el cuerpo)
        void RecolectarFirmasFunciones()
        {
            int i = indice;
            //int i = matriz[8,8] + indice;

            while (i < listaTokens.Count && listaTokens[i] != INICIO)
            {
                if (listaTokens[i] == FUNCION)
                {
                    indice = i;

                    int lineaFuncion = LineaActual();
                    Recibir(FUNCION);

                    int tipoRetorno = Actual();
                    TipoDato();

                    string nombre = LexActual();
                    Recibir(ID);

                    Recibir(PAR_ABRE);
                    List<Simbolo> parametros = new List<Simbolo>();
                    if (EsTipo())
                        parametros = Parametros();
                    Recibir(PAR_CIERRA);

                    if (tablaFunciones.ContainsKey(nombre))
                    {
                        throw new Exception(
                            $"Error semantico en linea {lineaFuncion}:\n" +
                            $"La función '{nombre}' ya ha sido declarada.");
                    }

                    tablaFunciones.Add(nombre, new FuncionSimbolo
                    {
                        Nombre = nombre,
                        TipoRetorno = tipoRetorno,
                        Linea = lineaFuncion,
                        Parametros = parametros
                    });

                    // Saltar cuerpo: inicio ... fin
                    Recibir(INICIO);
                    while (Actual() != FIN && Actual() != -1)
                        indice++;
                    if (Actual() == FIN)
                        Recibir(FIN);

                    i = indice;
                }
                else
                {
                    i++;
                }
            }
        }
        #endregion

        #region EVENTOS DE LA INTERFAZ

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

        //borra todo el contenido del txtCadena
        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            txtCadena.Clear();
        }

        #region LINEAS DE CODIGO
        private void ActualizaNumeros(object sender, EventArgs e)
        {
            // Invalida el panel para forzar a ejecutarse el pnlNumerosLinea_Paint
            pnlNumerosLinea.Invalidate();
        }


        private void pnlNumerosLinea_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(txtCadena.BackColor);

            // Si el editor está vacío, dibuja al menos la línea 1
            if (string.IsNullOrEmpty(txtCadena.Text))
            {
                using (Brush brush = new SolidBrush(Color.FromArgb(133, 133, 133))) //color de los numeros de linea
                {
                    SizeF sz = e.Graphics.MeasureString("1", txtCadena.Font);
                    e.Graphics.DrawString("1", txtCadena.Font, brush, pnlNumerosLinea.Width - sz.Width - 6, 1);
                }
                return;
            }

            // Obtener el índice del primer y último carácter visible en pantalla
            int primerChar = txtCadena.GetCharIndexFromPosition(new Point(0, 0));
            int primeraLinea = txtCadena.GetLineFromCharIndex(primerChar);

            int ultimoChar = txtCadena.GetCharIndexFromPosition(new Point(txtCadena.ClientRectangle.Width, txtCadena.ClientRectangle.Height));
            int ultimaLinea = txtCadena.GetLineFromCharIndex(ultimoChar);
            // Dibujar cada número de línea en su coordenada Y exacta
            using (Brush brush = new SolidBrush(Color.FromArgb(133, 133, 133))) //color de los numeros de linea
            {
                for (int i = primeraLinea; i <= ultimaLinea; i++)
                {
                    int primerCharDeLinea = txtCadena.GetFirstCharIndexFromLine(i);
                    Point pos = txtCadena.GetPositionFromCharIndex(primerCharDeLinea);

                    string numTexto = (i + 1).ToString();
                    SizeF size = e.Graphics.MeasureString(numTexto, txtCadena.Font);
                    // Alineación a la derecha dentro del panel
                    float x = pnlNumerosLinea.Width - size.Width - 6;

                    // pos.Y es la posición real donde el RichTextBox renderiza esa línea
                    e.Graphics.DrawString(numTexto, txtCadena.Font, brush, x, pos.Y);
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult dialogo = MessageBox.Show("¿Desea cerrar CompiladorJD ?", "Cerrar Compilador", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (dialogo != DialogResult.OK)
            {
                e.Cancel = true;

            }

        }
        #endregion

        private void notifyIcon1_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
                this.WindowState = FormWindowState.Maximized;

            this.Activate();
        }

        #endregion

    }
}