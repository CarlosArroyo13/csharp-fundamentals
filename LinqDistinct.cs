using System;
using System.Collections.Generic;
using System.Linq;

public class LinqDistinct
{
    public static void Ejecutar()
    {
        List<int> numeros =
        [
            10,
            20,
            20,
            30,
            30,
            30
        ];

        var resultado =
            numeros.Distinct(); // Metodo que elimina duplicados, regresa valores unicos

        foreach (var numero in resultado)
        {
            Console.WriteLine(numero);
        }
    }
}
