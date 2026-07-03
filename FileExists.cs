using System;
using System.IO;

public class FileExists
{
    public static void Ejecutar()
    {
        bool existe =
            File.Exists(
                "saludo.txt"
            ); // Para evitar FileNotFoundException esto es muy usado

        Console.WriteLine(
            existe
        );
    }
}
