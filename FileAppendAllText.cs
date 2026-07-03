using System;
using System.IO;

public class FileAppendAllText
{
    public static void Ejecutar()
    {
        File.AppendAllText(
            "log.txt",
            "Primer mensaje\n"
        );

        File.AppendAllText(
            "log.txt",
            "Segundo mensaje\n"
        ); // A diferencia de WriteAllText, este no reemplaza todo el contenido, si no que añade al final
    }
}
