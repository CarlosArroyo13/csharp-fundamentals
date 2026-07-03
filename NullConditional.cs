/*
Null Conditional (?.) Operator, si no es null
accede a la propiedad, si es null, regresa null,
lo importante es que no explota, no genera:
NullReferenceException.
*/
public class NullConditional
{
    public static void Ejecutar()
    {
        string? nombre1 = "Carlos";

        Console.WriteLine(
            nombre1?.Length
        );

        string? nombre2 = null;

        Console.WriteLine(
            nombre2?.Length
        );
    }
}
