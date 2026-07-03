/*
override: “voy a reemplazar el comportamiento heredado”
*/
using System;
public class Desarrollador : EmpleadoBase
{
    public override void Trabajar()
    {
      base.Trabajar(); // base es usado para usar el comportamiento original(Padre)

      Console.WriteLine($"{Nombre} está programando en C#");
    }
}
