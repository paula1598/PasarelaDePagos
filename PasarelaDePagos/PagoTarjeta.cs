using System;

public class PagoTarjeta : IPagoStrategy
{
    public void Pagar(double monto)
    {
        Console.WriteLine($"Pagando con tarjeta: ${monto}");
    }
}
