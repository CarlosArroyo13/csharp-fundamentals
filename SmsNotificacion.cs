using System;
public class SmsNotificacion : Notificacion
{
    public override void Enviar()
    {
        Console.WriteLine("Enviando SMS");
    }
}
