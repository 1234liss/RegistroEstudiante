using System;
using System.Collections.Generic;

namespace Ejercicios
{
    public class Ejercicio11
    {
        public void Ejecutar()
        {
            List<int> v1 = new() { 1, 2, 3 };
            List<int> v2 = new() { -1, 0, 2 };

            int producto = 0;
            for (int i = 0; i < v1.Count; i++)
                producto += v1[i] * v2[i];

            Console.WriteLine("VECTOR 1: " + string.Join(", ", v1));
            Console.WriteLine("VECTOR 2: " + string.Join(", ", v2));
            Console.WriteLine("Producto escalar: " + producto);
            Console.WriteLine();
        }
    }
}
