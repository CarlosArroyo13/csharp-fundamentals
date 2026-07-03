using System;

// Set asigna valores, mientras Get regresa valor, esto es lo que se usa.
public class Persona1
{
   public string? Nombre { get; set; }
   public int Edad { get; set; }

   public Persona1(string nombre, int edad)
   {
      this.Nombre = nombre;
      this.Edad = edad;
   }

   public void Saludar()
   {
      Console.WriteLine($"Hola, soy {Nombre} y tengo {Edad} años");
   }
}
