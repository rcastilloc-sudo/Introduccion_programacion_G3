Console.Clear();
Console.ForegroundColor= ConsoleColor.Yellow;
Console.WriteLine("-----------------------");
Console.WriteLine("SISTEMA DE AUTORIZACION");
Console.WriteLine("-----------------------");
Console.ResetColor();

Console.ForegroundColor= ConsoleColor.DarkGreen;
Console.Write("Ingrese su edad: ");
int edad = int.Parse(Console.ReadLine());

Console.Write("¿Tiene entrada VIP? (si/no): ");
bool tieneVIP = Console.ReadLine().ToLower() == "si";

Console.Write("¿Tiene autorización? (si/no): ");
bool tieneAutorizacion = Console.ReadLine().ToLower() == "si";

if (edad >= 18)
    {
        Console.BackgroundColor=ConsoleColor.DarkGreen;
        Console.WriteLine("Puede ingresar");
        Console.ResetColor();

        if (tieneVIP)
            {
                Console.BackgroundColor=ConsoleColor.DarkGreen;
                Console.WriteLine("Accede a zona VIP");
                Console.ResetColor();
            }
        else
            {
                Console.BackgroundColor=ConsoleColor.DarkGreen;
                Console.WriteLine("Accede a zona general");
                Console.ResetColor();
            }
    }
else
    {
    if (tieneAutorizacion)
        {
        Console.BackgroundColor=ConsoleColor.DarkGreen;
        Console.WriteLine("Puede ingresar a zona general");
        Console.ResetColor();
        }
    else
        {
        Console.BackgroundColor=ConsoleColor.DarkRed;
        Console.WriteLine("No puede ingresar");
        Console.ResetColor();
        }
    }
 


