//De JSON pasa a objeto
using System;
using System.Text.Json;

public class JsonDeserializacion
{
    public static void Ejecutar()
    {
        string json =
            """
            {
                "Nombre":"Carlos",
                "Edad":30,
                "Activo":true
            }
            """;

        UsuarioJson? usuario =
            JsonSerializer.Deserialize<UsuarioJson>(
                json
            );

        Console.WriteLine(
            usuario?.Nombre
        );

        Console.WriteLine(
            usuario?.Edad
        );

        Console.WriteLine(
            usuario?.Activo
        );
    }
}
