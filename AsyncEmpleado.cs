using System;
using System.Threading.Tasks;

public class AsyncEmpleado
{
    public static async Task<string> BuscarEmpleado()
    {
        Console.WriteLine(
            "Consultando BD..."
        );

        await Task.Delay(3000);

        return "Carlos";
    }

    public static async Task Ejecutar()
    {
        Console.WriteLine(
            "Inicio"
        );

        string empleado =
            await BuscarEmpleado();

        Console.WriteLine(
            $"Empleado: {empleado}"
        );

        Console.WriteLine(
            "Fin"
        );
    }
}
