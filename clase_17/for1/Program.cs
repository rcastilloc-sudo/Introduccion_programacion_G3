Console.Clear();
int clases, nota, suma=0, promedio=0;
Console.WriteLine("Ingresa la cantidad de clases");
clases = int.Parse(Console.ReadLine()!);

for(int i = 1; i <=clases; i++)
{
    Console.WriteLine($"Nota #{i}: ");
    nota = int.Parse(Console.ReadLine()!);
    suma += nota;
}

promedio = suma / clases;

Console.WriteLine($"El promedio es {promedio}");