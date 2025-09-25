using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programa_1_Unidad_1
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("¿De qué tamaño quieres el vector?: ");
            int n = int.Parse(Console.ReadLine());

            int[] vector = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Ingresa el valor {i + 1}: ");
                vector[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\nVector generado:");
            for (int i = 0; i < n; i++)
            {
                Console.Write(vector[i] + " ");
            }
        }
    }
}
