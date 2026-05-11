const int Estudiantes = 8;
double[] notas = new double[Estudiantes];

Console.WriteLine("Registro de calificaciones finales de los estudiantes\n");

for (int i = 0; i < Estudiantes; i++)
{
    while (true)
    {
        Console.Write($"Ingrese la nota del estudiante {i + 1}: ");
        string? entrada = Console.ReadLine();

        if (double.TryParse(entrada, out double valor) && valor >= 0 && valor <= 10)
        {
            notas[i] = valor;
            break;
        }

        Console.WriteLine("Valor inválido. Ingrese una nota numérica entre 0 y 10.");
    }
}

Console.WriteLine("\nNotas aprobadas:");
int reprobados = 0;
double suma = 0;

foreach (double nota in notas)
{
    suma += nota;
    if (nota >= 6)
    {
        Console.WriteLine($"{nota:F1}");
    }
    else
    {
        reprobados++;
    }
}

double promedio = suma / Estudiantes;

Console.WriteLine($"\nCantidad de estudiantes reprobados: {reprobados}");
Console.WriteLine($"Promedio general del grupo: {promedio:F2}");

