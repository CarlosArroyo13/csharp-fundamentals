/*
Al ser mas reglas las clases hijas relacionadas a la interface
estan a obligadas a implementar cada regla.
*/
using System;
public class PerroInterface : IAnimal
{
  public void Comer()
  {
      Console.WriteLine("El perro come croquetas");
  }

  public void Dormir()
  {
      Console.WriteLine("El perro duerme");
  }

  public void HacerSonido()
  {
      Console.WriteLine("Guau Guau");
  }
}
