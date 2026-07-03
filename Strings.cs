using System.Net.NetworkInformation;

public class Strings
{
    public static void UpperANDLower()
    {
      string nombre = "Carlos Arroyo";

      Console.WriteLine(nombre.ToUpper());
      Console.WriteLine(nombre.ToLower());

      /*
      En C# los string son inmutables, una vez creados no pueden
      modificarse internamente, el ToUpper crea un NUEVO string.
      */
      nombre.ToUpper();
      Console.WriteLine(nombre);

      // En este caso el metodo si guarda la variable
      string name = nombre.ToUpper();
      Console.WriteLine(name);
    }

    public static void MetodoCotains()
  {
    string mensaje = "Hola Carlos";

    Console.WriteLine(mensaje.Contains("Carlos")); // True
    Console.WriteLine(mensaje.Contains("Pedro")); // False
  }

  public static void MetodoReplace()
  {
    string texto = "Hola Carlos";

    string nuevoTexto = texto.Replace("Carlos", "Pedro");

    Console.WriteLine(nuevoTexto); //Hola Pedro
    // Recordemos que en C# son inmutables, aún y asi utilices Replace
    Console.WriteLine(texto);
  }

  public static void MetodoTrim()
  {
    string variable = "  Hola Maryfer  ";

    Console.WriteLine(variable);
    Console.WriteLine(variable.Trim()); // Para quitar espacios
    Console.WriteLine(variable.TrimStart());
    Console.WriteLine(variable.TrimEnd());
  }

  public static void MetodoSplit()
  {
    string nombres = "Carlos,Ana,Luis";

    string[] resultado = nombres.Split(',');

    foreach (string nombre in resultado)
    {
        Console.WriteLine(nombre);
    }

    /*
    En C# los array no se muestran como suele hacerse en Ruby, Python o JavaScript.
    La siguiente es una forma de como podría imprimirse usando Join
    */
    Console.WriteLine(string.Join(", ", resultado));
  }
  public static void MetodoSubstring()
  {
    string texto = "Hola Mundo";

    Console.WriteLine(texto.Substring(0, 4)); // Hola
    Console.WriteLine(texto.Substring(5, 5)); // El segundo parametro en este metodo es la cantidad de caracteres que toma a partir del indice (parametro 1)
    Console.WriteLine(texto.Substring(5)); // Con un solo parametro(indice) por defecto toma hasta donde termina.
  }

  public static void MetodoLength()
  {
    /*
    Como puedes observar Length no lleva "()" debido a que no es un
    metodo si no una propiedad. Este representar un estado/información
    Algunos otros ejemplos son: Count, name, Age.
    */
    string palabra = "Hola Mundo";
    Console.WriteLine(palabra.Length);
  }

  public static void MetodosStartsWithANDEndsWith()
  {
    string archivo = "reporte.pdf";

    Console.WriteLine(archivo.StartsWith("rep")); // True
    Console.WriteLine(archivo.EndsWith(".pdf")); // True
  }

  public static void MetodoIndexOf()
  {
    string correo = "carlos@gmail.com";

    Console.WriteLine(correo.IndexOf("@")); // 6
    Console.WriteLine(correo.IndexOf("*")); // -1 Si no encuentra valor es -1
  }

  public static void MetodoIsNullWhiteSpace()
  {
    string nombre1 = "";
    string nombre2 = "   ";
    string nombre3 = "Carlos";

    /*
    Este metodo regresa un bool y valida si un string es null, vacio,
    Solo espacios.
    */

    Console.WriteLine(string.IsNullOrWhiteSpace(nombre1)); // True
    Console.WriteLine(string.IsNullOrWhiteSpace(nombre2)); // True
    Console.WriteLine(string.IsNullOrWhiteSpace(nombre3)); // False
  }

  public static void MetodoCapitalize()
  {
    string nombre = "carlos";

    string capitalize =
      nombre.Substring(0, 1).ToUpper() +
      nombre.Substring(1).ToLower();

    Console.WriteLine(capitalize); // Carlos
  }

  public static void MetodoEquals()
  {
    string nombre1 = "Carlos";
    string nombre2 = "carlos";

    Console.WriteLine(nombre1.Equals(nombre2)); // False
    Console.WriteLine(nombre1.Equals(nombre2, StringComparison.OrdinalIgnoreCase)); // True,  Con esto ignora mayusculas
  }

  public static void MetodoToCharArray()
  {
    string texto = "Hola";

    char[] letras = texto.ToCharArray();

    foreach (char letra in letras)
    {
        Console.WriteLine(letra);
        //H
        //o
        //l
        //a
    }
  }

  public static void MetodoJoin()
  {
    string[] nombres = { "Carlos", "Ana", "Luis" };

    string unidos = string.Join(" - ", nombres);

    Console.WriteLine(unidos); // Carlos - Ana - Luis
  }

  public static void MetodoInsert()
  {
    string saludo = "Hola Mundo";

    string nuevoSaludo = saludo.Insert(5, "Carlos ");

    Console.WriteLine(nuevoSaludo); // Hola Carlos Mundo
  }

  public static void MetodoRemove()
  {
    string mensaje = "Hola Mundo";

    Console.WriteLine(mensaje.Remove(4)); // Hola
    Console.WriteLine(mensaje.Remove(0, 5)); // Mundo, elimina Hola
  }

  public static void MetodoPadLeftANDPadRight()
  {
    string numero = "25";

    Console.WriteLine(numero.PadLeft(5, '0')); // 00025, 5 caracteres en total y rellenar a la izquierda con cero hasta completar
    Console.WriteLine(numero.PadRight(5, '*')); // 25***, 5 caracteres en total y rellenar a la derecha con * hasta completar
    Console.WriteLine("7".PadLeft(4, '0')); // 0007
    Console.WriteLine("ABC".PadRight(6, '-')); // ABC---
  }

  public static void MetodoStringFormat()
  {
    string nombre = "Carlos";
    int edad = 30;

    string resultado = string.Format(
        "Hola soy {0} y tengo {1} años",
        nombre,
        edad
    );

    Console.WriteLine(resultado); // Hola soy Carlos y tengo 30

    decimal salario = 1500.5m;

    Console.WriteLine($"Salario: {salario:C}"); // Salario: $1,500.50, :c formato moneda (currency)
  }
}
