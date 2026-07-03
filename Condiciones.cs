public class Condiciones
{
    public static void Ejecutar()
    {
      int edad = 15;

      if (edad >= 18)
      {
          Console.WriteLine("Eres mayor de edad");
      }
      else
      {
          Console.WriteLine("Eres menor de edad");
      }
    }

    public static void CondicionMultiple()
    {
      int edad = 17;

      if (edad < 13)
      {
        Console.WriteLine("Eres un niño");
      }
      else if (edad < 18)
      {
        Console.WriteLine("Eres un adolescente");
      }
      else
      {
        Console.WriteLine("Eres un adulto");
      }
    }

    public static void CondicionConOperadorAND()
    {
      int edad = 18;

      if (edad <= 12)
      {
          Console.WriteLine("Eres un niño");
      }
      else if (edad >= 13 && edad <= 17)
      {
          Console.WriteLine("Eres un adolescente");
      }
      else
      {
          Console.WriteLine("Eres un adulto");
      }
    }

    public static void CondicionConOperadorOR()
    {
      int edad = 70;

      if (edad < 13 || edad > 65)
      {
          Console.WriteLine("Tienes tarifa especial");
      }
      else
      {
          Console.WriteLine("Tarifa normal");
      }
    }

// Al combinar operadores logicos es necesario usar parentesis siempre
    public static void CondicionesAndOR()
    {
      int edad = 100;

      if ((edad > 18 && edad < 65) || edad == 100)
      {
          Console.WriteLine("Acceso permitido");
      }
      else
      {
          Console.WriteLine("Acceso denegado");
      }
    }
}
