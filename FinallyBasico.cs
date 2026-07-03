/*
Finally es un bloque de codigo que siempre se ejecuta.
Este bloque aún asi falle o exista un error, siempre
se ejecuta.
*/
using System;

public class FinallyBasico
{
    public static void Ejecutar()
    {
        try
        {
            Console.WriteLine(
                "Inicio del proceso"
            );

            int numero =
                int.Parse("Hola");
        }
        catch (FormatException)
        {
            Console.WriteLine(
                "Ocurrió un error"
            );
        }
        finally
        {
            Console.WriteLine(
                "Finalizando proceso"
            );
        }
    }
}
