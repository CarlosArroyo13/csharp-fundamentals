// Restricciones
/*
aqui utilizamos el where,
T debe ser Empleado o una clase
hija de Empleado
*/
public class CajaEmpleado<T> where T : Empleado
{
    public T? Valor { get; set; }
}
