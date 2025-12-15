using System;

class Estudiante
{
    public int Id;
    public string Nombres;
    public string Apellidos;
    public string Direccion;
    public string[] Telefonos = new string[3];
}

class Program
{
    static void Main()
    {
        // Crear el objeto estudiante
        Estudiante estudiante = new Estudiante();

        // Ingreso de datos básicos
        Console.Write("Ingrese el ID: ");
        estudiante.Id = int.Parse(Console.ReadLine());

        Console.Write("Ingrese nombres: ");
        estudiante.Nombres = Console.ReadLine();

        Console.Write("Ingrese apellidos: ");
        estudiante.Apellidos = Console.ReadLine();

        Console.Write("Ingrese dirección: ");
        estudiante.Direccion = Console.ReadLine();

        // Ingreso de teléfonos usando un array
        for (int i = 0; i < 3; i++)
        {
            Console.Write("Ingrese teléfono " + (i + 1) + ": ");
            estudiante.Telefonos[i] = Console.ReadLine();
        }

        // Mostrar los datos registrados
        Console.WriteLine("\n--- DATOS DEL ESTUDIANTE ---");
        Console.WriteLine("ID: " + estudiante.Id);
        Console.WriteLine("Nombres: " + estudiante.Nombres);
        Console.WriteLine("Apellidos: " + estudiante.Apellidos);
        Console.WriteLine("Dirección: " + estudiante.Direccion);

        Console.WriteLine("Teléfonos:");
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Teléfono " + (i + 1) + ": " + estudiante.Telefonos[i]);
        }

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();

    }
}
