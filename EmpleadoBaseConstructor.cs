using System;

public class EmpleadoBaseConstructor : PersonaBase
{
    public decimal Salario { get; set; }

    public EmpleadoBaseConstructor(
        string nombre,
        decimal salario
    )
        : base(nombre)
    {
        Salario = salario;

        Console.WriteLine("Constructor Empleado ejecutado");
    }
}
