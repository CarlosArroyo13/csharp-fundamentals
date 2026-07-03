using System;
using System.Collections.Generic;
using System.Linq;

public class LinqSelectMany
{
    public static void Ejecutar()
    {
        List<List<string>> grupos =
        [
            new List<string>
            {
                "Carlos",
                "Ana"
            },

            new List<string>
            {
                "Luis",
                "Pedro"
            }
        ];

        var resultado =
            grupos.SelectMany(
                grupo => grupo
            ); // Este metodo une colecciones, un arreglo de arreglos se aplana

        foreach (var nombre in resultado)
        {
            Console.WriteLine(nombre);
        }
    }
}
