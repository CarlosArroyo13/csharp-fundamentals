using System;

public class Auto
{
    private Motor motor;

    public Auto()
    {
        motor = new Motor();
    }

    public void EncenderAuto()
    {
        motor.Encender();

        Console.WriteLine("Auto encendido");
    }
}
