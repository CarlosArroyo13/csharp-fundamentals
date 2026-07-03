using System;
using System.Collections.Generic;

public class StackPeek
{
    public static void Ejecutar()
    {
        Stack<string> personas =
            new();

        personas.Push("Carlos");

        personas.Push("Ana");

        personas.Push("Luis");

        Console.WriteLine(
            personas.Peek()
        ); // Peek observa el elemento superior pero no elimina
    }
}
