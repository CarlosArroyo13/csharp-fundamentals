using System;

public class TicketEvent
{
    public delegate void TicketCreadoHandler();

    public event TicketCreadoHandler? TicketCreado; // Evento que se crea para notificar a una lista de interesados cuando se crea un ticket

    public void CrearTicket()
    {
        Console.WriteLine(
            "Ticket creado correctamente"
        );

        TicketCreado?.Invoke();
    }
}
