namespace Dto;

// DTO de salida con información esencial del pedido creado
public class CrearPedidoResponse
{
    public long PedidoId { get; set; } // ID del pedido generado
    public decimal Total { get; set; } // Total calculado

    public CrearPedidoResponse(long pedidoId, double total)
    {
        PedidoId = pedidoId;
        Total = (decimal)total;
    }

    public override string ToString()
    {
        return $"CrearPedidoResponse{{PedidoId={PedidoId}, Total={Total}}}";
    }
}