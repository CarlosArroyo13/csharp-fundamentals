using System;
using System.Collections.Generic;
using System.Linq;

public class LinqAny
{
    public static void Ejecutar()
    {
        List<int> numeros =
        [
            10,
            20,
            30
        ];

        bool existe =
            numeros.Any(
                n => n > 25
            ); // Metodo booleano, regresa si alguno cumple la condición

        Console.WriteLine(existe); //True
    }
}
