using System;

class Program
{
    static void Main()
    {
        int presentes = 0;
        int ausentes = 0;

        for (int i = 1; i <= 20; i++)
        {
            Console.Write("¿El estudiante " + i + " asistió? (S/N): ");
            string respuesta = Console.ReadLine().ToUpper();

            if (respuesta == "S")
            {
                presentes++;
            }
            else
            {
                ausentes++;
            }
        }

        double porcentaje = (presentes * 100.0) / 20;

        Console.WriteLine("\nRESULTADOS");
        Console.WriteLine("Presentes: " + presentes);
        Console.WriteLine("Ausentes: " + ausentes);
        Console.WriteLine("Porcentaje de asistencia: " + porcentaje + "%");
    }
}
