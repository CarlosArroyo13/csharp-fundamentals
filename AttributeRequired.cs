using System.ComponentModel.DataAnnotations;

public class Usuario
{
    [Required] // Esto indica que la propiedad Nombre es obligatoria, si el campo queda vacio la validación fallará

    public string Nombre
    {
        get;
        set;
    } = string.Empty;
}
