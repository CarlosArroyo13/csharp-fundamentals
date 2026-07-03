/*
la propiedad de edad es un campo privado, nadie puede acceder a ella,
es decir no se puede ejecutar persona.edad
*/

using System;

public class Persona2
{
   private int edad;

   public string? Nombre { get; set; }

   public int Edad
   {
      get
      {
         return edad;
      }

      set
      {
         if (value >= 0)
         {
            edad = value;
         }
      }
   }

   public Persona2(string nombre, int edad)
   {
      this.Nombre = nombre;
      this.Edad = edad;
   }

   public void Saludar()
   {
      Console.WriteLine($"Hola, soy {Nombre} y tengo {Edad} años");
   }
}
