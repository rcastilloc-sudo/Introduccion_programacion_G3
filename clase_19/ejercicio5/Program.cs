using System;

class Program
{
    static void Main()
    {
        int clientes;
        int totalProductos = 0;
        double totalFacturado = 0;
        string productoMayor = "";
        double mayorPrecio = 0;

        Console.Write("Ingrese la cantidad de clientes: ");
        clientes = int.Parse(Console.ReadLine());

        for (int i = 1; i <= clientes; i++)
        {
            Console.WriteLine("\nCLIENTE " + i);

            double subtotal = 0;

            Console.Write("¿Cuántos productos compró?: ");
            int cantidadProductos = int.Parse(Console.ReadLine());

            for (int j = 1; j <= cantidadProductos; j++)
            {
                Console.Write("Nombre del producto: ");
                string nombre = Console.ReadLine();

                Console.Write("Precio: ");
                double precio = double.Parse(Console.ReadLine());

                Console.Write("Cantidad: ");
                int cantidad = int.Parse(Console.ReadLine());

                double totalProducto = precio * cantidad;
                subtotal += totalProducto;

                totalProductos++;

                if (precio > mayorPrecio)
                {
                    mayorPrecio = precio;
                    productoMayor = nombre;
                }
            }

            double descuento = 0;

            if (subtotal > 3000)
            {
                descuento = subtotal * 0.10;
            }
            else if (subtotal > 1000)
            {
                descuento = subtotal * 0.05;
            }

            double totalPagar = subtotal - descuento;

            totalFacturado += totalPagar;

            Console.WriteLine("Subtotal: C$" + subtotal);
            Console.WriteLine("Descuento: C$" + descuento);
            Console.WriteLine("Total a pagar: C$" + totalPagar);
        }

        double promedioCompra = totalFacturado / clientes;

        Console.WriteLine("\nRESULTADOS FINALES");
        Console.WriteLine("Total facturado: C$" + totalFacturado);
        Console.WriteLine("Clientes atendidos: " + clientes);
        Console.WriteLine("Productos procesados: " + totalProductos);
        Console.WriteLine("Producto con mayor precio: " + productoMayor);
        Console.WriteLine("Mayor precio registrado: C$" + mayorPrecio);
        Console.WriteLine("Promedio de compra por cliente: C$" + promedioCompra);
    }
}
