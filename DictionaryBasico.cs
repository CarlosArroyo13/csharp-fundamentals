using System;
using System.Collections.Generic;

public class DictionaryBasico
{
    public static void Ejecutar()
    {
        Dictionary<int, string> empleados =
            new Dictionary<int, string>();

        empleados.Add(
            13185,
            "Carlos"
        );

        empleados.Add(
            13186,
            "Ana"
        );

        empleados.Add(
            13187,
            "Luis"
        );

        Console.WriteLine(
            empleados[13185]
        );
    }
}
