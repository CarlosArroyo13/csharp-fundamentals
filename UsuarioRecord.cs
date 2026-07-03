// Record
/*
Una forma moderna de evitar boilerplates de clases,
evitar escribir constructor, evitar escribir propiedades,
usado en: JSON request, API responses, mensajes, payloads.
al final son clases optimizadas.
Este tipo de clases se escriben cuando se requieren clases
que representen datos mas que comportamiento.
*/
public record UsuarioRecord(string Nombre, int Edad);

