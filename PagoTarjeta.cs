using System;
public class PagoTarjeta : PagoBase
{
    public override void ProcesarPago()
    {
        Console.WriteLine($"Procesando pago con tarjeta: {Monto}");
    }
}
