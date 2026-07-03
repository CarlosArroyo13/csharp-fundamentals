using System;
using System.Collections.Generic;
using System.Linq;

public class LinqTake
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

        var resultado =
            numeros.Take(3); // Metodo que toma la cantidad de los primeros valores indicados en el parametro

        foreach (var numero in resultado)
        {
            Console.WriteLine(numero);
        }
    }
}
