/*
Throw significa, deten todo
algo salio mal
*/
using System;

public class ThrowBasico
{
    public static void ValidarEdad(int edad)
    {
        if (edad < 0)
        {
            throw new Exception(
                "Edad inválida"
            ); // Aqui se esta creando una exepcion
        }

        Console.WriteLine(
            "Edad válida"
        );
    }
}
