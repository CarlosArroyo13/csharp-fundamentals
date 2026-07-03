using System;
using System.Collections.Generic;
using System.Linq;

public class LinqMax
{
    public static void Ejecutar()
    {
        List<int> numeros =
        [
            10,
            20,
            30
        ];

        int maximo =
            numeros.Max(); // Regresa el numero maximo

        Console.WriteLine(maximo);
    }
}
