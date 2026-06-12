using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Compi1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // MATRIZ DE TRANSICIÓN (22 x 20)
        int[,] matriz = new int[22, 20]
        {
        // a-z 0-9  _   .   e   +   -   ¡   !   #   /   =   >   <   *  EOL EOF O.C TAB ESP
        { 1,   4,  0,  0,  1, 15, 16, 10,  0, 11, 17, 18, 19, 20, 21,  0,  0,  0,  0,  0 }, //0
        { 1,   1,  2,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101 }, //1
        { -3,  3,  2, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1 }, //2
        { -3,  3,  2,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101 }, //3
        {102,  4,102,  5,  7,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102 }, //4
        { -2,  6, -2, -2, -2, -2, -2, -2, -1, -2, -2, -2, -2, -2, -2, -2, -2, -2, -2, -2 }, //5
        {103,  6,103,103,  7,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103 }, //6
        { -3,  9, -3, -3, -3,  8,  8, -3, -3, -1, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3 }, //7
        { -2,  9, -2, -2, -2, -2, -2, -2, -1, -2, -2, -2, -2, -2, -2, -2, -2, -2, -2, -2 }, //8
        {103,  9,103,103,103,103,103,103,103,104,103,103,103,103,103,103,103,103,103,103 }, //9
        { 10, 10, 10, 10, 10, 10, 10, 10,104, 10, 10, 10, 10, 10, 10, -4, -4, 10, -4, -4 }, //10
        { 14, 14, 14, 14, 14, 14, 14, 14, 14, 12, 14, 14, 14, 14, 14,105,105, 14,105,105 }, //11
        { 12, 12, 12, 12, 12, 12, 12, 12, 12, 13, 12, 12, 12, 12, 12, -5, -5, -5, -5, -5 }, //12
        { 12, 12, 12, 12, 12, 12, 12, 12, 12,106, 12, 12, 12, 12, 12, -5, -5, -5, -5, -5 }, //13
        { 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14,105,105, 14,105,105 }, //14
        {107,107,107,107,107,119,107,107,107,107,107,115,107,107,107,107,107,107,107,107 }, //15
        {108,108,108,108,108,108,120,108,108,108,108,116,108,108,108,108,108,108,108,108 }, //16
        {110,110,110,110,110,110,110,110,110,110,110,118,110,110,110,110,110,110,110,110 }, //17
        {114,114,114,114,114,114,114,114,114,114,114,121,114,114,114,114,114,114,114,114 }, //18
        {123,123,123,123,123,123,123,123,123,123,123,125,123,123,123,123,123,123,123,123 }, //19
        {124,124,124,124,124,124,124,124,124,124,124,126,122,124,124,124,124,124,124,124 }, //20
        {109,109,109,109,109,109,109,109,109,109,109,117,109,109,109,109,109,109,109,109 }  //21
        };

        int obtenerColumna(char c)
        {
            if (char.IsLetter(c) && c != 'e' && c != 'E') return 0;
            if (char.IsDigit(c)) return 1;
            if (c == '_') return 2;
            if (c == '.') return 3;
            if (c == 'e' || c == 'E') return 4;
            if (c == '+') return 5;
            if (c == '-') return 6;
            if (c == '¡') return 7;
            if (c == '!') return 8;
            if (c == '#') return 9;
            if (c == '/') return 10;
            if (c == '=') return 11;
            if (c == '>') return 12;
            if (c == '<') return 13;
            if (c == '*') return 14;
            if (c == '\n') return 15;
            if (c == '\0') return 16;
            if (c == '\t') return 18;
            if (c == ' ') return 19;

            return 17; // Otros caracteres
        }

        private void btnAnalizar_Click(object sender, EventArgs e)
        {
            string cadena = txtCadena.Text + "\0";
            int estado = 0;
            foreach (char c in cadena)
            {
                int columna = obtenerColumna(c);
                int estadoAnterior = estado;
                estado = matriz[estado, columna];

                // SI HAY ERROR
                if (estado < 0)
                {
                    string esperado = "";
                    switch (estadoAnterior)
                    {
                        case 0:
                            esperado = "Se esperaba una letra o un número para iniciar.";
                            break;

                        case 1:
                            esperado = "Se esperaba letra, número o '_'.";
                            break;

                        case 2:
                            esperado = "No puede terminar con '_'. Se esperaba letra o número.";
                            break;

                        case 4:
                            esperado = "Se esperaba un número o un punto decimal.";
                            break;

                        case 5:
                            esperado = "Después del punto (.) se esperaba un número.";
                            break;

                        case 7:
                            esperado = "Después de 'e' se esperaba un número o signo (+/-).";
                            break;

                        case 8:
                            esperado = "Después del signo del exponente se esperaba un número.";
                            break;

                        default:
                            esperado = "Transición no válida.";
                            break;
                    }

                    MessageBox.Show(
                        "Error en el estado " + estadoAnterior +
                        "\nCarácter recibido: '" + c + "'" +
                        "\n" + esperado,
                        "Error Léxico",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                // SI LLEGA A ESTADO FINAL (100+)
                if (estado >= 100)
                {
                    MessageBox.Show(
                        "La cadena terminó en el estado: " + estadoAnterior,
                        "Resultado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }
            }
        }
    }
}