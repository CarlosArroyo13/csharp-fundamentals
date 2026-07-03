using System;
public class GoogleAuth : IAutenticacion
{
    public void Login()
    {
        Console.WriteLine("Login con Google");
    }

    public void Logout()
    {
        Console.WriteLine("Logout Google");
    }

    public bool EstaAutenticado()
    {
        return true;
    }
}
