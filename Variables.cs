// void no regresa nada, en cambio usar un tipado como int si lo hace.

using System.Runtime.CompilerServices;

public class Variables
{
  // Con Static el cual instansia.
    public static void Ejecutar()
    {
        int edad = 30;
        string nombre = "Carlos";
        double salario = 1500.75;
        bool esProgramador = true;

        Console.WriteLine(nombre);
        Console.WriteLine(edad);
        Console.WriteLine(salario);
        Console.WriteLine(esProgramador);
    }

    // sin static
    public void EjecutarSinInstansiar()
    {
        int edad = 28;
        string nombre = "Maryfer";
        double salario = 1000.75;
        bool esProgramador = false;

        Console.WriteLine(nombre);
        Console.WriteLine(edad);
        Console.WriteLine(salario);
        Console.WriteLine(esProgramador);
    }
}

public class Interpolacion
{
  public static void Interpolar()
  {
    string name = "Carlos";
    int edad = 31;

    Console.WriteLine($"Nombre: {name}, Edad: {edad}");
  }

  public void InterpolarSinInstanciar()
  {
    string name = "Maryfer";
    int edad = 28;

    Console.WriteLine($"Nombre: {name}, Edad: {edad}");
  }
}
