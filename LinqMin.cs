using System;
using System.Collections.Generic;
using System.Linq;

public class LinqMin
{
    public static void Ejecutar()
    {
        List<int> numeros =
        [
            10,
            20,
            30
        ];

        int minimo =
            numeros.Min(); // Regresa el valor mas pequeño

        Console.WriteLine(minimo);
    }
}
