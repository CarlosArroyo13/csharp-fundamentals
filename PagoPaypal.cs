using System;
public class PagoPaypal : PagoBase
{
    public override void ProcesarPago()
    {
        Console.WriteLine($"Procesando pago con PayPal: {Monto}");
    }
}
