/*
Necesita ser instanciado con objeto(new)
y no retorna valor
*/
public class Persona5
{
  public string? Nombre {get; set;}

  public void Saludar()
  {
    Console.WriteLine($"Hola soy {Nombre}");
  }
}
