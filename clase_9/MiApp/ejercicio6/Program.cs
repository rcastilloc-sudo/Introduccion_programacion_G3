using System;

namespace ProyectoAgricola
{
    class Program
    {
        static void Main(string[] args)
        {
            double baseTerreno;
            double alturaTerreno;
            double area;

            Console.WriteLine("Ingrese la base del terreno:");
            baseTerreno = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Ingrese la altura del terreno:");
            alturaTerreno = Convert.ToDouble(Console.ReadLine());

            area = baseTerreno * alturaTerreno;

            Console.WriteLine("El area total del terreno es: " + area + " metros cuadrados");

        }
    }
}

