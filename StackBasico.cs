using System;
using System.Collections.Generic;

public class StackBasico
{
    public static void Ejecutar()
    {
        Stack<string> personas =
            new();

        personas.Push(
            "Carlos"
        );

        personas.Push(
            "Ana"
        );

        personas.Push(
            "Luis"
        ); // Push añade a la pila

        Console.WriteLine(
            personas.Pop()
        ); // Obtiene y elimina el ultimo elemento
    }
}
