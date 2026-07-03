// Otro tipo de exepcion
/*
TryParse devuelve dos cosas:
1.-True/False
2.-el número convertido (out)
*/
using System;

public class TryParseBasico
{
    public static void Ejecutar()
    {
        bool resultado =
            int.TryParse(
                "Hola",
                out int numero
            );
        bool resultado2 =
            int.TryParse(
                "100",
                out int numero2
            );

        Console.WriteLine(
            $"Resultado: {resultado}" // False
        );
        Console.WriteLine(
            $"Resultado: {resultado2}" // True
        );

        Console.WriteLine(
            $"Número: {numero}" // 0
        );
        Console.WriteLine(
            $"Número: {numero2}" // 100
        );
    }
}
