using System;
using System.Collections.Generic;

public class QueuePeek
{
    public static void Ejecutar()
    {
        Queue<string> personas =
            new();

        personas.Enqueue("Carlos");
        personas.Enqueue("Ana");
        personas.Enqueue("Luis");

        Console.WriteLine(
            personas.Peek()
        ); // Ver el primero sin eliminar, la diferencia con deque es que este obtiene el primeto y lo elimina de la fila
    }
}
