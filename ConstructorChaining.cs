using System;

public class ConstructorChaining
{
    public string Nombre { get; set; }

    public decimal Precio { get; set; }

    public ConstructorChaining()
        : this("Sin nombre", 0)
    {
    }

    public ConstructorChaining(string nombre)
        : this(nombre, 0)
    {
    }

    public ConstructorChaining(string nombre, decimal precio)
    {
        Nombre = nombre;
        Precio = precio;
    }

    public void Mostrar()
    {
        Console.WriteLine($"{Nombre} - ${Precio}");
    }
}
