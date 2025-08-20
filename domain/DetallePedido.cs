namespace Domain;

public class DetallePedido
{
    public Producto Producto { get; private set; }
    public int Cantidad { get; private set; }
    public double PrecioUnitario { get; private set; }

    public DetallePedido(Producto producto, int cantidad, double precioUnitario)
    {
        Producto = producto;
        Cantidad = cantidad;
        PrecioUnitario = precioUnitario;
    }
}
