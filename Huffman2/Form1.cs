using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;

namespace Huffman2
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            InitializeDataGridView();
        }
        private void InitializeDataGridView()
        {
            dataGridViewFrecuencias.Columns.Add("Caracter", "Caracter");
            dataGridViewFrecuencias.Columns.Add("Frecuencia", "Frecuencia");
            dataGridViewFrecuencias.Columns.Add("Huffman", "Huffman");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buttonComprimir_Click(object sender, EventArgs e)
        {
            textBoxInformacion.Text = "";

            string textoEntrada = textBoxEntrada.Text;

            if (string.IsNullOrEmpty(textoEntrada))
            {
                MessageBox.Show("Por favor, ingrese un texto válido.");
                return;
            }

            Dictionary<char, string> codigosHuffman = GenerarCodigosHuffman(textoEntrada);
            MostrarCodigosHuffman(codigosHuffman);

            //Armar la linea de informacion
            foreach (var letra in textBoxEntrada.Text)
            {
                foreach (var kv in codigosHuffman)
                {
                    if (kv.Key == letra)
                    {
                        textBoxInformacion.Text =  textBoxInformacion.Text + kv.Value;
                        break;
                    }
                }
            }

            int bitsParidad = calcularParidad(textBoxInformacion.Text.Length);

            textBoxParidad.Text = AgregarBitsParidad(textBoxInformacion.Text);
            textBoxCadenaEntrada.Text = textBoxInformacion.Text;
            textBoxBitsdeParidadSalida.Text =  invertirString(hallarLosBitsDeParidad(textBoxParidad.Text));


        }

        private Dictionary<char, int> ObtenerFrecuenciaCaracteres(string texto)
        {
            Dictionary<char, int> frecuenciaCaracteres = new Dictionary<char, int>();
            foreach (char c in texto)
            {
                if (frecuenciaCaracteres.ContainsKey(c))
                {
                    frecuenciaCaracteres[c]++;
                }
                else
                {
                    frecuenciaCaracteres[c] = 1;
                }
            }
            return frecuenciaCaracteres;
        }

        private class NodoHuffman
        {
            public char Caracter { get; set; }
            public int Frecuencia { get; set; }
            public NodoHuffman Izquierda { get; set; }
            public NodoHuffman Derecha { get; set; }
        }

        private Dictionary<char, string> GenerarCodigosHuffman(string texto)
        {
            Dictionary<char, int> frecuenciaCaracteres = ObtenerFrecuenciaCaracteres(texto);

            var nodos = frecuenciaCaracteres.Select(kv => new NodoHuffman
            {
                Caracter = kv.Key,
                Frecuencia = kv.Value
            }).ToList();
            // Armo los nodos y los ordenos segun si van a la dereca o izquierda
            while (nodos.Count > 1)
            {
                nodos = nodos.OrderBy(nodo => nodo.Frecuencia).ToList();

                NodoHuffman izquierda = nodos[0];
                NodoHuffman derecha = nodos[1];
                nodos.Remove(izquierda);
                nodos.Remove(derecha);
                // creo un nuevo objeto que tiene los dos hijos y estos crean a su padre
                NodoHuffman padre = new NodoHuffman
                {
                    Frecuencia = izquierda.Frecuencia + derecha.Frecuencia,
                    Izquierda = izquierda,
                    Derecha = derecha
                };

                nodos.Add(padre);
            }
            // caso base en donde solo exista un nodo
            var codigosHuffman = new Dictionary<char, string>();
            if (nodos.Count == 1)
            {
                NodoHuffman raiz = nodos[0];
                RecorrerArbolHuffman(raiz, "", codigosHuffman);
            }

            return codigosHuffman;
        }

        private void RecorrerArbolHuffman(NodoHuffman nodo, string codigo, Dictionary<char, string> codigosHuffman)
        {
            //caso base en donde el nodo ya no tenga hijos
            if (nodo.Izquierda == null && nodo.Derecha == null)
            {
                codigosHuffman[nodo.Caracter] = codigo;
                return;
            }
            // Busqueda por niveles
            RecorrerArbolHuffman(nodo.Izquierda, codigo + "0", codigosHuffman);
            RecorrerArbolHuffman(nodo.Derecha, codigo + "1", codigosHuffman);
        }

        private void MostrarCodigosHuffman(Dictionary<char, string> codigosHuffman)
        {
            dataGridViewFrecuencias.Rows.Clear();
            var frecuenciaCaracteres = ObtenerFrecuenciaCaracteres(textBoxEntrada.Text);
            foreach (var kv in codigosHuffman)
            {
                dataGridViewFrecuencias.Rows.Add(kv.Key, frecuenciaCaracteres[kv.Key], kv.Value);
            }
        }
        static string AgregarBitsParidad(string codigoBinario)
        {
            int n = codigoBinario.Length;
            int numBitsParidad = 0;

            // Calcular el número de bits de paridad necesario (2^k >= n + k + 1)
            while (Math.Pow(2, numBitsParidad) < n + numBitsParidad + 1)
            {
                numBitsParidad++;
            }

            // Crear un arreglo para almacenar el código binario con bits de paridad
            char[] codigoConParidad = new char[n + numBitsParidad];

            // Rellenar el arreglo con el código binario original
            for (int i = 0, j = 0; i < codigoConParidad.Length; i++)
            {
                if (esPotenciaDeDos(i + 1))
                {
                    // Si es un bit de paridad, inicialmente lo dejamos en 0
                    codigoConParidad[i] = '0';
                }
                else
                {
                    // Si no es un bit de paridad, copiamos el bit del código original
                    codigoConParidad[i] = codigoBinario[j++];
                }
            }

            // Calcular los bits de paridad
            for (int i = 0; i < numBitsParidad; i++)
            {
                int bitPos = (int)Math.Pow(2, i);
                char paridad = CalcularParidad(codigoConParidad, bitPos);
                codigoConParidad[bitPos - 1] = paridad;
            }

            return new string(codigoConParidad);
        }

        static char CalcularParidad(char[] codigoConParidad, int bitPos)
        {
            int n = codigoConParidad.Length;
            char paridad = '0';

            for (int i = bitPos - 1; i < n; i += bitPos * 2)
            {
                for (int j = 0; j < bitPos && i + j < n; j++)
                {
                    if (codigoConParidad[i + j] == '1')
                    {
                        // Si el bit es '1', invertimos la paridad
                        paridad = (paridad == '0') ? '1' : '0';
                    }
                }
            }

            return paridad;
        }




        private static bool esPotenciaDeDos(int x)
        {
            return (x & (x - 1)) == 0;
        }


        private static int calcularParidad(int largo)
        {
            int p = 0;
            while (Math.Pow(2, p) < largo + 1 + p)
            {
                p++;
            }

            return p;
        }

        private string hallarLosBitsDeParidad(string lineaDeDatos)
        {
            char [] chars = lineaDeDatos.ToCharArray();
            int indice = 1;
            string bitParidad = "";
            foreach(var item in chars)
            {
                if(esPotenciaDeDos(indice))
                {
                    bitParidad = chars[indice - 1] + bitParidad;
                }
                indice ++ ;
            }
            return bitParidad;

        }

        private void buttonComprobar_Click(object sender, EventArgs e)
        {
            textBoxCadenaParidadEntrada.Text = AgregarBitsParidad(textBoxCadenaEntrada.Text);
            textBoxParidadEntrada.Text = invertirString(hallarLosBitsDeParidad(textBoxCadenaParidadEntrada.Text));

            // Calculamos si hay error
            textBoxError.Text = invertirString(RealizarXOR(textBoxBitsdeParidadSalida.Text, textBoxParidadEntrada.Text));
            string error = textBoxError.Text;
            labelError.Text = Convert.ToInt32(error, 2).ToString();

        }
        static string invertirString(string input)
        {
            char[] charArray = input.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }
        static string RealizarXOR(string cadena1, string cadena2)
        {
            if (cadena1.Length != cadena2.Length)
            {
                throw new ArgumentException("Las cadenas deben tener la misma longitud para realizar XOR.");
            }

            char[] resultado = new char[cadena1.Length];

            for (int i = 0; i < cadena1.Length; i++)
            {
                char bit1 = cadena1[i];
                char bit2 = cadena2[i];

                if ((bit1 == '0' && bit2 == '1') || (bit1 == '1' && bit2 == '0'))
                {
                    resultado[i] = '1'; // Un bit es 1 y el otro es 0, establece el resultado en 1.
                }
                else
                {
                    resultado[i] = '0'; // Ambos bits son iguales, establece el resultado en 0.
                }
            }

            return new string(resultado);
        }
    }
}