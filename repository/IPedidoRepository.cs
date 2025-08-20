using Domain;

namespace Repository;

// Repositorio de acceso a datos de Pedido
public interface IPedidoRepository
{
    // Guarda un pedido y devuelve la entidad persistida
    Pedido Save(Pedido pedido);
    // Busca un pedido por su ID. Devuelve null si no existe.
    Pedido? FindById(long id);
}