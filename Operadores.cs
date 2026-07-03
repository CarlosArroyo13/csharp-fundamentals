public class Operadores
{
    public static void OperadoresAritmeticos()
    {
      int a = 2;
      int b = 4;

      Console.WriteLine(a + b);
      Console.WriteLine(a - b);
      Console.WriteLine(a * b);
      Console.WriteLine(a / b);
      Console.WriteLine(a % b);
      /*
      Importante: Aunque las varibles estén inicializadas como
      enteras, el metodo Pow regresa siempre valores Double.
      */
      Console.WriteLine("===Evaluando tipo de variable===");
      Console.WriteLine(Math.Pow(a, b).GetType());
    }

    public static void OperadoresAsignacion()
    {
      int numero = 10;

      numero += 5;
      Console.WriteLine(numero);

      numero -= 3;
      Console.WriteLine(numero);

      numero *= 2;
      Console.WriteLine(numero);

      numero /= 4;
      Console.WriteLine(numero);

      numero++;
      Console.WriteLine(numero);

      numero--;
      Console.WriteLine(numero);
    }

    public static void OperadoresComparacion()
    {
      int a = 10;
      int b = 5;

      Console.WriteLine(a == b);
      Console.WriteLine(a != b);
      Console.WriteLine(a > b);
      Console.WriteLine(a < b);
      Console.WriteLine(a >= b);
      Console.WriteLine(a <= b);
    }
    public static void OperadoresNOT()
    {
      bool esMayor = true;

      Console.WriteLine(!esMayor);
    }

    public static void TipoVariable()
    {
      int edad = 30;
      double salario = 1500.50;
      string nombre = "Carlos";

      Console.WriteLine(edad.GetType());
      Console.WriteLine(salario.GetType());
      Console.WriteLine(nombre.GetType());
    }

    public static void MetodosMath()
    {
      Console.WriteLine(Math.Sqrt(25)); // Raiz cuadrada
      Console.WriteLine(Math.Round(3.6)); // Redondeo hacia el entero mas cercano
      Console.WriteLine(Math.Round(3.4));
      Console.WriteLine(Math.Round(3.5));
      Console.WriteLine(Math.Floor(3.9)); // Redondeo hacia abajo
      Console.WriteLine(Math.Ceiling(3.1)); // Redondea hacia arriba
      Console.WriteLine(Math.Abs(-10)); // Para valores absolutos


      Console.WriteLine("EVALUANDO BANKERS ROUNDING");
      // Probando Banker´s Rounding
      /*
      C# por defecto usa: MidpointRounding.ToEven, es decir
      redondea al número par más cercano.
      OJO: Este comportamiento solo ocurre cuando esta en .5
      */
      Console.WriteLine(Math.Round(2.5)); // Resultado: 2
      Console.WriteLine(Math.Round(3.5)); // Resultado: 4
      Console.WriteLine(Math.Round(4.5)); // Resultado: 4
      Console.WriteLine(Math.Round(5.5)); // Resultado: 6
    }
  }
