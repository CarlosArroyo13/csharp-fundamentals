/*
Language Integrated Query
Permiten consultar, filtrar, transformar, ordenar y proyectar,
Mentalmente son parecidas a Select, Map, Find y any? de Ruby.
*/
// Namespaces para usar LINQ:
using System; // Aqui existen clases como Console
using System.Collections.Generic; // Aqui existe la clase de List<T>
using System.Linq; // Aqui vive LINQ

public class LINQ
{
    public static void LINQWhere()
    {
      List<string> nombres = new List<string>
      {
          "Carlos",
          "Ana",
          "Luis",
          "Maria",
          "Pedro"
      };

      // En C# var se sigue utilizando para inferir tipos, sobretodo se usa en LINQ, lo que hace es deducir el tipo de la variable al compilarse.
      var encontrados = nombres.Where(
          nombre => nombre.Contains('a')
      );

      foreach (string nombre in encontrados)
      {
          Console.WriteLine(nombre); // Carlos, Ana, Maria
      }
    }
    public static void LINQFirst()
    {
      List<string> nombres = new List<string>
      {
          "Carlos",
          "Ana",
          "Luis",
          "Maria",
          "Pedro"
      };

      // First si no encuentra coincidencias lanza excepción/error. y find en cambio regresa null
      var encontrado = nombres.First(
          nombre => nombre.StartsWith('M')
      );

      Console.WriteLine(encontrado); // Maria
    }
    public static void LINQFirstOrDefault()
    {
      List<string> nombres = new List<string>
      {
          "Carlos",
          "Ana",
          "Luis",
          "Maria",
          "Pedro"
      };

      // A diferencia de Fisrt, esta es la manera seegura para evitar que la app explote
      var encontrado = nombres.FirstOrDefault(
          nombre => nombre.StartsWith('Z')
      );

      Console.WriteLine(encontrado); // no imprime nada visible porque retorna null
    }
    public static void LINQAny()
    {
      List<string> nombres = new List<string>
      {
          "Carlos",
          "Ana",
          "Luis",
          "Maria",
          "Pedro"
      };

      bool existe = nombres.Any(
          nombre => nombre.StartsWith('A') // true
      );

      Console.WriteLine(existe);
    }
    public static void LINQSelect()
    {
      List<string> nombres = new List<string>
      {
          "Carlos",
          "Ana",
          "Luis",
          "Maria",
          "Pedro"
      };

      var mayusculas = nombres.Select(
          nombre => nombre.ToUpper()
      );

      foreach (string nombre in mayusculas)
      {
          Console.WriteLine(nombre); // Valores en mayuscula
      }
    }
    public static void LINQEncadenar()
    {
      List<string> nombres = new List<string>
      {
          "Carlos",
          "Ana",
          "Luis",
          "Maria",
          "Pedro"
      };

      var resultado = nombres
          .Where(nombre => nombre.Contains('a'))
          .Select(nombre => nombre.ToUpper());

      foreach (string nombre in resultado)
      {
          Console.WriteLine(nombre);
      }
    }
    public static void LINQOrderBy()
    {
      List<string> nombres = new List<string>
      {
          "Carlos",
          "Ana",
          "Luis",
          "Maria",
          "Pedro"
      };

      // A diferencia de sort, orderby crea nueva lista
      var ordenados = nombres.OrderBy(
          nombre => nombre
      );

      foreach (string nombre in ordenados)
      {
          Console.WriteLine(nombre); // Ordena alfabeticamente
      }
    }
    public static void LINQOrderByDescending()
    {
      List<string> nombres = new List<string>
      {
          "Carlos",
          "Ana",
          "Luis",
          "Maria",
          "Pedro"
      };

      var descendente = nombres.OrderByDescending(
          nombre => nombre
      );

      Console.WriteLine(descendente.GetType()); // System.Linq.OrderedEnumerable`2[System.String,System.String]

      foreach (string nombre in descendente)
      {
          Console.WriteLine(nombre); // ordena de manera mayor a menor
      }
    }
    public static void LINQToList()
    {
      List<string> nombres = new List<string>
      {
          "Carlos",
          "Ana",
          "Luis",
          "Maria",
          "Pedro"
      };

      // convierte el resultado LINQ a List<T>
      var filtrados = nombres
          .Where(nombre => nombre.Contains('a'))
          .ToList();

      Console.WriteLine(filtrados.GetType()); // System.Collections.Generic.List`1[System.String]
    }
    public static void LINQCount()
    {
      List<string> nombres = new List<string>
      {
          "Carlos",
          "Ana",
          "Luis",
          "Maria",
          "Pedro"
      };

      int total = nombres.Count(
          nombre => nombre.Contains('a')
      );

      Console.WriteLine(total); // 3
    }
    public static void LINQTake()
    {
      List<string> nombres = new List<string>
      {
          "Carlos",
          "Ana",
          "Luis",
          "Maria",
          "Pedro"
      };

      var primeros = nombres.Take(2);

      foreach (string nombre in primeros)
      {
          Console.WriteLine(nombre); // Carlos, Ana
      }
    }
    public static void LINQSkip()
    {
      List<string> nombres = new List<string>
      {
          "Carlos",
          "Ana",
          "Luis",
          "Maria",
          "Pedro"
      };

      var omitidos = nombres.Skip(2);

      foreach (string nombre in omitidos)
      {
          Console.WriteLine(nombre); // Luis, Maria, Pedro
      }
    }
    public static void LINQDistinct()
    {
      List<string> nombresDuplicados = new List<string>
      {
          "Carlos",
          "Ana",
          "Carlos",
          "Maria",
          "Ana"
      };

      var unicos = nombresDuplicados.Distinct();

      foreach (string nombre in unicos)
      {
          Console.WriteLine(nombre); // Carlos, Maria, Ana
      }
    }
}
