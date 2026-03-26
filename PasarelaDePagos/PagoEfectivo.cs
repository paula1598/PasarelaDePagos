using System;

public class PagoEfectivo : IPagoStrategy
{
    public void Pagar(double monto)
    {
        Console.WriteLine($"Pagando en efectivo: ${monto}");
    }
}
