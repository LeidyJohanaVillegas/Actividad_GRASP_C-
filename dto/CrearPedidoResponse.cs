namespace Dto;

public class CrearPedidoResponse
{
    public long PedidoId { get; set; }
    public double Total { get; set; }

    public CrearPedidoResponse(long pedidoId, double total)
    {
        PedidoId = pedidoId;
        Total = total;
    }

    public override string ToString()
    {
        return $"CrearPedidoResponse{{PedidoId={PedidoId}, Total={Total}}}";
    }
}