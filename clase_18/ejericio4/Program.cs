int contador = 0;
double total = 0;

for(int i = 1; i <= 3; i++)
{
    Console.WriteLine("Precio: ");
    double precio = double.Parse(Console.ReadLine());
    contador++;
    total += precio;
}

if (total > 1000)
{
    total = total-(total*0.05);
}
Console.WriteLine("Productos: "+ contador);
Console.WriteLine("Total: "+ total);