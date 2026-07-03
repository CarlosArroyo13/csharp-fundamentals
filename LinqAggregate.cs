using System;
using System.Collections.Generic;
using System.Linq;

public class LinqAggregate
{
    public static void Ejecutar()
    {
        List<int> numeros =
        [
            1,
            2,
            3,
            4
        ];

        int resultado =
            numeros.Aggregate(
                (acumulador, numero)
                    => acumulador + numero
            ); // Este es el equivalente a reduce

        Console.WriteLine(
            resultado
        );
    }
}
