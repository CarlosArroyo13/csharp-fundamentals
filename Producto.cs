// Clase con mas de un constructor
using System;

public class Producto
{
    public string Nombre { get; set; }

    public decimal Precio { get; set; }

    public Producto()
    {
        Nombre = "Sin nombre";
        Precio = 0;
    }

    public Producto(string nombre)
    {
        Nombre = nombre;
        Precio = 0;
    }

    public Producto(string nombre, decimal precio)
    {
        Nombre = nombre;
        Precio = precio;
    }

    public void Mostrar()
    {
        Console.WriteLine($"{Nombre} - ${Precio}");
    }
}
