using System;
public class Disenador : EmpleadoBase
{
    public override void Trabajar()
    {
        Console.WriteLine($"{Nombre} está diseñando interfaces");
    }
}
