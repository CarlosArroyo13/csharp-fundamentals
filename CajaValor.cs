// Restricciones par solo heredar de valueType
public class CajaValor<T>
    where T : struct
{
    public T Valor { get; set; }
}
