using System;
using System.Collections.Generic;
using System.Linq;

public class LinqFirst
{
    public static void Ejecutar()
    {
        List<string> nombres =
        [
            "Carlos",
            "Ana",
            "Luis"
        ];

        string nombre =
            nombres.First(); // Este metodo obtiene el primer elemento
        string? nombre2 =
            nombres.FirstOrDefault(); // Si la lista esta vacía, regresa null en vez de excepción

        Console.WriteLine(nombre); // Carlos
        Console.WriteLine(nombre2); // Carlos, en caso de ser lista vacia null
    }

    public static void Ejecutar2()
    {
      List<int> lista = [];

      int? vacia = lista.FirstOrDefault();

      Console.WriteLine(vacia); // Resultado null por defecto (0, null, false)
    }
}
