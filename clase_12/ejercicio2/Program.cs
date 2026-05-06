Console.Clear();
string nombre;
double nota1, nota2, promedio;
Console.ForegroundColor=ConsoleColor.DarkGreen;
Console.WriteLine("-------------------");
Console.WriteLine("Calculo de promedio");
Console.WriteLine("-------------------");
Console.ResetColor();

Console.Write("Nombre: ");
nombre = Console.ReadLine();

Console.Write("Nota 1: ");
nota1 = double.Parse(Console.ReadLine());

Console.Write("Nota 2: ");
nota2 = double.Parse(Console.ReadLine());

promedio = (nota1+nota2)/2;

Console.WriteLine($"Estudiante: {nombre}");
Console.WriteLine($"Promedio: {promedio}");

