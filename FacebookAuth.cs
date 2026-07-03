using System;
public class FacebookAuth : IAutenticacion
{
    public void Login()
    {
        Console.WriteLine("Login con Facebook");
    }

    public void Logout()
    {
        Console.WriteLine("Logout Facebook");
    }

    public bool EstaAutenticado()
    {
        return false;
    }
}
