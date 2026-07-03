using System;
using System.Collections.Generic;

public class HashSetBasico
{
    public static void Ejecutar()
    {
        HashSet<string> nombres =
            new();

        nombres.Add("Carlos");

        nombres.Add("Ana");

        nombres.Add("Carlos");

        foreach (string nombre in nombres)
        {
            Console.WriteLine(
                nombre
            );
        }
    }
}
