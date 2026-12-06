using System;

class Programa1
{
    static void Main()
    {
        string[] nombres;
        double[] calificaciones;
        int n = 0;

        Console.WriteLine("=== PROGRAMA 1: ORDENAMIENTO Y ESTADISTICAS ===");
        Console.WriteLine("1. Capturar nombres y calificaciones");
        Console.WriteLine("2. Generar conjunto de calificaciones aleatorias");
        Console.Write("Elige una opcion (1 o 2): ");
        string opcion = Console.ReadLine();

        if (opcion == "1")
        {
            Console.Write("\n¿Cuantos estudiantes vas a capturar?: ");
            n = int.Parse(Console.ReadLine());
            nombres = new string[n];
            calificaciones = new double[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nombre {i + 1}: ");
                nombres[i] = Console.ReadLine();
                Console.Write($"Calificacion de {nombres[i]}: ");
                calificaciones[i] = double.Parse(Console.ReadLine());
            }
        }
        else
        {
            Console.Write("\n¿Cuantos registros aleatorios quieres generar?: ");
            n = int.Parse(Console.ReadLine());
            nombres = new string[n];
            calificaciones = new double[n];
            Random rnd = new Random();

            for (int i = 0; i < n; i++)
            {
                nombres[i] = "Estudiante " + (i + 1);
                calificaciones[i] = rnd.Next(50, 101);
            }
        }

        Console.Write("\nOrdenar de: (1) Menor a Mayor  o  (2) Mayor a Menor: ");
        bool ascendente = Console.ReadLine() == "1";

        Console.WriteLine("\n--- LISTA ORIGINAL ---");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"{nombres[i]}: {calificaciones[i]}");
        }

        int comparaciones = 0;
        int intercambios = 0;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                comparaciones++;

                bool debeCambiar = ascendente
                    ? calificaciones[j] > calificaciones[j + 1]
                    : calificaciones[j] < calificaciones[j + 1];

                if (debeCambiar)
                {
                    double tempCalif = calificaciones[j];
                    calificaciones[j] = calificaciones[j + 1];
                    calificaciones[j + 1] = tempCalif;

                    string tempNombre = nombres[j];
                    nombres[j] = nombres[j + 1];
                    nombres[j + 1] = tempNombre;

                    intercambios++;
                }
            }
        }

        Console.WriteLine("\n--- LISTA ORDENADA ---");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"{nombres[i]}: {calificaciones[i]}");
        }

        double suma = 0;
        int aprobados = 0;
        int reprobados = 0;

        for (int i = 0; i < n; i++)
        {
            suma += calificaciones[i];
            if (calificaciones[i] >= 70)
                aprobados++;
            else
                reprobados++;
        }

        double promedio = suma / n;
        double menor = ascendente ? calificaciones[0] : calificaciones[n - 1];
        double mayor = ascendente ? calificaciones[n - 1] : calificaciones[0];
        string alumnoMenor = ascendente ? nombres[0] : nombres[n - 1];
        string alumnoMayor = ascendente ? nombres[n - 1] : nombres[0];

        Console.WriteLine("\n--- ESTADISTICAS ---");
        Console.WriteLine($"Promedio general   : {promedio:F2}");
        Console.WriteLine($"Calificacion mayor : {mayor} ({alumnoMayor})");
        Console.WriteLine($"Calificacion menor : {menor} ({alumnoMenor})");
        Console.WriteLine($"Aprobados (>=70)   : {aprobados}");
        Console.WriteLine($"Reprobados (<70)   : {reprobados}");

        Console.WriteLine("\n--- CONTEO BURBUJA ---");
        Console.WriteLine($"Comparaciones      : {comparaciones}");
        Console.WriteLine($"Intercambios       : {intercambios}");

        Console.WriteLine("\nPresiona Enter para finalizar...");
        Console.ReadLine();
    }
}