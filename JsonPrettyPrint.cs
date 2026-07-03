// PrettyPrint un estilo de leer Json de manera mas amigable
using System;
using System.Text.Json;

public class JsonPrettyPrint
{
    public static void Ejecutar()
    {
        UsuarioJson usuario =
            new UsuarioJson(
                "Carlos",
                30,
                true
            );

        JsonSerializerOptions opciones =
            new JsonSerializerOptions
            {
                WriteIndented = true
            }; // Este es un objeto propio de System.Text.Json

        string json =
            JsonSerializer.Serialize(
                usuario,
                opciones
            );

        Console.WriteLine(json);
    }
}
