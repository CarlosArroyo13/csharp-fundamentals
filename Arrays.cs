public class Arrays
{
  public static void EstructuraArray()
  {
    string[] nombre = {"Carlos", "Maryfer", "Rogelio"};

    Console.WriteLine(nombre[0]);
    Console.WriteLine(nombre[1]);
    Console.WriteLine(nombre[2]);

    Console.WriteLine(nombre.Length); //Propiedad para contar total de elementos
  }

  public static void ArrayANDFor()
  {
    string[] nombre = {"Carlos", "Maryfer", "Rogelio"};

    for (int i = 0; i < nombre.Length; i++)
    {
        Console.WriteLine(nombre[i]);
    }
  }
  public static void ArrayANDForEach()
  {
    string[] nombres = {"Carlos", "Maryfer", "Rogelio"};

    foreach (string nombre in nombres)
    {
      Console.WriteLine(nombre);
    }
  }
  public static void ArrayModificarElementos()
  {
    string[] nombres = {"Carlos", "Maryfer", "Rogelio"};
    nombres[2] = "Berenice"; // Los arrays si son inmutables a diferencia de strings

    foreach (string nombre in nombres)
    {
      Console.WriteLine(nombre);
    }
  }
  public static void ArraysVacios()
  {
    int[] numeros = new int[5]; // Asi de crea un array, donde 5 es el total de caracteres {0,1,2,3,4}

    Console.WriteLine(numeros[0]);
    Console.WriteLine(numeros.Length);

    /*
    En caso de no poner valores para generar un nuevo array,
    C# por defecto coloca los siguientes valores:
    bool: false,
    int: 0,
    string: null
    */

    numeros[0] = 10;
    numeros[1] = 20;
    numeros[2] = 30;

    foreach (int numero in numeros)
    {
        Console.WriteLine(numero);
    }
  }

  public static void ArraysMultidimensionales()
  {
    // Matriz Bidimensional: Fila, Columna
    int[,] matriz =
    {
        { 1, 2 },
        { 3, 4 }
    };

    Console.WriteLine(matriz[0,0]); // 1
    Console.WriteLine(matriz[1,1]); // 4
    Console.WriteLine(matriz[1,0]); // 3

    // Matriz tridimensional: Capa, Fila, Columna
    int[,,] cubo =
    {
        {
            {1, 2},
            {3, 4}
        },
        {
            {5, 6},
            {7, 8}
        }
    };
    Console.WriteLine(cubo[0,0,0]); // 0
    Console.WriteLine(cubo[1,1,1]); // 8
    Console.WriteLine(cubo[1,1,0]); // 7
  }

  public static void ArrayReverse()
  {
    int[] numeros = { 1, 2, 3, 4 };

    Array.Reverse(numeros); // Los array son mutables, por eso desde aqui, el array ya cambio.

    foreach (int numero in numeros)
    {
        Console.WriteLine(numero); // 4,3,2,1
    }
  }
  public static void ArraySort()
  {
    int[] numeros = { 5, 2, 9, 1 };

    Array.Sort(numeros); // Los array son mutables, por eso desde aqui, el array ya cambio.

    foreach (int numero in numeros)
    {
        Console.WriteLine(numero); // 1,2,5,9
    }
  }
  public static void ArrayIndexOf()
  {
    string[] nombres = { "Carlos", "Ana", "Luis" };

    int indice = Array.IndexOf(nombres, "Ana");

    Console.WriteLine(indice); // 1
    Console.WriteLine(Array.IndexOf(nombres, "Pedro")); // -1, en caso de no encontrar valor regresa -1
  }
  public static void ArrayExists()
  {
    int[] numeros = { 1, 2, 3, 4 };

    /*
    Lo siguiente, una lambda expression: numero => numero == 3, muy usado en c#
    */
    bool existe = Array.Exists(numeros, numero => numero == 3);

    Console.WriteLine(existe); // True
    Console.WriteLine(Array.Exists(numeros, numero => numero > 100)); // False
  }
  public static void ArrayFind()
  {
    int[] numeros = { 1, 2, 3, 4 };

    /*
    El metodo find solo regresa el primer elemento que regresa la condición.
    */
    int encontrado = Array.Find(numeros, numero => numero > 2);

    Console.WriteLine(encontrado); // 3
  }
  public static void ArrayResize()
  {
    int[] numeros = { 1, 2, 3 };

    /*
    ref, significa pasar la referencia original.
    IMPORTANTE: Los arrays en C# no son dinamicos como los de
    otros lenguajes, este tipo de arrays nacen con un tamaño
    y ya no pueden volver ser modificacos a menos que utilicemos lo siguiente
    otros lenguajes pueden usar push pero en C# esto no
    existe.
    */
    Array.Resize(ref numeros, 5);

    foreach (int numero in numeros)
    {
        Console.WriteLine(numero);
        // 1
        // 2
        // 3
        // 0
        // 0
    }
  }
  public static void ArrayCopy()
  {
    int[] origen = { 1, 2, 3 };
    int[] destino = new int[3]; // [3]Tamaño del array destino 000
    int[] destino2 = new int[10];

    /*
    Copy creq array independiente, nuevo, es decir no es una misma
    referencia por lo cual si modificas destino, origen sera el original sin presentar
    cambios.
    */
    Array.Copy(origen, destino, 3); // 3, cantidad a copiar del array origen
    Array.Copy(origen, destino2, 2);

    foreach (int numero in destino)
    {
        Console.WriteLine(numero);
        // 1
        // 2
        // 3
    }

    foreach (int numero in destino2)
    {
      Console.WriteLine(numero);
      // 1
      // 2
      // 0
      // 0
      // 0
      // 0
      // 0
      // 0
      // 0
      // 0
    }
  }

  public static void ArrayClear()
  {
    int[] numeros = {1,2,3,4};

    // Clear no elimina posiciones solo reinicia valores por default:
    // int: 0
    // bool: false
    // string: null
    Array.Clear(numeros, 1, 2); // Array, Indice inicial, Cantidad Elementos

    foreach (int numero in numeros)
    {
      Console.WriteLine(numero);
      // 1
      // 0
      // 0
      // 4
    }
  }
}
