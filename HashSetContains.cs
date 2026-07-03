using System;
using System.Collections.Generic;

public class HashSetContains
{
    public static void Ejecutar()
    {
        HashSet<string> nombres =
            new();

        nombres.Add("Carlos");

        bool existe =
            nombres.Contains(
                "Carlos"
            ); // Regresa bool para validar la existencia del elemento

        Console.WriteLine(
            existe
        );
    }
}
