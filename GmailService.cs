using System;

public class GmailService : IEmailService
{
    public void Enviar(string mensaje)
    {
        Console.WriteLine($"Enviando correo con Gmail: {mensaje}");
    }
}
