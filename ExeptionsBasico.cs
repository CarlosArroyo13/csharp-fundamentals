/*
Try-Catch para el manejo de errores y evitar que la app
explote.
*/
using System;

public class ExceptionsBasico
{
    public static void Ejecutar()
    {
        try
        {
            int numero =
                int.Parse("Hola");

            Console.WriteLine(numero);
        }
        catch
        {
            Console.WriteLine(
                "Ocurrió un error al convertir."
            );
        }
    }
}
