using System;
using System.Collections.Generic;
using System.Linq;

public class LinqJoin
{
    public static void Ejecutar()
    {
        List<Empleado2> empleados =
        [
            new Empleado2(1, "Carlos", 1),
            new Empleado2(2, "Ana", 2),
            new Empleado2(3, "Luis", 1)
        ];

        List<Departamento> departamentos =
        [
            new Departamento(1, "Sistemas"),
            new Departamento(2, "RH")
        ];

        var resultado =
            empleados.Join(
                departamentos,
                empleado => empleado.DepartamentoId,
                departamento => departamento.Id,
                (empleado, departamento) => new
                {
                    empleado.Nombre,
                    Departamento = departamento.Nombre
                }
            ); // Join funciona como un inner join, y esto solo regresa coincidencias por lo cual si una coincidencia no existe entonces no regresa valor

        foreach (var item in resultado)
        {
            Console.WriteLine(
                $"{item.Nombre} - {item.Departamento}"
            );
        }
    }
}
