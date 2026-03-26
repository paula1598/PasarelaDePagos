using System;

public class PagoNequi : IPagoStrategy
{
    public void Pagar(double monto)
    {
        Console.WriteLine($"Pagando con Nequi: ${monto}");
    }
}
