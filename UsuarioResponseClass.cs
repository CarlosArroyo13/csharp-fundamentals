using System;

public class UsuarioResponseClass
{
    public int Id { get; set; }

    public string Nombre { get; set; }

    public string Email { get; set; }

    public int Edad { get; set; }

    public DateTime FechaRegistro { get; set; }

    public UsuarioResponseClass(
        int id,
        string nombre,
        string email,
        int edad,
        DateTime fechaRegistro
    )
    {
        Id = id;
        Nombre = nombre;
        Email = email;
        Edad = edad;
        FechaRegistro = fechaRegistro;
    }

    public override string ToString()
    {
        return $"{Nombre} - {Email}";
    }
}
