using System;

class Programa6
{
    static void Main()
    {
        bool repetir = true;

        while (repetir)
        {
            Console.Clear();
            Console.WriteLine("=== ORDENAMIENTO DE MATRICULAS (SHELLSORT) ===");
            Console.WriteLine("1. Capturar matriculas manualmente (minimo 15)");
            Console.WriteLine("2. Generar 15 matriculas aleatorias");
            Console.Write("Elige una opcion (1 o 2): ");
            string opcion = Console.ReadLine();

            int n = 15;
            int[] matriculas;

            if (opcion == "1")
            {
                Console.Write("\n¿Cuantas matriculas vas a capturar? (Minimo 15): ");
                n = int.Parse(Console.ReadLine());
                if (n < 15)
                {
                    Console.WriteLine("Se ajusto a 15 matriculas como minimo.");
                    n = 15;
                }

                matriculas = new int[n];
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"Matricula {i + 1}: ");
                    matriculas[i] = int.Parse(Console.ReadLine());
                }
            }
            else
            {
                matriculas = new int[n];
                Random rnd = new Random();
                for (int i = 0; i < n; i++)
                {
                    matriculas[i] = rnd.Next(200000, 260000);
                }
            }

            Console.WriteLine("\n--- MATRICULAS ORIGINALES ---");
            MostrarMatriculas(matriculas);

            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = matriculas[i];
                    int j = i;

                    while (j >= gap && matriculas[j - gap] > temp)
                    {
                        matriculas[j] = matriculas[j - gap];
                        j -= gap;
                    }

                    matriculas[j] = temp;
                }
            }

            Console.WriteLine("\n--- MATRICULAS ORDENADAS (ASCENDENTE) ---");
            MostrarMatriculas(matriculas);

            Console.Write("\n¿Deseas repetir el proceso con otra secuencia de datos? (s/n): ");
            string resp = Console.ReadLine().ToLower();
            repetir = (resp == "s" || resp == "si");
        }
    }

    static void MostrarMatriculas(int[] arreglo)
    {
        for (int i = 0; i < arreglo.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {arreglo[i]}");
        }
    }
}