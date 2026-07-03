using System;

public class DelegateCalculadora
{
    public delegate int Operacion(int a, int b);

    public static int Sumar(int a, int b)
    {
        return a + b;
    }

    public static int Restar(int a, int b)
    {
        return a - b;
    }

    public static int Multiplicar(int a, int b)
    {
        return a * b;
    }
}
