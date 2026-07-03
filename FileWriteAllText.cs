/*
Aqui se crea el archivo, saludo.txt con el contenido
de Hola Carlos. Se utiliza el metodo de WriteAllText
*/

using System;
using System.IO;

public class FileWriteAllText
{
    public static void Ejecutar()
    {
        File.WriteAllText(
            "saludo.txt",
            "Hola Carlos"
        );

        Console.WriteLine(
            "Archivo creado"
        );
    }
}
