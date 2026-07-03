/*
Nuevo concepto, virtual "Las clases hijas
pueden reemplazar este metodo."
*/

using System;
public class EmpleadoBase
{
    public string? Nombre { get; set; }

    public virtual void Trabajar()
    {
        Console.WriteLine($"{Nombre} está trabajando");
    }
}
