using System;
using System.Collections.Generic;
using System.Linq;

public class LinqSkip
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
            numeros.Skip(2); // Regresa los valores despues de n cantidad indicada

        foreach (var numero in resultado)
        {
            Console.WriteLine(numero);
        }
    }
}
