const int Dias = 7;
double[] ventas = new double[Dias];

Console.WriteLine("Registro de ventas diarias de la semana\n");

for (int i = 0; i < Dias; i++)
{
    while (true)
    {
        Console.Write($"Ingrese la venta del día {i + 1}: ");
        string? entrada = Console.ReadLine();

        if (double.TryParse(entrada, out double monto) && monto >= 0)
        {
            ventas[i] = monto;
            break;
        }

        Console.WriteLine("Valor inválido. Por favor ingrese un monto numérico mayor o igual a 0.");
    }
}

double totalVendido = 0;
int diasMayor150 = 0;
double ventaMinima = ventas[0];

foreach (double venta in ventas)
{
    totalVendido += venta;
    if (venta > 150) diasMayor150++;
    if (venta < ventaMinima) ventaMinima = venta;
}

Console.WriteLine($"\nTotal vendido en la semana: {totalVendido:F2}");
Console.WriteLine($"Días con ventas superiores a 150: {diasMayor150}");
Console.WriteLine($"Venta más baja registrada: {ventaMinima:F2}");
