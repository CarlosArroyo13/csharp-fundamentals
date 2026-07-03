using System;
using System.Collections.Generic;
using System.Linq;

public class LinqSingle
{
    public static void Ejecutar()
    {
        List<int> numeros =
        [
            10,
            20,
            30
        ];

        int numero =
            numeros.Single(
                n => n == 20
            ); // Este metodo regresa valor si existe dato unico, pero si es dato duplicado o no existe lanza excepción

        Console.WriteLine(numero);
    }
}
