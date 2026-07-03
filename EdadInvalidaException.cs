using System;

public class EdadInvalidaException : Exception // Las expeciones personalizadas siempre heredan de Exception
{
    public EdadInvalidaException(string mensaje)
        : base(mensaje) // Manda mensaje al constructor padre Exception
    {
    }
}
