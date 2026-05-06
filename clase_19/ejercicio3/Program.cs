using System;

class Program
{
    static void Main()
    {
        double totalVentas = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.Write("Ingrese la compra del cliente " + i + ": ");
            double compra = double.Parse(Console.ReadLine());

            totalVentas += compra;
        }

        double promedio = totalVentas / 10;

        Console.WriteLine("\nRESULTADOS");
        Console.WriteLine("Ventas totales: C$" + totalVentas);
        Console.WriteLine("Promedio por cliente: C$" + promedio);

        if (totalVentas >= 15000)
        {
            Console.WriteLine("Se alcanzó la meta diaria.");
        }
        else
        {
            Console.WriteLine("No se alcanzó la meta diaria.");
        }
    }
}
