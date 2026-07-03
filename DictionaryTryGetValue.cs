using System;
using System.Collections.Generic;

public class DictionaryTryGetValue
{
    public static void Ejecutar()
    {
        Dictionary<int, string> empleados =
            new();

        empleados.Add(
            13185,
            "Carlos"
        );

        bool encontrado =
            empleados.TryGetValue(
                13185,
                out string? nombre
            ); // el metodo devuelve un dato adicional gracias a out, primero verifica si existe y despues regresa el dato out

        Console.WriteLine(
            encontrado
        );

        Console.WriteLine(
            nombre
        );
    }
}
