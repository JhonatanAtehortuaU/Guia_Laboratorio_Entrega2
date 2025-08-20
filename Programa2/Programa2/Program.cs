using System;
using System.Collections.Generic;

namespace SopaDeLetras
{
    class Program
    {
        static Random rand = new Random();

        static void Main(string[] args)
        {
            Console.WriteLine("=== SOPA DE LETRAS ===");
            Console.Write("Ingrese el tamaño de la sopa (ej: 15): ");
            int n = int.Parse(Console.ReadLine());

            Console.Write("¿Cuántas palabras desea ingresar?: ");
            int cantidad = int.Parse(Console.ReadLine());

            List<string> palabras = new List<string>();
            for (int i = 0; i < cantidad; i++)
            {
                Console.Write($"Palabra {i + 1}: ");
                palabras.Add(Console.ReadLine().ToUpper());
            }

            char[,] sopa = GenerarSopa(n, palabras);

            ImprimirSopa(sopa);
        }

        // Generar sopa de letras
        static char[,] GenerarSopa(int n, List<string> palabras)
        {
            char[,] sopa = new char[n, n];

            // Rellenar con letras aleatorias
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    sopa[i, j] = (char)('A' + rand.Next(26));

            // Insertar palabras
            foreach (string palabra in palabras)
                InsertarPalabra(sopa, palabra);

            return sopa;
        }

        // Insertar palabra en la sopa
        static void InsertarPalabra(char[,] sopa, string palabra)
        {
            int n = sopa.GetLength(0);
            bool colocado = false;

            while (!colocado)
            {
                int fila = rand.Next(n);
                int col = rand.Next(n);
                int direccion = rand.Next(8); // 0..7 direcciones

                if (PuedeColocar(sopa, palabra, fila, col, direccion))
                {
                    for (int k = 0; k < palabra.Length; k++)
                    {
                        int f = fila + k * Direcciones[direccion, 0];
                        int c = col + k * Direcciones[direccion, 1];
                        sopa[f, c] = palabra[k];
                    }
                    colocado = true;
                }
            }
        }

        // Validar si se puede colocar
        static bool PuedeColocar(char[,] sopa, string palabra, int fila, int col, int dir)
        {
            int n = sopa.GetLength(0);

            for (int k = 0; k < palabra.Length; k++)
            {
                int f = fila + k * Direcciones[dir, 0];
                int c = col + k * Direcciones[dir, 1];

                if (f < 0 || f >= n || c < 0 || c >= n)
                    return false;
            }
            return true;
        }

        // 8 direcciones (horizontal, vertical, diagonales)
        static int[,] Direcciones = new int[,]
        {
            { 0, 1 },  // derecha
            { 0, -1 }, // izquierda
            { 1, 0 },  // abajo
            { -1, 0 }, // arriba
            { 1, 1 },  // diagonal abajo-derecha
            { -1, -1}, // diagonal arriba-izquierda
            { 1, -1},  // diagonal abajo-izquierda
            { -1, 1}   // diagonal arriba-derecha
        };

        // Mostrar sopa
        static void ImprimirSopa(char[,] sopa)
        {
            int n = sopa.GetLength(0);
            Console.WriteLine("\n=== SOPA DE LETRAS ===");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    Console.Write(sopa[i, j] + " ");
                Console.WriteLine();
            }
        }
    }
}
