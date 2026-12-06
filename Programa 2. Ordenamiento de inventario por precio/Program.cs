using System;

class Program2
{
    static void Main()
    {
        Console.WriteLine("=== INVENTARIO DE PRODUCTOS ===");
        Console.WriteLine("1. Capturar productos manualmente (minimo 10)");
        Console.WriteLine("2. Cargar 10 productos predefinidos");
        Console.Write("Elige una opcion (1 o 2): ");
        string opcion = Console.ReadLine();

        string[] nombres;
        double[] precios;
        int n = 10;

        if (opcion == "1")
        {
            Console.Write("\n¿Cuantos productos vas a registrar? (Minimo 10): ");
            n = int.Parse(Console.ReadLine());
            if (n < 10)
            {
                Console.WriteLine("Se ajusto a 10 productos como minimo.");
                n = 10;
            }

            nombres = new string[n];
            precios = new double[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nombre del producto {i + 1}: ");
                nombres[i] = Console.ReadLine();
                Console.Write($"Precio de {nombres[i]}: ");
                precios[i] = double.Parse(Console.ReadLine());
            }
        }
        else
        {
            nombres = new string[]
            {
                "Teclado Mecanico", "Mouse Inalambrico", "Monitor 24 pulgadas",
                "Audifonos Gamer", "Memoria USB 64GB", "Disco SSD 1TB",
                "Webcam HD", "Silla Ergonomica", "Microfono Condensador", "Pad Mouse XL"
            };
            precios = new double[]
            {
                850.00, 320.50, 3400.00,
                690.00, 180.00, 1450.00,
                540.00, 4200.00, 1100.00, 210.00
            };
        }

        Console.WriteLine("\n--- INVENTARIO ORIGINAL ---");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"{nombres[i]} - ${precios[i]:F2}");
        }

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (precios[j] > precios[j + 1])
                {
                    double tempPrecio = precios[j];
                    precios[j] = precios[j + 1];
                    precios[j + 1] = tempPrecio;

                    string tempNombre = nombres[j];
                    nombres[j] = nombres[j + 1];
                    nombres[j + 1] = tempNombre;
                }
            }
        }

        Console.WriteLine("\n--- INVENTARIO ORDENADO (MENOR A MAYOR) ---");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"{i + 1}. {nombres[i]} - ${precios[i]:F2}");
        }

        string menuBusqueda = "";
        while (menuBusqueda != "3")
        {
            Console.WriteLine("\n--- BUSQUEDA EN INVENTARIO ORDENADO ---");
            Console.WriteLine("1. Ver producto mas barato");
            Console.WriteLine("2. Ver producto mas caro");
            Console.WriteLine("3. Salir");
            Console.Write("Elige una opcion: ");
            menuBusqueda = Console.ReadLine();

            if (menuBusqueda == "1")
            {
                Console.WriteLine($"\nProducto mas barato: {nombres[0]} (${precios[0]:F2})");
            }
            else if (menuBusqueda == "2")
            {
                Console.WriteLine($"\nProducto mas caro: {nombres[n - 1]} (${precios[n - 1]:F2})");
            }
        }
    }
}