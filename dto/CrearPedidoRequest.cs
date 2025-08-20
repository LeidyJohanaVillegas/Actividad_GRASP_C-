namespace Dto;

public class CrearPedidoRequest
{
    public long ClienteId { get; set; }
    public List<Item> Items { get; set; } = new List<Item>();

    public class Item
    {
        public long ProductoId { get; set; }
        public int Cantidad { get; set; }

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