using System;

class Programa8
{
    static void Main()
    {
        Console.WriteLine("=== ORDENAMIENTO DE FOLIOS DE VENTAS (RADIX SORT) ===");
        Console.WriteLine("1. Capturar folios y ventas manualmente");
        Console.WriteLine("2. Generar folios y ventas aleatorios");
        Console.Write("Elige una opcion (1 o 2): ");
        string opcion = Console.ReadLine();

        int n;
        int[] folios;
        string[] descripciones;
        double[] montos;

        if (opcion == "1")
        {
            Console.Write("\n¿Cuantas ventas vas a registrar?: ");
            n = int.Parse(Console.ReadLine());
            folios = new int[n];
            descripciones = new string[n];
            montos = new double[n];

            for (int i = 0; i < n; i++)
            {
                int folio;
                do
                {
                    Console.Write($"\nFolio numerico positivo {i + 1}: ");
                    folio = int.Parse(Console.ReadLine());
                } while (folio < 0);

                folios[i] = folio;
                Console.Write("Descripcion del producto/venta: ");
                descripciones[i] = Console.ReadLine();
                Console.Write("Monto ($): ");
                montos[i] = double.Parse(Console.ReadLine());
            }
        }
        else
        {
            Console.Write("\n¿Cuantos registros aleatorios quieres generar?: ");
            n = int.Parse(Console.ReadLine());
            folios = new int[n];
            descripciones = new string[n];
            montos = new double[n];

            string[] catalogo = { "Laptop", "Teclado", "Monitor", "Mouse", "Impresora", "Escritorio", "Silla", "Router" };
            Random rnd = new Random();

            for (int i = 0; i < n; i++)
            {
                folios[i] = rnd.Next(1000, 9999);
                descripciones[i] = catalogo[rnd.Next(catalogo.Length)];
                montos[i] = Math.Round(150.0 + (rnd.NextDouble() * 4850.0), 2);
            }
        }

        Console.WriteLine("\n--- REGISTROS ORIGINALES ---");
        MostrarVentas(folios, descripciones, montos);

        RadixSortVentas(folios, descripciones, montos);

        Console.WriteLine("\n--- REGISTROS ORDENADOS POR FOLIO (ASCENDENTE) ---");
        MostrarVentas(folios, descripciones, montos);

        Console.WriteLine("\nPresiona Enter para finalizar...");
        Console.ReadLine();
    }

    static void RadixSortVentas(int[] folios, string[] descripciones, double[] montos)
    {
        if (folios.Length == 0) return;

        int maximo = folios[0];
        for (int i = 1; i < folios.Length; i++)
        {
            if (folios[i] > maximo)
                maximo = folios[i];
        }

        for (int exp = 1; maximo / exp > 0; exp *= 10)
        {
            OrdenarPorDigito(folios, descripciones, montos, exp);
        }
    }

    static void OrdenarPorDigito(int[] folios, string[] descripciones, double[] montos, int exp)
    {
        int n = folios.Length;

        int[] salidaFolios = new int[n];
        string[] salidaDesc = new string[n];
        double[] salidaMontos = new double[n];
        int[] conteo = new int[10];

        for (int i = 0; i < n; i++)
        {
            int digito = (folios[i] / exp) % 10;
            conteo[digito]++;
        }

        for (int i = 1; i < 10; i++)
        {
            conteo[i] += conteo[i - 1];
        }

        for (int i = n - 1; i >= 0; i--)
        {
            int digito = (folios[i] / exp) % 10;
            int pos = conteo[digito] - 1;

            salidaFolios[pos] = folios[i];
            salidaDesc[pos] = descripciones[i];
            salidaMontos[pos] = montos[i];

            conteo[digito]--;
        }

        for (int i = 0; i < n; i++)
        {
            folios[i] = salidaFolios[i];
            descripciones[i] = salidaDesc[i];
            montos[i] = salidaMontos[i];
        }
    }

    static void MostrarVentas(int[] folios, string[] descripciones, double[] montos)
    {
        for (int i = 0; i < folios.Length; i++)
        {
            Console.WriteLine($"Folio: {folios[i]} | {descripciones[i],-12} | ${montos[i]:F2}");
        }
    }
}