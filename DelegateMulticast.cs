using System;

public class DelegateMulticast
{
    public delegate void Notificacion();

    public static void EnviarCorreo()
    {
        Console.WriteLine("Correo enviado");
    }

    public static void EnviarSMS()
    {
        Console.WriteLine("SMS enviado");
    }

    public static void RegistrarLog()
    {
        Console.WriteLine("Evento registrado");
    }
}
