using System;

public class Configuracion
{
    private static Configuracion instancia;

    private Configuracion() { }

    public static Configuracion GetInstancia()
    {
        if (instancia == null)
        {
            instancia = new Configuracion();
        }
        return instancia;
    }

    public void MostrarMensaje()
    {
        Console.WriteLine("Sistema de pedidos iniciado correctamente.");
    }
}
