using System;

public class Empleado
{
    // public string? Nombre { get; set; }
    public string? Nombre { get; private set; } // Encapsulación moderna en C#

    private decimal salario;

    public Empleado(string nombre, decimal salarioInicial)
    {
        Nombre = nombre;
        ValidarSalario(salarioInicial);
        salario = salarioInicial;
    }

    public void MostrarSalario()
    {
        Console.WriteLine($"Salario: {salario}");
    }
    public decimal SalarioAnual
    {
        get // Propiedad solo lectura
        {
            return salario * 12;
        }
    }
    private void ValidarSalario(decimal salario)
    {
        if (salario < 0)
        {
            Console.WriteLine("Salario inválido");
        }
    }
    public void ActualizarSalario(decimal nuevoSalario)
    {
        ValidarSalario(nuevoSalario);

        salario = nuevoSalario;

        Console.WriteLine("Salario actualizado");
    }
}
