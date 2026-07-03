using System.ComponentModel.DataAnnotations;

public class Employee
{
    [Key] // Esto le indica a entity framework que esta es una llave primaria

    public int Id
    {
        get;
        set;
    }

    public string Nombre
    {
        get;
        set;
    } = string.Empty; // Esta ultima asignación trabaja al igual que nullability
}
