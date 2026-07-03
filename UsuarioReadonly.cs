// Readonly
/*
En este nuevo tema, readonly significa,
solo puede asignarse durante inicialización.
*/
using System;
public class UsuarioReadonly
{
    public readonly string Id;

    public UsuarioReadonly(string id)
    {
        Id = id;
    }

    public void MostrarId()
    {
        Console.WriteLine(Id);
    }
}
