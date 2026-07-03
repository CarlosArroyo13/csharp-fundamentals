/*
Aqui tenemos un metodo override con sealed,
donde si se puede sobreescribir solo una unica vez,
pero a partir de aqui los siguientes override no
aplicarian. por lo cual, solo bloquea las futuras
sobreescrituras del método.
*/
// using System;

// public class GerenteSealed : EmpleadoSealed
// {
//     public sealed override void Trabajar()
//     {
//         Console.WriteLine("Gerente administrando");
//     }
// }
