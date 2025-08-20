namespace Dto;

// DTO de entrada para crear un pedido desde el frontend
public class CrearPedidoRequest
{
    public long ClienteId { get; set; }                 // ID del cliente
    public List<Item> Items { get; set; } = new List<Item>(); // Lista de productos

    public class Item
    {
        public long ProductoId { get; set; } // ID del producto
        public int Cantidad { get; set; }    // Unidades a comprar

        public Item(long productoId, int cantidad)
        {
            ProductoId = productoId;
            Cantidad = cantidad;
        }
    }

    public CrearPedidoRequest(long clienteId, List<Item> items)
    {
        ClienteId = clienteId;
        Items = items;
    }
}