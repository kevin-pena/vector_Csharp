using System;

namespace MemoriaDinamicaVectores
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Ejemplo de Memoria Dinámica en C# ===");

            // Solicitar tamaño del vector en tiempo de ejecución
            Console.Write("Ingrese el tamaño del vector: ");
            int tamaño = int.Parse(Console.ReadLine());

            // Creación dinámica del vector (memoria dinámica en el heap)
            int[] vector = new int[tamaño];

            // Llenado del vector
            for (int i = 0; i < vector.Length; i++)
            {
                Console.Write($"Ingrese el valor para la posición [{i}]: ");
                vector[i] = int.Parse(Console.ReadLine());
            }

            // Mostrar el contenido del vector
            Console.WriteLine("\nContenido del vector:");
            for (int i = 0; i < vector.Length; i++)
            {
                Console.WriteLine($"Posición [{i}] = {vector[i]}");
            }

            Console.WriteLine("\nEl vector fue creado dinámicamente en tiempo de ejecución.");
            Console.ReadKey();
        }
    }
}


