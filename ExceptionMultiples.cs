// En las exepciones siempre es mejor ir de lo mas especifico a lo mas general en errores
using System;

public class ExceptionsMultiples
{
    public static void Ejecutar()
    {
        try
        {
            int numero =
                int.Parse("Hola");
        }
        catch (FormatException ex) // Esta excepcion tiene mayor jerarquia a Exception
        {
            Console.WriteLine(
                $"Error de formato:{ex.Message}"
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Error general:{ex.Message}"
            );
        }
    }
}

// Ejemplo de una buena practica.
// try
// {
// }
// catch (FormatException)
// {
// }
// catch (NullReferenceException)
// {
// }
// catch (Exception)
// {
// }
