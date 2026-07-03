using System;
using System.Collections.Generic;

public class HashSetAdd
{
    public static void Ejecutar()
    {
        HashSet<string> nombres =
            new();

        bool agregado1 =
            nombres.Add(
                "Carlos"
            ); // Para HashSet un add también verifica si el elemento existe o no. internamente se pregunta ¿se agregó realmente el elemento?, si existe no lo agrega y regresa false, en cambio si no existe agrega el elemento y regresa true

        bool agregado2 =
            nombres.Add(
                "Carlos"
            );

        Console.WriteLine(
            agregado1
        );

        Console.WriteLine(
            agregado2
        );
    }
}
