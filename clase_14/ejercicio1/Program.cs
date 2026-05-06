Console.Clear();
Console.Write("Dime un numero: ");
int num = int.Parse(Console.ReadLine());

if (num >= 0)
{
    Console.WriteLine("Es positivo");
}
else
{
    Console.WriteLine("Es negativo");
}