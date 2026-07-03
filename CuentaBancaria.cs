/*
La propiedad saldo al ser privada nadie desde afuera puede acceder
a ella, es decir, no se puede hacer cuenta1.saldo, esto es
encapsulación.
*/

using System;

public class CuentaBancaria
{
    private decimal saldo;

    // public string? Titular { get; set; }
    public string? Titular {get; private set;} // Aquí solo la clase puede modificar.

    public decimal Saldo
    {
        get
        {
            return saldo;
        }

        set
        {
            if (value >= 0)
            {
                saldo = value;
            }
            else
            {
                Console.WriteLine("El saldo no puede ser negativo");
            }
        }
    }

    public CuentaBancaria(string titular, decimal saldoInicial)
    {
        this.Titular = titular;
        this.Saldo = saldoInicial;
    }

    public void MostrarCuenta()
    {
        Console.WriteLine($"Titular: {Titular}");
        Console.WriteLine($"Saldo: {Saldo}");
    }
    public void Depositar(decimal monto)
    {
        if (monto > 0)
        {
            saldo += monto;

            Console.WriteLine($"Depósito realizado: {monto}");
        }
        else
        {
            Console.WriteLine("El monto debe ser mayor a 0");
        }
    }
}
