public class UsuarioJson
{
    public string Nombre { get; set; }

    public int Edad { get; set; }

    public bool Activo { get; set; }

    public UsuarioJson(
        string nombre,
        int edad,
        bool activo
    )
    {
        Nombre = nombre;
        Edad = edad;
        Activo = activo;
    }
}
