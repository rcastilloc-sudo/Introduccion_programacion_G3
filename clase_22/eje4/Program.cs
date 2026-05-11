int[] ventasPorCategoria = new int[5];
for (int i = 0; i < ventasPorCategoria.Length; i++)
{
    Console.Write($"Ingrese la cantidad de libros vendidos en la categoría {i + 1}: ");
    if (!int.TryParse(Console.ReadLine(), out ventasPorCategoria[i]))
    {
        Console.WriteLine("Entrada inválida. Se asigna 0 a esta categoría.");
        ventasPorCategoria[i] = 0;
    }
}

int totalLibrosVendidos = ventasPorCategoria.Sum();
int categoriaMasVentas = Array.IndexOf(ventasPorCategoria, ventasPorCategoria.Max()) + 1;
double promedioVentas = ventasPorCategoria.Average();

Console.WriteLine($"\nTotal de libros vendidos: {totalLibrosVendidos}");
Console.WriteLine($"La categoría con más ventas es la {categoriaMasVentas} con {ventasPorCategoria.Max()} libros.");
Console.WriteLine($"Promedio de ventas por categoría: {promedioVentas:F2}");
