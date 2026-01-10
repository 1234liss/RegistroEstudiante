using System;
using System.Collections.Generic;

namespace Ejercicios
{
    public class Ejercicio10
    {
        public void Ejecutar()
        {
            List<int> precios = new() { 50, 75, 46, 22, 80, 65, 8 };

            int menor = precios[0];
            int mayor = precios[0];

            foreach (var p in precios)
            {
                if (p < menor) menor = p;
                if (p > mayor) mayor = p;
            }

            Console.WriteLine("LISTA DE PRECIOS:");
            Console.WriteLine(string.Join(", ", precios));
            Console.WriteLine($"Precio menor: {menor}");
            Console.WriteLine($"Precio mayor: {mayor}");
            Console.WriteLine();
        }
    }
}
