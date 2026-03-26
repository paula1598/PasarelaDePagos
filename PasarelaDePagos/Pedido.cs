using System;

public class Pedido
{
    private IPagoStrategy metodoPago;

    public void SetMetodoPago(IPagoStrategy metodoPago)
    {
        this.metodoPago = metodoPago;
    }

    public void ProcesarPago(double monto)
    {
        if (metodoPago == null)
        {
            Console.WriteLine("No se ha seleccionado un método de pago.");
        }
        else
        {
            metodoPago.Pagar(monto);
        }
    }
}
