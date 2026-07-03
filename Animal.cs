using System;
public class Animal
{
    public string? Nombre { get; set; }

    public void Comer()
    {
        Console.WriteLine($"{Nombre} está comiendo");
    }
}
