Console.Clear();
Console.Write("Dime tu nota: ");
int nota = int.Parse(Console.ReadLine());

if (nota >= 60)
{
    Console.WriteLine("Aprobado");
}
else
{
    Console.WriteLine("Desaprobado");
}