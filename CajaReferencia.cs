// Restricciones para heredar solo de referencias
public class CajaReferencia<T>
    where T : class
{
    public T? Valor { get; set; }
}
