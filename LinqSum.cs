using System;
using System.Collections.Generic;
using System.Linq;

public class LinqSum
{
    public static void Ejecutar()
    {
        List<int> numeros =
        [
            10,
            20,
            30
        ];

        int suma =
            numeros.Sum(); // Metodo para sumar

        Console.WriteLine(suma);
    }
}
