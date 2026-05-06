using System.Threading;

String[] textos = {"|", "/", "-", "\\"};
for (int i = 0; i < 100; i++)
{
    Console.ForegroundColor=ConsoleColor.DarkGreen;
    Console.Write("\r Cargando " + textos[i%4]);
    Thread.Sleep(200);
}
Console.ResetColor();
Console.Clear();
Console.WriteLine("======================");
Console.WriteLine("Operadores aritmeticos");
Console.WriteLine("======================");
int num1= 40, num2= 23;
Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
Console.WriteLine($"{(double)num1} / {(double)num2} = {Math.Round((double)num1 / (double)num2)}");

double resultado = 0;

resultado = num1 + num2 + 5;

Console.WriteLine($"{resultado}");

resultado = num1 + num2 - 5;

Console.WriteLine($"{resultado}");

resultado = 4 + 2 * 5;

Console.WriteLine($"{resultado}");

resultado = 4 + 2 / 5;

Console.WriteLine($"{resultado}");

resultado = 5 + 2 - 1 * 3.0 / 4.0;

Console.WriteLine($"{resultado}");

float nota;
nota = (100 + 95 + 92.0f) / 3.0f;
Console.WriteLine(Math.Round(nota, 2));

float result = (100 + 2) * (3/2) - 5;
Console.WriteLine(Math.Round(result, 2));

Console.WriteLine(Math.Pow(4, 3));
Console.WriteLine(Math.Pow(2, 8));

