public class Empleado2
{
    public int Id { get; set; }

    public string Nombre { get; set; }

    public int DepartamentoId { get; set; }

    public Empleado2(
        int id,
        string nombre,
        int departamentoId
    )
    {
        Id = id;
        Nombre = nombre;
        DepartamentoId = departamentoId;
    }
}
