using Domain;

namespace Repository.Impl;

public class InMemoryPedidoRepository : IPedidoRepository
{
    private readonly Dictionary<long, Pedido> _data = new Dictionary<long, Pedido>();

    public Pedido Save(Pedido pedido)
    {
        _data[pedido.Id] = pedido;
        return pedido;
    }

    public Pedido FindById(long id )
    {
        _data.TryGetValue(id, out var pedido);
        return pedido;
    }
}
