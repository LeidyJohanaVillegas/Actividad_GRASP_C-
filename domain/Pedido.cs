namespace Domain;

// Entidad de dominio que representa un pedido de compra
public class Pedido
{
	private static long _secuencia = 1;
	private readonly List<DetallePedido> _detalles = new List<DetallePedido>();

	public long PedidoId { get; set; }              // Clave primaria
	public long ClienteId { get; set; }             // FK a Cliente
	public Cliente Cliente { get; set; } = null!;   // Navegación a Cliente
	public DateTime? Fecha { get; set; }            // Fecha del pedido (opcional)
	public string Estado { get; set; } = null!;     // Estado (p.ej., Creado, Pagado)
	public decimal? MontoTotal { get; set; }        // Total calculado (opcional)
	public string MetodoPago { get; set; } = null!; // Método de pago
	public string DireccionEnvio { get; set; } = null!; // Dirección de envío

	public Pedido() {}

	// Ctor de conveniencia. Genera un ID secuencial en memoria para demos
	public Pedido(Cliente cliente)
	{
		PedidoId = _secuencia++;
		Cliente = cliente;
		ClienteId = cliente.ClienteId;
	}

	// Agrega un detalle al pedido (GRASP Creator)
	public void AgregarDetalle(Producto producto, int cantidad, decimal precioUnitario)
	{
		_detalles.Add(new DetallePedido(producto, cantidad, precioUnitario));
	}

	// Calcula el total sumando cantidad * precio unitario de cada detalle
	public decimal CalcularTotal()
	{
		return _detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
	}

	public IReadOnlyList<DetallePedido> Detalles => _detalles.AsReadOnly();
}
