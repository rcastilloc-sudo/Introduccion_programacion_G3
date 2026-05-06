using System;

namespace totalpago
{
    
class Program
{
    static void Main()
    {
        // Entrada de datos
        Console.Write("Ingrese el precio del producto 1: ");
        double precioProducto1 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese el precio del producto 2: ");
        double precioProducto2 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese el precio del producto 3: ");
        double precioProducto3 = double.Parse(Console.ReadLine());

        // Proceso
        double total = precioProducto1 + precioProducto2 + precioProducto3;

        // Salida
        Console.WriteLine("El total a pagar es: " + total);
    }
}

}

