using System.Net.NetworkInformation;

public class Loops
{
    public static void CicloFor()
    {
      for (int i = 1; i < 5; i++)
      {
          Console.WriteLine(i);
      }
    }

    public static void CicloWhile()
    {
      int i = 1;

      while (i <= 5)
      {
          Console.WriteLine(i);
          i++;
      }
    }

    public static void CicloForeach()
    {
      string[] nombres = { "Carlos", "Ana", "Luis" };

      foreach (string nombre in nombres)
      {
          Console.WriteLine(nombre);
      }
    }

    public static void ForeachVsFor()
    {
      string[] nombres = { "Carlos", "Ana", "Luis" };

      Console.WriteLine("=== FOR ===");

      for (int i = 0; i < nombres.Length; i++)
      {
          Console.WriteLine($"Indice: {i} - Nombre: {nombres[i]}");
      }

      Console.WriteLine("=== FOREACH ===");

      foreach (string nombre in nombres)
      {
          Console.WriteLine($"Nombre: {nombre}");
      }
    }

    public static void WithBreak()
    {
      Console.WriteLine("=== BREAK ===");

      for (int i = 1; i <= 10; i++)
      {
          if (i == 5)
          {
              break;
          }

          Console.WriteLine(i);
      }
    }

    public static void WithContinue()
    {
      Console.WriteLine("=== CONTINUE ===");

      for (int i = 1; i <= 5; i++)
      {
          if (i == 3)
          {
              continue;
          }

          Console.WriteLine(i);
      }
    }

    public static void CicloDoWhile()
    {
      Console.WriteLine("=== DO WHILE ===");

      int numero = 10;

      do
      {
          Console.WriteLine(numero);
          numero++;
      }
      while (numero <= 5);
    }
}
