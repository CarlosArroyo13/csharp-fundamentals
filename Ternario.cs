public class Ternario
{
    public static void OperadorTernario()
    {
      int edad = 20;

      string resultado = edad >= 18 ? "Mayor de edad" : "Menor de edad";

      Console.WriteLine(resultado);
    }

    public static void TernarioAnidado()
    {
      int edad = 16;

      string resultado = edad < 13 ? "Niño" : edad < 18 ? "Adolescente" : "Adulto";

      Console.WriteLine(resultado);
    }

    public static void EvaluarCalificacion()
    {
      int calificacion = 79;

      string resultado = calificacion >= 90
            ? "Excelente"
            : calificacion >= 70
                ? "Aprobado"
                : "Reprobado";

      Console.WriteLine(resultado);
    }
}
