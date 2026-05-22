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
