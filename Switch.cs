public class Switch
{
    public static void Switche()
    {
      int dia = 3;

      switch (dia)
      {
          case 1:
              Console.WriteLine("Lunes");
              break;

          case 2:
              Console.WriteLine("Martes");
              break;

          case 3:
              Console.WriteLine("Miércoles");
              break;

          default:
              Console.WriteLine("Otro día");
              break;
      }
    }

    public static void SwitchAgrupado()
    {
      int dia = 3;

      switch (dia)
      {
          case 1:
          case 2:
          case 3:
          case 4:
          case 5:
              Console.WriteLine("Día laboral");
              break;

          case 6:
          case 7:
              Console.WriteLine("Fin de semana");
              break;

          default:
              Console.WriteLine("Valor inválido");
              break;
      }
    }

    /*
    Este es un metodo de switch muy usado en .NET, mas compacto,
    "=>" equivalen a case y "_" equivale a default.
    */
    public static void SwitchExpression()
    {
      int dia = 3;

      string resultado = dia switch
      {
          1 => "Lunes",
          2 => "Martes",
          3 => "Miércoles",
          _ => "Otro día"
      };

      Console.WriteLine(resultado);
    }
}
