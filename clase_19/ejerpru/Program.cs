Console.Clear();

int positivos = 0;
int negativos = 0;
int ceros = 0;

Console.ForegroundColor = ConsoleColor.DarkYellow;
for (int i = 1; i <= 10; i++)
{
    Console.Write("Ingrese un número entero: ");
    int numero = int.Parse(Console.ReadLine());

    if (numero > 0)
        positivos++;
    else if (numero < 0)
        negativos++;
    else
        ceros++;
}
Console.ResetColor();

Console.ForegroundColor = ConsoleColor.DarkGreen;
Console.WriteLine("\nRESULTADOS");
Console.WriteLine($"Positivos: {positivos}");
Console.WriteLine($"Negativos: {negativos}");
Console.WriteLine($"Ceros: {ceros}");

int mayor = positivos;

if (negativos > mayor)
    mayor = negativos;

if (ceros > mayor)
    mayor = ceros;

switch (mayor)
{
    case int _ when (positivos == negativos && positivos == ceros):
        Console.WriteLine("No hay predominio claro.");
        break;

    case int _ when (positivos == mayor && positivos != negativos && positivos != ceros):
        Console.WriteLine("Predominan los números positivos.");
        break;

    case int _ when (negativos == mayor && negativos != positivos && negativos != ceros):
        Console.WriteLine("Predominan los números negativos.");
        break;

    case int _ when (ceros == mayor && ceros != positivos && ceros != negativos):
        Console.WriteLine("Predominan los ceros.");
        break;

    default:
        Console.WriteLine("No hay predominio claro.");
        break;
}
Console.ResetColor();