public class Metodos
{
    public static void Ejecutar()
    {
      Saludar();
      SaludarConParametro("Carlos");
      SaludarConMasParametros("Carlos", 30);

      int resultado = SumarConReturn(15, 30);
      Console.WriteLine(resultado);

      bool valor = EsMayorDeEdad(30);
      Console.WriteLine(valor);

      Console.WriteLine(SumarConReturn(5, 3));
      Console.WriteLine(SumarConReturn(5.5, 3.2));

      SaludarUsuario();
      SaludarUsuario("Carlos");

    }

    public static void Saludar()
  {
    Console.WriteLine("Hola desde un método");
  }

  public static void SaludarConParametro(string name)
  {
    Console.WriteLine($"Hola, como estas {name}?");
  }

  public static void SaludarConMasParametros(string name, int age)
  {
    Console.WriteLine($"Hola {name}, tienes {age} años, verdad ?");
  }

  public static int SumarConReturn(int a, int b)
  {
    return a + b;
  }

  public static double SumarConReturn(double a, double b)
  {
      return a + b;
  }

  public static bool EsMayorDeEdad(int edad)
  {
    return edad >= 18;
  }
  public static void SaludarUsuario(string nombre = "Invitado")
  {
      Console.WriteLine($"Hola {nombre}");
  }
}
