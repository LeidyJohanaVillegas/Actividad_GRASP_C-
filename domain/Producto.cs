using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Domain;

public class Producto
{
	public long ProductoId { get; set; }
	public string Nombre { get; set; } = null!;
	public string Descripcion { get; set; } = null!;
	public decimal Precio { get; set; }
	public int Stock { get; set; }

	public int CategoriaId { get; set; }
	public Categoria Categoria { get; set; } = null!;

	// Navegación inversa: detalles de pedidos que incluyen este producto
	public ICollection<DetallePedido> DetallesPedido { get; set; } = new List<DetallePedido>();

	public Producto() {}

	// Ctor de conveniencia para semillas simples
	public Producto(long id, string nombre, double precio, int stock)
	{
		ProductoId = id;
		Nombre = nombre;
		Precio = (decimal)precio;
		Stock = stock;
	}

	// Descuenta unidades del stock al agregar al pedido
	public void DescontarStock(int cantidad)
	{
		Stock -= cantidad;
	}
}
