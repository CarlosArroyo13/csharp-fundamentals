using System;
using System.Collections.Generic;
using System.Linq;

public class LinqAverage
{
    public static void Ejecutar()
    {
        List<int> numeros =
        [
            10,
            20,
            30
        ];

        double promedio =
            numeros.Average(); // Regresa Promedio

        Console.WriteLine(promedio);
    }
}
