using System;
using System.Threading.Tasks;

public class AsyncBasico
{
    public static async Task Ejecutar()
    {
        Console.WriteLine(
            "Inicio"
        );

        await Task.Delay(3000);

        Console.WriteLine(
            "Fin"
        );
    }
}
