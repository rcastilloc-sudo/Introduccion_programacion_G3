//Leer un numero del 1 al 7 y decir que dia es

Console.Clear();
int numero = 0;
string dia= "";
Console.Write("Dime un numero del 1 al 7: ");
try
{
numero = int.Parse(Console.ReadLine()!);
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

switch (numero)
{
    case 1:
    dia = "Domingo";
    break;

    case 2:
    dia = "Lunes";
    break;

    case 3:
    dia = "Martes";
    break;

     case 4:
    dia = "Miercoles";
    break;

     case 5:
    dia = "Jueves";
    break;

     case 6:
    dia = "Viernes";
    break;

     case 7:
    dia = "sabado";
    break;
    default:
    Console.WriteLine("Escriba un numero entre 1 y 7: ");
    break;
}
if (numero != 0) Console.WriteLine($"El dia seleccionado es {dia}.");