Console.Clear();
Console.ForegroundColor = ConsoleColor.DarkBlue;
Console.WriteLine("-----------------------------");
Console.WriteLine("Carreras disponibles:");
Console.WriteLine("1. Ingeniería de Sistemas");
Console.WriteLine("2. Administración de empresas");
Console.WriteLine("3. Medicina");
Console.WriteLine("-----------------------------");
Console.ResetColor();

Console.ForegroundColor = ConsoleColor.DarkGreen;
Console.Write("Ingrese el nombre de la carrera: ");
string carrera = Console.ReadLine().ToLower();
Console.ResetColor();

string resultado;
Console.ForegroundColor = ConsoleColor.DarkYellow;
switch (carrera)
{
    case "ingeniería de sistemas":
    case "ingenieria de sistemas":
        resultado = "Beca asignada: 100%";
        break;

    case "administración de empresas":
    case "administracion de empresas":
        resultado = "Beca asignada: 50%";
        break;

    case "medicina":
        resultado = "Beca asignada: 80%";
        break;

    default:
        resultado = "Carrera no válida";
        break;
}

Console.WriteLine(resultado);
Console.ResetColor();
