using System;

class Programa4
{
    static int comparaciones = 0;
    static int intercambios = 0;

    static void Main()
    {
        Console.WriteLine("=== PROGRAMA 4: RANKING DEPORTIVO (QUICKSORT) ===");
        Console.Write("¿Cuantos participantes vas a registrar?: ");
        int n = int.Parse(Console.ReadLine());

        string[] nombres = new string[n];
        double[] puntajes = new double[n];

        Console.WriteLine();
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nombre del participante {i + 1}: ");
            nombres[i] = Console.ReadLine();
            Console.Write($"Puntaje de {nombres[i]}: ");
            puntajes[i] = double.Parse(Console.ReadLine());
        }

        Console.WriteLine("\n--- LISTA DE INSCRITOS ---");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"{nombres[i]}: {puntajes[i]} pts");
        }

        QuickSortDescendente(nombres, puntajes, 0, n - 1);

        Console.WriteLine("\n--- RANKING FINAL (MAYOR A MENOR) ---");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Posicion #{i + 1} -> {nombres[i]} ({puntajes[i]} pts)");
        }

        Console.WriteLine("\n--- METRICAS QUICKSORT ---");
        Console.WriteLine($"Comparaciones realizadas : {comparaciones}");
        Console.WriteLine($"Intercambios realizados  : {intercambios}");

        Console.WriteLine("\nPresiona Enter para finalizar...");
        Console.ReadLine();
    }

    static void QuickSortDescendente(string[] nombres, double[] puntajes, int izquierda, int derecha)
    {
        if (izquierda < derecha)
        {
            int indicePivote = Particion(nombres, puntajes, izquierda, derecha);
            QuickSortDescendente(nombres, puntajes, izquierda, indicePivote - 1);
            QuickSortDescendente(nombres, puntajes, indicePivote + 1, derecha);
        }
    }

    static int Particion(string[] nombres, double[] puntajes, int izquierda, int derecha)
    {
        double pivote = puntajes[derecha];
        int i = izquierda - 1;

        for (int j = izquierda; j < derecha; j++)
        {
            comparaciones++;
            if (puntajes[j] >= pivote)
            {
                i++;
                Intercambiar(nombres, puntajes, i, j);
            }
        }

        Intercambiar(nombres, puntajes, i + 1, derecha);
        return i + 1;
    }

    static void Intercambiar(string[] nombres, double[] puntajes, int a, int b)
    {
        if (a != b)
        {
            double tempPuntaje = puntajes[a];
            puntajes[a] = puntajes[b];
            puntajes[b] = tempPuntaje;

            string tempNombre = nombres[a];
            nombres[a] = nombres[b];
            nombres[b] = tempNombre;

            intercambios++;
        }
    }
}