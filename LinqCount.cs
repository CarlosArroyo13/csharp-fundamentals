using System;
using System.Collections.Generic;
using System.Linq;

public class LinqCount
{
    public static void Ejecutar()
    {
        List<int> numeros =
        [
            10,
            20,
            30,
            40,
            50
        ];

        int cantidad =
            numeros.Count(
                n => n > 25
            ); // Regresa el total de numeros que cumplan esa condición

        Console.WriteLine(
            cantidad
        );
    }
}
