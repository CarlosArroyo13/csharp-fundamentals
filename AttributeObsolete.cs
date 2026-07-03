using System;

public class AttributeObsolete
{
    [Obsolete("Usa NuevoMetodo()")]

    public static void MetodoViejo()
    {
        Console.WriteLine(
            "Método viejo"
        );
    }

    public static void NuevoMetodo()
    {
        Console.WriteLine(
            "Método nuevo"
        );
    }
}
