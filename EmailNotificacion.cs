using System;
public class EmailNotificacion : Notificacion
{
    public override void Enviar()
    {
        Console.WriteLine("Enviando correo electrónico");
    }
}
