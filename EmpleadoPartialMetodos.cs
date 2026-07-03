// Clase partial
using System;

public partial class EmpleadoPartial
{
    public void Saludar()
    {
        Console.WriteLine(
            $"Hola, soy {Nombre} y tengo {Edad} años"
        );
    }
}
