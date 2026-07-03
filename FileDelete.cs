using System;
using System.IO;

public class FileDelete
{
    public static void Ejecutar()
    {
        if(
            File.Exists(
                "saludo.txt"
            )
        )
        {
            File.Delete(
                "saludo.txt"
            ); // Para eliminar archivos
        }
    }
}
