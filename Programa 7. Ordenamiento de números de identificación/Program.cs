using System;

class Programa7
{
    static void Main()
    {
        Console.WriteLine("=== ORDENAMIENTO POR DISTRIBUCION (RADIX SORT) ===");
        Console.WriteLine("1. Capturar numeros enteros no negativos");
        Console.WriteLine("2. Generar numeros aleatorios");
        Console.Write("Elige una opcion (1 o 2): ");
        string opcion = Console.ReadLine();

        int n;
        int[] numeros;

        if (opcion == "1")
        {
            Console.Write("\n¿Cuantos numeros vas a capturar?: ");
            n = int.Parse(Console.ReadLine());
            numeros = new int[n];

            for (int i = 0; i < n; i++)
            {
                int valor;
                do
                {
                    Console.Write($"Numero {i + 1} (entero >= 0): ");
                    valor = int.Parse(Console.ReadLine());
                } while (valor < 0);

                numeros[i] = valor;
            }
        }
        else
        {
            Console.Write("\n¿Cuantos numeros aleatorios quieres generar?: ");
            n = int.Parse(Console.ReadLine());
            numeros = new int[n];
            Random rnd = new Random();

            for (int i = 0; i < n; i++)
            {
                numeros[i] = rnd.Next(0, 1000);
            }
        }

        Console.WriteLine("\n--- LISTA ORIGINAL ---");
        MostrarArreglo(numeros);

        RadixSort(numeros);

        Console.WriteLine("\n--- LISTA ORDENADA ---");
        MostrarArreglo(numeros);

        Console.WriteLine("\nPresiona Enter para finalizar...");
        Console.ReadLine();
    }

    static void RadixSort(int[] arreglo)
    {
        if (arreglo.Length == 0) return;

        int maximo = arreglo[0];
        for (int i = 1; i < arreglo.Length; i++)
        {
            if (arreglo[i] > maximo)
                maximo = arreglo[i];
        }

        for (int exp = 1; maximo / exp > 0; exp *= 10)
        {
            OrdenarPorDigito(arreglo, exp);
        }
    }

    static void OrdenarPorDigito(int[] arreglo, int exp)
    {
        int n = arreglo.Length;
        int[] salida = new int[n];
        int[] conteo = new int[10];

        for (int i = 0; i < n; i++)
        {
            int digito = (arreglo[i] / exp) % 10;
            conteo[digito]++;
        }

        for (int i = 1; i < 10; i++)
        {
            conteo[i] += conteo[i - 1];
        }

        for (int i = n - 1; i >= 0; i--)
        {
            int digito = (arreglo[i] / exp) % 10;
            salida[conteo[digito] - 1] = arreglo[i];
            conteo[digito]--;
        }

        for (int i = 0; i < n; i++)
        {
            arreglo[i] = salida[i];
        }
    }

    static void MostrarArreglo(int[] arreglo)
    {
        for (int i = 0; i < arreglo.Length; i++)
        {
            Console.Write(arreglo[i] + (i < arreglo.Length - 1 ? ", " : "\n"));
        }
    }
}