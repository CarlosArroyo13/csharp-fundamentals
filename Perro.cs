using System;
public class Perro : Animal // De esta manera hacemos HERENCIA, para heredad a una clase hija lo de una clase padre
{
    public void Ladrar()
    {
        Console.WriteLine($"{Nombre} está ladrando");
    }
}
