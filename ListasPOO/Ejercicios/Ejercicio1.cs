using System;
using System.Collections.Generic;

namespace Ejercicios
{
    public class Ejercicio1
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

            Console.WriteLine("ASIGNATURAS:");
            foreach (var a in asignaturas)
            {
                Console.WriteLine(a);
            }
            Console.WriteLine();
        }
    }
}
