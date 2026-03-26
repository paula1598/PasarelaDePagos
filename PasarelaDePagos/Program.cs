using System;
class Program
{
    static void Main(string[] args)
    {
        // Singleton
        Configuracion config = Configuracion.GetInstancia();
        config.MostrarMensaje();

        Pedido pedido = new Pedido();

        Console.WriteLine("Ingrese el monto del pedido:");
        double monto = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Seleccione método de pago (tarjeta, efectivo, nequi):");
        string tipoPago = Console.ReadLine();

        // Factory
        IPagoStrategy pago = PagoFactory.CrearPago(tipoPago);

        // Strategy
        pedido.SetMetodoPago(pago);

        pedido.ProcesarPago(monto);

        Console.ReadLine();
    }
}