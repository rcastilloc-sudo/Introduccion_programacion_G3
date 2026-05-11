// Pedir al usuario que ingrese 6 puntajes y guardar los datos en un arreglo unidimensional.
int[] puntajes = new int[6];
for (int i = 0; i < puntajes.Length; i++)
{
    Console.Write($"Ingrese el puntaje {i + 1}: ");
    if (!int.TryParse(Console.ReadLine(), out puntajes[i]))
    {
        Console.WriteLine("Entrada inválida. Se asigna 0 al puntaje.");
        puntajes[i] = 0;
    }
}

int puntajeMaximo = puntajes.Max();
Array.Sort(puntajes);
int cantidadMayores500 = puntajes.Count(p => p > 500);

Console.WriteLine($"\nEl puntaje más alto es: {puntajeMaximo}");
Console.WriteLine("Puntajes ordenados de menor a mayor:");
Console.WriteLine(string.Join(", ", puntajes));
Console.WriteLine($"Cantidad de puntajes mayores a 500: {cantidadMayores500}");
