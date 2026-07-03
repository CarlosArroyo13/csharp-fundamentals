using System;
using System.Threading.Tasks;

public class AsyncRetorno
{
    public static async Task<string> ObtenerNombre()
    {
        await Task.Delay(2000);

        return "Carlos";
    }

    public static async Task Ejecutar()
    {
        Console.WriteLine(
            "Buscando..."
        );

        string nombre =
            await ObtenerNombre();

        Console.WriteLine(
            nombre
        );
    }
}
