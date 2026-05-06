int ContadorAprovados = 0;

for(int i = 1; i<=5; i++)
{
    Console.Write($"Digite la nota #{i}: ");
    int nota = int.Parse(Console.ReadLine());
    if(nota >= 70) ContadorAprovados++;
}
Console.WriteLine($"Aprobado: {ContadorAprovados}");