int numero;
while (true)
{
    Console.Write("Ingrese un numero entero: ");
    if (int.TryParse(Console.ReadLine()!, out numero))
    {
        break;
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("ERROR. Solo puedes ingresar un NUMERO ENTERO.");
        Console.ResetColor();
    }
}
Console.WriteLine("Los antecesores elevados al cubo son: ");
int contador = 1;
while (contador < numero)
{
    int cubo = (int)Math.Pow(contador, 3);
    Console.WriteLine($"{contador}^3 = {cubo}");
    contador++;
}