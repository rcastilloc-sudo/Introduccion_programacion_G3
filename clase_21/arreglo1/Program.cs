/* almacenar 10 edades en un arreglo, luego mostrar el promedio de edad, el maximo y el minimo */
//crear arreglo
Console.Clear();
int[] edades = new int[10];

//pedir edades al usuario
for (int i = 0; i < edades.Length; i++)
{
    try
    {
        Console.WriteLine("Digita la edad #" + (i + 1) + ":");
        edades[i] = int.Parse(Console.ReadLine());
    }
    catch
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Error: Ingresa un número válido.");
        i--; // Reintentar la misma posición
        Console.ResetColor();
    }
}