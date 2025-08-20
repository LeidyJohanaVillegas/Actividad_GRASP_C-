namespace Domain;

// Entidad de dominio que representa un ítem del pedido
public class DetallePedido
{
	public int DetalleId { get; set; }          // Clave primaria
	public long PedidoId { get; set; }          // FK a Pedido
	public Pedido Pedido { get; set; } = null!; // Navegación a Pedido
	public long ProductoId { get; set; }        // FK a Producto
	public Producto Producto { get; set; } = null!; // Navegación a Producto
	public int Cantidad { get; set; }           // Cantidad pedida
	public decimal PrecioUnitario { get; set; } // Precio por unidad al momento del pedido

	public DetallePedido() {}

	// Ctor de conveniencia para crear el detalle a partir de un producto
	public DetallePedido(Producto producto, int cantidad, decimal precioUnitario)
	{
		Producto = producto;
		ProductoId = producto.ProductoId;
		Cantidad = cantidad;
		PrecioUnitario = precioUnitario;
	}
}
