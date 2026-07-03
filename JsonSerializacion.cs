/*
Aqui ocurre la serialización cuando convertimos
un objeto a un texto json
*/

using System;
using System.Text.Json;

public class JsonSerializacion
{
    public static void Ejecutar()
    {
        UsuarioJson usuario =
            new UsuarioJson(
                "Carlos",
                30,
                true
            );

        string json =
            JsonSerializer.Serialize(
                usuario
            );

        Console.WriteLine(json);
    }
}
