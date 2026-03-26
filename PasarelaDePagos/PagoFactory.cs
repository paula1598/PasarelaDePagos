using System;

public class PagoFactory
{
    public static IPagoStrategy CrearPago(string tipo)
    {
        switch (tipo.ToLower())
        {
            case "tarjeta":
                return new PagoTarjeta();
            case "efectivo":
                return new PagoEfectivo();
            case "nequi":
                return new PagoNequi();
            default:
                Console.WriteLine("Método de pago no válido");
                return null;
        }
    }
}
