using System;
using System.Collections.Generic;

namespace Ejercicios
{
    public class Ejercicio2
    {
        public void Ejecutar()
        {
            List<string> asignaturas = new()
            {
                "Matemáticas",
                "Física",
                "Química",
                "Historia",
                "Lengua"
            };

            Console.WriteLine("YO ESTUDIO:");
            foreach (var a in asignaturas)
            {
                Console.WriteLine($"Yo estudio {a}");
            }
            Console.WriteLine();
        }
    }
}
