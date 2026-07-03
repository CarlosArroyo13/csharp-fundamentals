using System;
using System.Collections.Generic;
using System.Text.Json;

public class JsonLista
{
    public static void Ejecutar()
    {
        string json =
        """
        [
            {
                "Nombre":"Carlos",
                "Edad":30,
                "Activo":true
            },
            {
                "Nombre":"Ana",
                "Edad":28,
                "Activo":false
            }
        ]
        """;

        List<UsuarioJson>? usuarios =
            JsonSerializer.Deserialize<
                List<UsuarioJson>
            >(json);

        foreach (UsuarioJson usuario in usuarios!)
        {
            Console.WriteLine(
                $"{usuario.Nombre} - {usuario.Edad}"
            );
        }
    }
}
