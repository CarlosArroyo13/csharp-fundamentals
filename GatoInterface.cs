using System;
public class GatoInterface : IAnimal
{
    public void Comer()
    {
        Console.WriteLine("El gato come pescado");
    }

    public void Dormir()
    {
        Console.WriteLine("El gato duerme");
    }

    public void HacerSonido()
    {
        Console.WriteLine("Miau");
    }
}
