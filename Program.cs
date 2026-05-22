int[] productos = new int[10];
string[] nombres = new string[10];
double[] precios = new double[10];
int[] cantidades = new int[10];
double totalVendido = 0;

while (true)
{
    Console.WriteLine("\n========== MENÚ ==========");
    Console.WriteLine("1. Registrar productos");
    Console.WriteLine("2. Mostrar productos");
    Console.WriteLine("3. Calcular total vendido");
    Console.WriteLine("4. Mostrar producto más vendido");
    Console.WriteLine("5. Mostrar promedio de ventas");
    Console.WriteLine("6. Salir");
    Console.WriteLine("==========================\n");

    Console.Write("Seleccione una opción: ");
    if (int.TryParse(Console.ReadLine(), out int opcion) && opcion >= 1 && opcion <= 6)
    {
        switch (opcion)
        {
            case 1:
                Console.WriteLine("\n--- Registrar productos ---");
                for (int i = 0; i < productos.Length; i++)
                {
                    Console.Write($"Ingrese el nombre del producto {i + 1}: ");
                    if (string.IsNullOrWhiteSpace(nombres[i] = Console.ReadLine()!))
                    {
                        Console.WriteLine("El nombre del producto no puede estar vacío. Intente nuevamente.");
                        i--;
                        continue;
                    }

                    Console.Write($"Ingrese el precio del producto {i + 1}: ");
                    if (!double.TryParse(Console.ReadLine(), out precios[i]) || precios[i] < 0)
                    {
                        Console.WriteLine("Precio no válido. Debe ser un número positivo. Intente nuevamente.");
                        i--;
                        continue;
                    }

                    Console.Write($"Ingrese la cantidad vendida del producto {i + 1}: ");
                    if (!int.TryParse(Console.ReadLine(), out cantidades[i]) || cantidades[i] < 0)
                    {
                        Console.WriteLine("Cantidad no válida. Debe ser un número positivo. Intente nuevamente.");
                        i--;
                        continue;
                    }
                    Console.WriteLine("---------------------------");
                }
                break;

            case 2:
                Console.WriteLine("\n--- Mostrar productos ---");
                Console.WriteLine("Producto\tPrecio\t\tCantidad");
                for (int i = 0; i < productos.Length; i++)
                {
                    Console.WriteLine($"{nombres[i]}\t\t{precios[i]}\t\t{cantidades[i]}");
                }
                break;

            case 3:
                Console.WriteLine("\n--- Calcular total vendido ---");
                totalVendido = 0;
                for (int i = 0; i < productos.Length; i++)
                {
                    totalVendido += precios[i] * cantidades[i];
                }
                Console.WriteLine($"Total Vendido: {totalVendido}");
                break;

            case 4:
                Console.WriteLine("\n--- Mostrar producto más vendido ---");
                int maxCantidad = cantidades[0];
                string productoMasVendido = nombres[0];
                
                for (int i = 1; i < productos.Length; i++)
                {
                    if (cantidades[i] > maxCantidad)
                    {
                        maxCantidad = cantidades[i];
                        productoMasVendido = nombres[i];
                    }
                }
                Console.WriteLine($"Producto más vendido: {productoMasVendido} con {maxCantidad} unidades vendidas.");
                break;

            case 5:
                Console.WriteLine("\n--- Mostrar promedio de ventas ---");
                totalVendido = 0;
                for (int i = 0; i < productos.Length; i++)
                {
                    totalVendido += precios[i] * cantidades[i];
                }
                
                double promedioVentas = totalVendido / productos.Length;
                Console.WriteLine($"Promedio de ventas: {promedioVentas}");
                break;

            case 6:
                Console.WriteLine("Saliendo del programa...");
                return;

            default:
                Console.WriteLine("Opción no válida. Por favor, seleccione una opción del 1 al 6.");
                break;
        }
    }
    else
    {
        Console.WriteLine("Opción no válida. Por favor, ingrese un número del 1 al 6.");
    }
}
