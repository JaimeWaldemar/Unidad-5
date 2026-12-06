using System;

class Programa3
{
    static int comparaciones = 0;
    static int llamadasRecursivas = 0;

    static void Main()
    {
        int n = 20;
        int[] numeros = new int[n];

        Console.WriteLine("=== PROGRAMA 3: CLASIFICACION CON QUICKSORT ===");
        Console.WriteLine("1. Capturar 20 numeros enteros");
        Console.WriteLine("2. Generar 20 numeros aleatorios");
        Console.Write("Elige una opcion (1 o 2): ");
        string opcion = Console.ReadLine();

        if (opcion == "1")
        {
            Console.WriteLine();
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Numero {i + 1}: ");
                numeros[i] = int.Parse(Console.ReadLine());
            }
        }
        else
        {
            Random rnd = new Random();
            for (int i = 0; i < n; i++)
            {
                numeros[i] = rnd.Next(1, 101);
            }
        }

        Console.WriteLine("\n--- LISTA ORIGINAL ---");
        MostrarArreglo(numeros);

        QuickSort(numeros, 0, n - 1);

        Console.WriteLine("\n--- LISTA ORDENADA ---");
        MostrarArreglo(numeros);

        Console.WriteLine("\n--- METRICAS QUICKSORT ---");
        Console.WriteLine($"Comparaciones realizadas : {comparaciones}");
        Console.WriteLine($"Llamadas recursivas      : {llamadasRecursivas}");

        Console.WriteLine("\nPresiona Enter para finalizar...");
        Console.ReadLine();
    }

    static void QuickSort(int[] arreglo, int izquierda, int derecha)
    {
        llamadasRecursivas++;

        if (izquierda < derecha)
        {
            int indicePivote = Particion(arreglo, izquierda, derecha);
            QuickSort(arreglo, izquierda, indicePivote - 1);
            QuickSort(arreglo, indicePivote + 1, derecha);
        }
    }

    static int Particion(int[] arreglo, int izquierda, int derecha)
    {
        int pivote = arreglo[derecha];
        int i = izquierda - 1;

        for (int j = izquierda; j < derecha; j++)
        {
            comparaciones++;
            if (arreglo[j] <= pivote)
            {
                i++;
                int temp = arreglo[i];
                arreglo[i] = arreglo[j];
                arreglo[j] = temp;
            }
        }

        int tempPivote = arreglo[i + 1];
        arreglo[i + 1] = arreglo[derecha];
        arreglo[derecha] = tempPivote;

        return i + 1;
    }

    static void MostrarArreglo(int[] arreglo)
    {
        for (int i = 0; i < arreglo.Length; i++)
        {
            Console.Write(arreglo[i] + (i < arreglo.Length - 1 ? ", " : "\n"));
        }
    }
}