using Domain;

namespace Repository;

// Repositorio de acceso a datos de Cliente
public interface IClienteRepository
{
    // Busca un cliente por su ID. Devuelve null si no existe.
    Cliente? FindById(long id);
}
