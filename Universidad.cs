using System;
using System.Collections.Generic;
public class Universidad
{
    private List<Estudiante> estudiantes;

    public Universidad(List<Estudiante> estudiantes)
    {
        this.estudiantes = estudiantes;
    }

    public void MostrarEstudiantes()
    {
        foreach (Estudiante estudiante in estudiantes)
        {
            Console.WriteLine(estudiante.Nombre);
        }
    }
}
