int suma = 0, contError =0;
doueble promedio;

for(int i = 0; i < notas.Length; i++)
{
    if (contError >= 3)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Te hace falta materia gris. Respira y oxigena tu cerebro. Vuelve a intentarlo más tarde.");
        Console.ResetColor();
    }
    try
    {
        Console.WriteLine($"Ingrese la nota del estudiante {i + 1}:");
        int nota = int.Parse(Console.ReadLine());

        if (nota < 0 || nota > 100)
        {
            throw new ArgumentOutOfRangeException("La nota debe estar entre 0 y 100.");
        }

        notas[i] = nota;
        suma += nota;
    }
    catch (FormatException)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Error: Ingresa un número válido.");
        Console.ResetColor();
        contError++;
        i--; // Reintentar la misma posición
    }
}

foreach(int nota in notas)
{
    suma += nota;
}

promedio = (double)suma / notas.Length;

Console.WriteLine($"Promedio: {promedio}");