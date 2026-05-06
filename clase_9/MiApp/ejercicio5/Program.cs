using System;

namespace ProyectoDivisas
{
    class Program
    {
        static void Main(string[] args)
        {
            double dolares;
            double tipoCambio;
            double cordobas;

            Console.WriteLine("Ingrese la cantidad en dolares:");
            dolares = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Ingrese el tipo de cambio:");
            tipoCambio = Convert.ToDouble(Console.ReadLine());

            cordobas = dolares * tipoCambio;

            Console.WriteLine("El equivalente en cordobas es: " + cordobas);

        }
    }
}

