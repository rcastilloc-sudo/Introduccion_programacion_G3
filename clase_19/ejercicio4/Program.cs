using System;

class Program
{
    static void Main()
    {
        int aprobados = 0;
        int reprobados = 0;
        double sumaNotas = 0;

        for (int i = 1; i <= 12; i++)
        {
            Console.Write("Ingrese la nota del estudiante " + i + ": ");
            double nota = double.Parse(Console.ReadLine());

            sumaNotas += nota;

            if (nota >= 60)
            {
                aprobados++;
            }
            else
            {
                reprobados++;
            }
        }

        double promedio = sumaNotas / 12;
        double porcentajeAprobacion = (aprobados * 100.0) / 12;

        Console.WriteLine("\nRESULTADOS");
        Console.WriteLine("Aprobados: " + aprobados);
        Console.WriteLine("Reprobados: " + reprobados);
        Console.WriteLine("Promedio general: " + promedio);
        Console.WriteLine("Porcentaje de aprobación: " + porcentajeAprobacion + "%");
    }
}
