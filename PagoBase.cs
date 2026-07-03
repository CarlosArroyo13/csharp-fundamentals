// Clases abstractas no pueden instanciarse
// Metodo abstracto: Las clases hijas ESTÁN obligadas a implementarlo
using System;
public abstract class PagoBase
{
  public decimal Monto { get; set; }
  public abstract void ProcesarPago(); // Estas clases no tienen implementación. Las clases hijas estan obligadas a implementar y eso se hace gracias al override
}
