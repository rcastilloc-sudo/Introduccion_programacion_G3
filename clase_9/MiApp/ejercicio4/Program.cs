using System;

namespace ProyectoTransporte
{
    class Program
    {
        static void Main(string[] args)
        {
            double precio;
            int dias;
            double total;

            Console.WriteLine("Ingrese el precio del pasaje:");
            precio = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Ingrese los dias de asistencia:");
            dias = Convert.ToInt32(Console.ReadLine());

            total = precio * 2 * dias;

            Console.WriteLine("El gasto total es: " + total);
        }
    }
}