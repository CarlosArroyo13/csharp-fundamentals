/*
?? = "Si el valor de la izquierda NO es null, usalo.
si es null, usa el valor de la derecha"
*/
public class NullCoalescing
{
    public static void Ejecutar()
    {
        string? nombre = null;

        string resultado =
            nombre ?? "Usuario Invitado";

        Console.WriteLine(resultado); //Usuario Invitado
    }
}
