using System;
using System.Collections.Generic;
using System.Linq;

public class LinqGroupBy
{
    public static void Ejecutar()
    {
        List<UsuarioJson> usuarios =
        [
            new UsuarioJson("Carlos", 30, true),
            new UsuarioJson("Ana", 25, true),
            new UsuarioJson("Luis", 30, false),
            new UsuarioJson("Pedro", 25, true)
        ];

        var grupos =
            usuarios.GroupBy(
                u => u.Edad
            ); // Al igual que un GroupBY en SQL este metodo agrupa

        foreach (var grupo in grupos)
        {
            Console.WriteLine(
                $"Edad: {grupo.Key}"
            );

            foreach (var usuario in grupo)
            {
                Console.WriteLine(
                    usuario.Nombre
                );
            }

            Console.WriteLine(); // Espacio null
        }
    }
}
