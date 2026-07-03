/*
El record automaticamente genera:
✔ propiedades
✔ constructor
✔ ToString()
✔ Equals()
✔ GetHashCode()
✔ comparación por datos
*/
using System;

public record UsuarioResponseRecord(
    int Id,
    string Nombre,
    string Email,
    int Edad,
    DateTime FechaRegistro
);
