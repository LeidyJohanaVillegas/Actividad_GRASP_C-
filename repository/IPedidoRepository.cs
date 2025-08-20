using Domain;

namespace Repository;

public interface IPedidoRepository
{
    Pedido Save(Pedido pedido);
    Pedido FindById(long id);
}