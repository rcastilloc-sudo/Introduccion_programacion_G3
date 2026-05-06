using System;

namespace promediodenotas
{
class Program
{
    static void Main()
    {
        double nota2;
        // Entrada de datos
        Console.Write("Ingrese la nota 1: ");
        double nota1 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese la nota 2: ");
        nota2 = double.Parse(Console.ReadLine());

        // Proceso
        double promedio = (nota1 + nota2) / 2;

        // Salida
        Console.WriteLine("El promedio del estudiante es: " + promedio);
    }
}

}


