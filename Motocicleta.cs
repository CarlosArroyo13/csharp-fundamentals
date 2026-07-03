using System;
public class Motocicleta : Transporte
{
    public override void Mover()
    {
        base.Mover();

        Console.WriteLine("La motocicleta acelera rápidamente");
    }
}
