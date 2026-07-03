public class DepartamentoEmpresa
{
    public string Nombre { get; set; }

    public List<string> Empleados { get; set; }

    public DepartamentoEmpresa(
        string nombre,
        List<string> empleados
    )
    {
        Nombre = nombre;
        Empleados = empleados;
    }
}
