Console.Clear();
Console.Write("Dime el primer valor: ");
int num1 = int.Parse(Console.ReadLine());

Console.Write("Dime el segundo valor: ");
int num2 = int.Parse(Console.ReadLine());

if (num1 > num2)
{
    Console.WriteLine($"{num1} Es mayor a {num2}");
}
else if (num1 < num2)
{
    Console.WriteLine($"{num1} es menor a {num2}");
}
else
{
    Console.WriteLine("Los numeros son iguales");
}
