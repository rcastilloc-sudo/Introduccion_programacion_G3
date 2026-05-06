using System;

class Program
{
    static void Main()
    {
        int positivos = 0;
        int negativos = 0;
        int ceros = 0;

        for (int i = 1; i <= 15; i++)
        {
            Console.Write("Ingrese un número entero: ");
            int numero = int.Parse(Console.ReadLine());

            if (numero > 0)
            {
                positivos++;
            }
            else if (numero < 0)
            {
                negativos++;
            }
            else
            {
                neutros++;
            }
        }

        Console.WriteLine("\nRESULTADOS");
        Console.WriteLine("Positivos: " + positivos);
        Console.WriteLine("Negativos: " + negativos);
        Console.WriteLine("Neutros: " + neutros);

        if (positivos > negativos && positivos > neutros)
        {
            Console.WriteLine("Predominaron los números positivos.");
        }
        else if (negativos > positivos && negativos > neutros)
        {
            Console.WriteLine("Predominaron los números negativos.");
        }
        else if (neutros > positivos && neutros > negativos)
        {
            Console.WriteLine("Predominaron los números neutros.");
        }
        else
        {
            Console.WriteLine("Hubo empate entre categorías.");
        }
    }
}
