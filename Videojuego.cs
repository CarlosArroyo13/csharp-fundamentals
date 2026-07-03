using System;

public class Videojuego
{
    private int vidas;

    public string? Nombre { get; set; }

    public Videojuego(string nombre, int vidasIniciales)
    {
        this.Nombre = nombre;
        vidas = vidasIniciales;
    }

    public void RecibirDanio(int danio)
    {
        vidas -= danio;

        Console.WriteLine($"{Nombre} recibió {danio} de daño");
    }

    public int ObtenerVidas()
    {
        return vidas;
    }
    public bool EstaVivo()
    {
        return vidas > 0;
    }
    public int Curar(int cantidad)
    {
        vidas += cantidad;

        return vidas;
    }

    /*
    Overloading: Ahora tenemos dos metodos con el mismo nombre pero con
    diferentes parametros, esto es funcional para evitar nombres
    innecesarios y codigo mas limpio.
    */
    public int Curar()
    {
        vidas += 10;

        return vidas;
    }
}
