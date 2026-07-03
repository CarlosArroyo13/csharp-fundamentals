using System;

// Static es usado cuando quieres que
// todos los objetos compartan un mismo
// valor, en este no se utiliza porque
// Queremos que cada objeto tenga su propio valor.
public class Persona
{
   public string? Nombre; // Esto no es un metodo, son atributos o campos
   public int Edad;

   // Constructor
  //  public Persona(string nombre, int edad)
  //  {
  //     Nombre = nombre;
  //     Edad = edad;
  //  }
  public Persona(string nombre, int edad)
  {
    this.Nombre = nombre;
    this.Edad = edad;
  }
   public void Saludar()
   {
      Console.WriteLine($"Hola, soy {Nombre} y tengo {Edad} años");
   }
}
