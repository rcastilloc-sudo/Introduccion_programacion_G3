using System;

class Caso9
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Caso 9: Transformación Cronológica de Edad ===");

        Console.Write("Ingrese su edad en años: ");
        int edadAnios = int.Parse(Console.ReadLine());

        int edadMeses = edadAnios * 12;

        Console.WriteLine("Su edad en meses es: " + edadMeses);

    }
}
