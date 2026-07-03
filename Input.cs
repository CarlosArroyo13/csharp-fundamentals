/*
Se coloca "!" debido a que la variable es de tipo string, pero
si el usuario no escribe nada entonces se vuelve nulla y por el
tipado de c# eso puede ejecutar errores, por eso "!" aseguramos
o confiamos que no sera nulla. A continuación se observan otras maneras
de hacerlo:
*/
public class Input
{
    public static void Ejecutar()
    {
        Console.WriteLine("Ingresa tu nombre:");

        string nombre = Console.ReadLine()!;

        Console.WriteLine($"Hola {nombre}");
    }

    public static void Nullable()
  {
    Console.WriteLine("Ingresa nombre:");
    string? nombre = Console.ReadLine();

    if (nombre != null)
    {
        Console.WriteLine($"Hola {nombre}");
    }
    else
    {
        Console.WriteLine("No ingresaste nada");
    }
  }
  public static void Seguro()
  {
    Console.WriteLine("Ingresa nombre:");
    string nombre = Console.ReadLine() ?? "Invitado";
    Console.WriteLine($"Hola {nombre}");
  }
}
