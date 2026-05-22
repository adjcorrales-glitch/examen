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
