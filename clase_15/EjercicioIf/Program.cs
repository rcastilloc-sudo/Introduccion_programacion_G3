//Leer un numero del 1 al 12 y decir a que mes corresponde
Console.Clear();
int numero;
string mes="";

Console.Write("Dime un numero del 1 al 12: ");
try
{
    numero = int.Parse(Console.ReadLine()!);
    if (numero >= 1 && numero <= 12)
    {
        if(numero == 1) mes = "Enero";
        else if(numero == 2) mes = "febrero";
        else if(numero == 3) mes = "marzo";
        else if(numero == 4) mes = "abril";
        else if(numero == 5) mes = "mayo";
        else if(numero == 6) mes = "junio";
        else if(numero == 7) mes = "julio";
        else if(numero == 8) mes = "agosto";
        else if(numero == 9) mes = "septiembre";
        else if(numero == 10) mes = "octubre";
        else if(numero == 11) mes = "noviembre";
        else if(numero == 12) mes = "diciembre";
    }
    else
    {
        Console.WriteLine("El numero debe estar entre 1 y 12 inclusive.");
    }
    Console.WriteLine($"El mes es {mes}");
}catch(Exception ex)
{
    Console.WriteLine("Error, valor invalido");
}
