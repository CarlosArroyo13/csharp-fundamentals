/*
Try-Catch para el manejo de errores y evitar que la app
explote.
Exepciones:
Message: Descripcion del error
StackTrace
Source
InnerExeption
*/
using System;

public class ExceptionsBasico2
{
    public static void Ejecutar()
    {
        try
        {
            int numero =
                int.Parse("Hola");

            Console.WriteLine(numero);
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine(ex.StackTrace);
            Console.WriteLine(ex.Source);
            Console.WriteLine(ex.InnerException);
        }
    }
}
