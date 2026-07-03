using System;
using System.Collections.Generic;
using System.Linq;

public class LinqAggregateAvanzado
{
    public static void Ejecutar()
    {
        List<string> nombres =
        [
            "Carlos",
            "Ana",
            "Luis",
            "Pedro"
        ];

        string resultado =
            nombres.Aggregate(
                (acumulador, nombre)
                    => acumulador + ", " + nombre
            );

        Console.WriteLine(resultado);
    }
}
