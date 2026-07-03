using System;
using System.IO;

public class FileReadAllText
{
    public static void Ejecutar()
    {
        string contenido =
            File.ReadAllText(
                "saludo.txt"
            ); // Lee el contenido del archivo

        Console.WriteLine(
            contenido
        );
    }
}
