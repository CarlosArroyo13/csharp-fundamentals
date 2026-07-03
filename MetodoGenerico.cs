/*
Metodo Generico,
el generic no esta en la clase, si no
en el metodo.
*/

using System;
public class MetodoGenerico
{
    public static void Mostrar<T>(T valor)
    {
        Console.WriteLine(valor);
    }
    public static T Devolver<T>(T valor)
    {
        return valor;
    }
}
