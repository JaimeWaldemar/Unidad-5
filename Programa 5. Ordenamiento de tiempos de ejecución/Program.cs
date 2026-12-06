using System;

class Programa5
{
    static void Main()
    {
        Console.WriteLine("=== PROGRAMA 5: TIEMPOS DE EJECUCION (SHELLSORT) ===");
        Console.WriteLine("1. Capturar tiempos manualmente (ms)");
        Console.WriteLine("2. Generar tiempos aleatorios");
        Console.Write("Elige una opcion (1 o 2): ");
        string opcion = Console.ReadLine();

        int n;
        double[] tiempos;

        if (opcion == "1")
        {
            Console.Write("\n¿Cuantas mediciones vas a capturar?: ");
            n = int.Parse(Console.ReadLine());
            tiempos = new double[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Tiempo {i + 1} (ms): ");
                tiempos[i] = double.Parse(Console.ReadLine());
            }
        }
        else
        {
            Console.Write("\n¿Cuantas mediciones aleatorias quieres generar?: ");
            n = int.Parse(Console.ReadLine());
            tiempos = new double[n];
            Random rnd = new Random();

            for (int i = 0; i < n; i++)
            {
                tiempos[i] = Math.Round(1.0 + (rnd.NextDouble() * 499.0), 2);
            }
        }

        Console.WriteLine("\n--- LISTA ORIGINAL (ms) ---");
        MostrarTiempos(tiempos);

        int comparaciones = 0;
        int movimientos = 0;

        for (int gap = n / 2; gap > 0; gap /= 2)
        {
            for (int i = gap; i < n; i++)
            {
                double temp = tiempos[i];
                int j = i;

                while (j >= gap)
                {
                    comparaciones++;
                    if (tiempos[j - gap] > temp)
                    {
                        tiempos[j] = tiempos[j - gap];
                        j -= gap;
                        movimientos++;
                    }
                    else
                    {
                        break;
                    }
                }

                if (j != i)
                {
                    tiempos[j] = temp;
                    movimientos++;
                }
            }
        }

        Console.WriteLine("\n--- LISTA ORDENADA (ms) ---");
        MostrarTiempos(tiempos);

        Console.WriteLine("\n--- METRICAS SHELLSORT ---");
        Console.WriteLine($"Comparaciones realizadas : {comparaciones}");
        Console.WriteLine($"Movimientos realizados   : {movimientos}");

        Console.WriteLine("\nPresiona Enter para finalizar...");
        Console.ReadLine();
    }

    static void MostrarTiempos(double[] arreglo)
    {
        for (int i = 0; i < arreglo.Length; i++)
        {
            Console.Write($"{arreglo[i]:F2} ms" + (i < arreglo.Length - 1 ? " | " : "\n"));
        }
    }
}