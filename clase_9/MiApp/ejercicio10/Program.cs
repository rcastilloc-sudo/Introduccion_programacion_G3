using System;

class Caso10
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Caso 10: Estimación de Consumo de Agua Familiar ===");

        Console.Write("Ingrese el consumo diario de agua (en litros): ");
        double consumoDiario = double.Parse(Console.ReadLine());

        double consumoMensual = consumoDiario * 30;

        Console.WriteLine("El consumo mensual estimado es: " + consumoMensual + " litros");

    }
}
