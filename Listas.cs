// List <T>, a diferencia de los array que son fijos,
// en C# las list son dinamicas, parecidad a las que
// utilizamos en Python, Ruby y JS

public class Listas
{
  public static void EstructuraList()
  {
    List<string> nombres = new List<string>();

    nombres.Add("Carlos");
    nombres.Add("Maryfer");
    nombres.Add("Luis");

    foreach (string nombre in nombres)
    {
      Console.WriteLine(nombre);
    }
  }

  public static void ListaCount()
  {
    /*
    En List<T> se utiliza la propiedad de Count,
    mientras que en Arrays se usa Length. Esto es
    lo que realmente se usa en .NET
    */

    List<string> nombres = new List<string>();

    nombres.Add("Carlos");
    nombres.Add("Rogelio");
    nombres.Add("Berenice");
    nombres.Add("Alejandra");

    Console.WriteLine(nombres.Count); // 4
  }
  public static void ListaIndixes()
  {
    List<string> nombres = new List<string>();

    nombres.Add("Carlos");
    nombres.Add("Rogelio");
    nombres.Add("Berenice");
    nombres.Add("Alejandra");

    Console.WriteLine(nombres[0]);
    Console.WriteLine(nombres[3]);
  }
  public static void ListaRemove()
  {
    List<string> nombres = new List<string>();

    nombres.Add("Carlos");
    nombres.Add("Rogelio");
    nombres.Add("Berenice");
    nombres.Add("Alejandra");

    nombres.Remove("Berenice"); // si se imprime retorna un bool, True es que pudo eliminarse, si no existe el elemento retora false

    foreach (string nombre in nombres)
    {
      Console.WriteLine(nombre);
    }
  }
  public static void ListaAdd()
  {
    List<string> nombres = new List<string>();

    nombres.Add("Carlos");
    nombres.Add("Rogelio");
    nombres.Add("Berenice");
    nombres.Add("Alejandra");

    nombres.Add("Maryfer"); // Add, siempre agrega elemento en la ultima posición

    foreach (string nombre in nombres)
    {
      Console.WriteLine(nombre);
    }
  }

  public static void ListaInsert()
  {
    List<string> nombres = new List<string>();

    nombres.Add("Carlos");
    nombres.Add("Rogelio");
    nombres.Add("Berenice");
    nombres.Add("Alejandra");
    nombres.Add("Maryfer");

    nombres.Insert(1, "Ana"); // añade Ana en la posicion 1

    foreach (string nombre in nombres)
    {
      Console.WriteLine(nombre);
    }
  }
  public static void ListaRemoveAt()
  {
    List<string> nombres = new List<string>();

    nombres.Add("Carlos");
    nombres.Add("Rogelio");
    nombres.Add("Berenice");
    nombres.Add("Alejandra");
    nombres.Add("Maryfer");

    nombres.RemoveAt(1); // Elimina el elemento en la posición indicada

    foreach (string nombre in nombres)
    {
      Console.WriteLine(nombre);
    }
  }
  public static void ListaContains()
  {
    List<string> nombres = new List<string>();

    nombres.Add("Carlos");
    nombres.Add("Rogelio");
    nombres.Add("Berenice");
    nombres.Add("Alejandra");
    nombres.Add("Maryfer");

    Console.WriteLine(nombres.Contains("Maryfer")); // true

    bool existe = nombres.Contains("Maryfer");
    Console.WriteLine(existe);

  }
  public static void ListaFind()
  {
    List<string> nombres = new List<string>();

    nombres.Add("Carlos");
    nombres.Add("Rogelio");
    nombres.Add("Berenice");
    nombres.Add("Alejandra");
    nombres.Add("Maryfer");

    /*
    En las siguientes operaciones se encuentra un Nullability,
    el cual en C# moderno en donde si declaramos una variable tipo string
    pero al no encontrar el valor puede retornar null, esto puede
    ocasionar bugs y para evitar ese warning entonces usamos "?", donde
    advertimos que esta variable puede ser null
    */
    //string encontrado = nombres.Find(nombre => nombre.StartsWith("R"));
    //Console.WriteLine(encontrado);

    string? encontrado2 = nombres.Find(nombre => nombre.StartsWith("R"));
    Console.WriteLine(encontrado2);
  }
  public static void ListaExist()
  {
    List<string> nombres = new List<string>();

    nombres.Add("Carlos");
    nombres.Add("Rogelio");
    nombres.Add("Berenice");
    nombres.Add("Alejandra");
    nombres.Add("Maryfer");

    /*
    A diferencia de Contains, Exist es mas flexible donde podemos
    emplear logica mas compleja, dinamica o condicional usando lambda.
    */
    /*
    Como podras notar tenemos un warning en la linea 174, esto debido a
    que C# reconoce cuando usas un dato string o char por medio de
    comillas, entonces, OJO: para datos string usa dobles comillas "" y
    para datos char usa comillas simples ''.
    */
    bool existe = nombres.Exists(nombre => nombre.Contains('y'));
    bool existe2 = nombres.Exists(nombre => nombre.StartsWith("A"));
    bool existe3 = nombres.Exists(nombre => nombre.Length > 5);
    bool existe4 = nombres.Exists(nombre => nombre.EndsWith('o'));


    Console.WriteLine(existe);
    Console.WriteLine(existe2);
    Console.WriteLine(existe3);
    Console.WriteLine(existe4);
  }
  public static void ListaClear()
  {
    List<string> nombres = new List<string>();

    nombres.Add("Carlos");
    nombres.Add("Rogelio");
    nombres.Add("Berenice");
    nombres.Add("Alejandra");
    nombres.Add("Maryfer");

    nombres.Clear();
    Console.WriteLine(nombres.Count); // 0
  }
  public static void ListaInicializando()
  {
    List<string> nombres = new List<string>();

    nombres.Add("Carlos");
    nombres.Add("Rogelio");
    nombres.Add("Berenice");
    nombres.Add("Alejandra");
    nombres.Add("Maryfer");

    List<string> autos = new List<string>
    {
      "Toyota",
      "Mercedes",
      "Camaro"
    };

    foreach (string nombre in nombres)
    {
      Console.WriteLine(nombre);
    }

    foreach (string auto in autos)
    {
      Console.WriteLine(auto);
    }

  }
  public static void ListaConFor()
  {
    List<string> autos = new List<string>
    {
      "Toyota",
      "Mercedes",
      "Camaro"
    };

    // En List usamos Count no Length, recuerdalo.

    for (int i = 0; i < autos.Count; i++)
    {
      Console.WriteLine(autos[i]);
    }
  }
  public static void ListaConEnteros()
  {
    List<int> numeros = new List<int>
    {
        10,
        20,
        30
    };

    foreach (int numero in numeros)
    {
        Console.WriteLine(numero);
    }
  }
  public static void ListaSort()
  {
    List<int> numeros = new List<int>
    {
        50,
        10,
        30,
        20
    };

    numeros.Sort();

    foreach (int numero in numeros)
    {
        Console.WriteLine(numero);
    }
  }
  public static void ListaReverse()
  {
    List<int> numeros = new List<int>
    {
        50,
        10,
        30,
        20
    };

    numeros.Reverse();

    foreach (int numero in numeros)
    {
        Console.WriteLine(numero);
    }
  }

  public static void ListasIndexOf()
  {
    List<string> nombres = new List<string>
    {
        "Carlos",
        "Ana",
        "Luis",
        "Pedro"
    };

    int indice = nombres.IndexOf("Luis");

    Console.WriteLine(indice); // 2, si no encuentra el elemento usa -1
  }

  public static void ListasFindAll()
  {
    List<string> nombres = new List<string>
    {
        "Carlos",
        "Ana",
        "Luis",
        "Pedro"
    };

    // Siempre regresa un List<string>
    List<string> encontrados = nombres.FindAll(
        nombre => nombre.Contains('a')
    );

    foreach (string nombre in encontrados)
    {
        Console.WriteLine(nombre); // Carlos
        // Ana
    }
  }
  public static void ListaRemoveAll()
  {
    List<string> nombres = new List<string>
    {
        "Carlos",
        "Ana",
        "Luis",
        "Pedro"
    };

    /*
    Muy importante. FindAll crea nueva lista, mientras
    RemoveAll modifica lista original.
    */

    nombres.RemoveAll(nombre => nombre.Contains('a'));

    foreach (string nombre in nombres)
    {
        Console.WriteLine(nombre); // Luis, Pedro
    }
  }
  public static void ListaAddRange()
  {
    List<string> nombres = new List<string>
    {
        "Carlos",
        "Ana",
        "Luis",
        "Pedro"
    };

    nombres.AddRange(new List<string>
    {
        "Maria",
        "Jorge",
        "Fernanda"
    });

    foreach (string nombre in nombres)
    {
        Console.WriteLine(nombre);
    }
  }
  public static void ListaRemoveRange()
  {
    List<string> nombres = new List<string>
    {
        "Carlos",
        "Ana",
        "Luis",
        "Pedro"
    };

    nombres.RemoveRange(1, 2); // inicio, cantidad

    foreach (string nombre in nombres)
    {
        Console.WriteLine(nombre); // Carlos, Pedro
    }
  }
  public static void ListaToArray()
  {
    List<string> nombres = new List<string>
    {
        "Carlos",
        "Ana",
        "Luis",
        "Pedro"
    };

    /*
    Este es un metodo importante porque hay APIS que no aceptan listas y
    si arrays.
    */

    string[] arreglo = nombres.ToArray(); // Convierte List<T> --> array
    Console.WriteLine(arreglo.GetType()); // System.String[]

    foreach (string nombre in arreglo)
    {
        Console.WriteLine(nombre);
    }
  }
}
