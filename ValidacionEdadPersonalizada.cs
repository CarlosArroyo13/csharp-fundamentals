using System;

public class ValidacionEdadPersonalizada
{
    public static void ValidarEdad(int edad)
    {
        if (edad <= 0)
        {
            throw new EdadInvalidaException(
                "La edad debe ser mayor a cero."
            );
        }

        Console.WriteLine("Edad válida");
    }
}
