int tablas;
Console.WriteLine("Dime la tabla de multiplicacion que quieres saber (1/12): ");
tablas = int.Parse(Console.ReadLine());
int j = 1;

for (int i = 1; i<= 12; i++)
{
    Console.WriteLine($"{tablas} X {j} = {tablas*j}");
    j++;
}