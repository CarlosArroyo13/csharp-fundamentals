// Generic T:new(), T debe tener constructor vacio
public class FabricaGenerica<T>
    where T : new()
{
    public T Crear()
    {
        return new T();
    }
}
