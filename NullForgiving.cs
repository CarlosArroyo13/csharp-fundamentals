// Operador nullability !
/*
Este operador no valida nada, no protege nada
no evita excepciones. Solo afirma que no es null
por eso es peligroso
*/
/*
El uso principal de ! es eliminar warnings cuando
tu sabes algo que el compilador no puede deducir,
al usar ! validas que el operador no es null.
*/
using System;

public class NullForgiving
{
    public static void Ejecutar()
    {
        string? nombre = ObtenerNombre();

        Console.WriteLine(
            nombre!.Length
        );
    }
    public static void Ejecutar1()
    {
        string? nombre = ObtenerNombre1();

        Console.WriteLine(
            nombre!.Length
        );
    }

    private static string? ObtenerNombre()
    {
        return "Carlos";
    }

    private static string? ObtenerNombre1()
    {
        return null;
    }
}
