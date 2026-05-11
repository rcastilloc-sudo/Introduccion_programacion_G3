const int Dias = 7;
double[] temperaturas = new double[Dias];

Console.WriteLine("Registro de temperaturas máximas de la semana\n");

for (int i = 0; i < Dias; i++)
{
    while (true)
    {
        Console.Write($"Ingrese la temperatura del día {i + 1}: ");
        string? entrada = Console.ReadLine();

        if (double.TryParse(entrada, out double valor))
        {
            temperaturas[i] = valor;
            break;
        }

        Console.WriteLine("Valor inválido. Por favor ingrese un número válido.");
    }
}

Console.WriteLine("\nTemperaturas registradas:");
for (int i = 0; i < Dias; i++)
{
    Console.WriteLine($"Día {i + 1}: {temperaturas[i]:F1} °C");
}

double suma = 0;
double maxima = temperaturas[0];
double minima = temperaturas[0];

foreach (double temp in temperaturas)
{
    suma += temp;
    if (temp > maxima) maxima = temp;
    if (temp < minima) minima = temp;
}

double promedio = suma / Dias;

Console.WriteLine($"\nPromedio semanal: {promedio:F1} °C");
Console.WriteLine($"Temperatura más alta: {maxima:F1} °C");
Console.WriteLine($"Temperatura más baja: {minima:F1} °C");

