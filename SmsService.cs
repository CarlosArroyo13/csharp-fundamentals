using System;
public class SmsService : IEmailService
{
    public void Enviar(string mensaje)
    {
        Console.WriteLine($"Enviando SMS: {mensaje}");
    }
}
