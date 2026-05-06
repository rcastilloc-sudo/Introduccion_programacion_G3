Console.Clear();
string suma, resta, multiplicacion, division;
Console.WriteLine("-----------------");
Console.WriteLine("1. Suma");
Console.WriteLine("2. Resta");
Console.WriteLine("3. Multiplicacion");
Console.WriteLine("4. Division");
Console.WriteLine("-----------------");

Console.Write("Elige un numero del 1 al 4: ");
switch (suma, resta, multiplicacion, division)
{
    case 1:
    suma = "Suma";
    break;

    case 2:
    resta = "Resta";
    break;

    case 3:
    multiplicacion = "Multiplicacion";
    break;

     case 4:
    division = "Division";
    break;

    default:
    Console.WriteLine("Escriba un numero entre 1 y 4: ");
    break;
}