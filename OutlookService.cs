using System;

public class OutlookService : IEmailService
{
    public void Enviar(string mensaje)
    {
        Console.WriteLine($"Enviando correo con Outlook: {mensaje}");
    }
}
