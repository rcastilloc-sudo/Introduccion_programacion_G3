Console.Clear();

try
{
    Console.ForegroundColor = ConsoleColor.DarkBlue;
       Console.WriteLine("---------------------------------------");
    Console.WriteLine("Menu");
    Console.WriteLine("1. Evaluar si es positivo, negativo o cero");
    Console.WriteLine("2. Evaluar si es par o impar");
    Console.WriteLine("------------------------------------------");
    Console.Write("Opcion: ");
    Console.ResetColor();
    
    int opcion = int.Parse(Console.ReadLine());

    Console.Write("Ingrese un número: ");
    int numero = int.Parse(Console.ReadLine());

    string resultado = "";

    switch (opcion)
    {
        case 1:
            if (numero > 0)
            {
                resultado = "El número es positivo";
            }
            else if (numero < 0)
            {
                resultado = "El número es negativo";
            }
            else
            {
                resultado = "El número es cero";
            }
            break;

        case 2:
            if (numero % 2 == 0)
            {
                resultado = "El número es par";
            }
            else
            {
                resultado = "El número es impar";
            }
            break;

        default:
            resultado = "Opción no válida";
            break;
    }

    Console.WriteLine(resultado);
}
catch (FormatException)
{
    Console.WriteLine("Error: Debes ingresar un número válido.");
}
catch (Exception)
{
    Console.WriteLine("Ocurrió un error inesperado.");
}