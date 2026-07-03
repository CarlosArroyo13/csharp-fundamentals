/*
Tenemos la palabra delegate, este tipo especial
puede guardad referencias a metodos que reciban dos int
y regresen un int.
*/

using System;

public class DelegateBasico
{
    public delegate int Operacion(int a, int b);

    public static int Sumar(int a, int b)
    {
        return a + b;
    }
}
