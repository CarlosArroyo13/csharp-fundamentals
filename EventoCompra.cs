/*
Aquí ocurre un event, se entiende como:
"Tengo una lista de metodos
que seran notificados
cuando ocurra una compra"
*/

using System;

public class EventoCompra
{
    public delegate void CompraRealizadaHandler();

    public event CompraRealizadaHandler? CompraRealizada;

    public void Comprar()
    {
        Console.WriteLine("Compra realizada");

        CompraRealizada?.Invoke(); // Si hay suscriptores ejecutalos, en este contexto invoke dice "ejecuta el delegate"
    }
}
