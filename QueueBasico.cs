using System;
using System.Collections.Generic;

public class QueueBasico
{
    public static void Ejecutar()
    {
        Queue<string> personas =
            new();

        personas.Enqueue(
            "Carlos"
        ); // Enqueue agrega al final de la fila

        personas.Enqueue(
            "Ana"
        );

        personas.Enqueue(
            "Luis"
        );

        Console.WriteLine(
            personas.Dequeue() // Dequeue: Sacar al primero de la fila, Resultado: Carlos
        );
    }
}
