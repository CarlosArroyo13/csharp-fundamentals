/*
Algo nuevo, sealed aparece en la clase, eso quiere decir
nadie puede heredar de esta clase.
*/
using System;
public sealed class AdministradorSistema
{
    public void AccederPanel()
    {
        Console.WriteLine("Acceso total al sistema");
    }
}
