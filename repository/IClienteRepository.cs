using Domain;

namespace Repository;

public interface IClienteRepository
{
    Cliente FindById(long id);
}
