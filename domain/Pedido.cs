namespace Domain;

public class Pedido
{
    private static long _secuencia = 1;
    public long Id { get; private set; }
    public Cliente Cliente { get; private set; }
    private readonly List<DetallePedido> _detalles = new List<DetallePedido>();

    public Pedido(Cliente cliente)
    {
        Id = _secuencia++;
        Cliente = cliente;
    }

    // GRASP Creator: Pedido crea sus DetallePedido
    public void AgregarDetalle(Producto producto, int cantidad, double precioUnitario)
    {
        _detalles.Add(new DetallePedido(producto, cantidad, precioUnitario));
    }

    // GRASP Information Expert: Pedido calcula su total
    public double CalcularTotal()
    {
        return _detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
    }

    public IReadOnlyList<DetallePedido> Detalles => _detalles.AsReadOnly();
}
