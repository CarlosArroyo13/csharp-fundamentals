using System;
using System.Collections.Generic;

public class DictionaryContainsKey
{
    public static void Ejecutar()
    {
        Dictionary<int, string> empleados =
            new();

        empleados.Add(
            13185,
            "Carlos"
        );

        bool existe =
            empleados.ContainsKey(
                13185
            );

        Console.WriteLine(
            existe
        );
    }
}
