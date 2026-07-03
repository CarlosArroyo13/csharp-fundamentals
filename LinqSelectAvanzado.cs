using System;
using System.Collections.Generic;
using System.Linq;

public class LinqSelectManyAvanzado
{
    public static void Ejecutar()
    {
        List<DepartamentoEmpresa> departamentos =
        [
            new DepartamentoEmpresa(
                "Sistemas",
                ["Carlos", "Luis"]
            ),

            new DepartamentoEmpresa(
                "RH",
                ["Ana", "Pedro"]
            )
        ];

        var empleados =
            departamentos.SelectMany(
                d => d.Empleados
            );

        foreach (var empleado in empleados)
        {
            Console.WriteLine(empleado);
        }
    }
}
