int sumaVentas = 0;

for(int i = 1; i <= 4; i++)
{
    int venta = int.Parse(Console.ReadLine());

    sumaVentas += venta;
}
Console.WriteLine("Total ventas: "+ sumaVentas);