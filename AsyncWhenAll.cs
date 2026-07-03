using System;
using System.Threading.Tasks;

public class AsyncWhenAll
{
    public static async Task Ejecutar()
    {
        Task tarea1 =
            Task.Delay(2000);

        Task tarea2 =
            Task.Delay(2000);

        await Task.WhenAll(
            tarea1,
            tarea2
        ); // Esta tarea se ejecuta en dos segundos, empiezan al mismo tiempo

        Console.WriteLine(
            "Finalizado"
        );
    }
}
