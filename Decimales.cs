public class Decimales
{
  public static void UsandoDouble()
  {
    double a = 0.1;
    double b = 0.2;

    Console.WriteLine($"Suma de {a} mas {b} es igual a: {a + b}");
  }
  public static void UsandoDecimal()
  {
    decimal a = 0.1m;
    decimal b = 0.2m;

    Console.WriteLine($"Suma de {a} mas {b} es igual a: {a + b}");
  }
}
