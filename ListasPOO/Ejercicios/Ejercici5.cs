using System;
using System.Collections.Generic;

namespace Ejercicios
{
    public class Ejercicio5
    {
        public void Ejecutar()
        {
            List<int> numeros = new();

            for (int i = 1; i <= 10; i++)
                numeros.Add(i);

            numeros.Reverse();

            Console.WriteLine("NÚMEROS EN ORDEN INVERSO:");
            Console.WriteLine(string.Join(", ", numeros));
            Console.WriteLine();
        }
    }
}
