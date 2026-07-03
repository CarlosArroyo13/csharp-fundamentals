using System.ComponentModel.DataAnnotations;

public class Persona3
{
    [Range(18, 65)] //Esto indica el rango permitido, si no cumple la validación falla

    public int Edad
    {
        get;
        set;
    }
}
