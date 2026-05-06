//leer la edad de una persona y decir si es mayor o menor de edad
Console.Clear();
int edad;
Console.ForegroundColor=ConsoleColor.DarkBlue;
Console.WriteLine("----------------------");
Console.WriteLine("Mayor o menor de edad?");
Console.WriteLine("----------------------");
Console.ResetColor();

Console.ForegroundColor= ConsoleColor.DarkYellow;
Console.Write("Ingresa tu edad: ");
edad = Convert.ToInt16(Console.ReadLine());
Console.ResetColor();

if(edad >= 18)
{
    Console.BackgroundColor= ConsoleColor.Green;
    Console.WriteLine("Eres mayor de edad");
    Console.ResetColor();
}
else
{
    Console.BackgroundColor= ConsoleColor.Red;
    Console.WriteLine("Eres menor de edad");
    Console.ResetColor();
}
