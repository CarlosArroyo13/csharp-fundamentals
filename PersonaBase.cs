using System;

public class PersonaBase
{
    public string Nombre { get; set; }

    public PersonaBase(string nombre)
    {
        Nombre = nombre;

        Console.WriteLine("Constructor PersonaBase ejecutado");
    }
}
