using System;

public class EmpleadoEmpresa
{
    public string? Nombre { get; set; }

    public virtual decimal CalcularBono()
    {
        return 1000;
    }
}
