using Domain;

namespace Repository;

public interface IProductoRepository
{
    Producto FindById(long id);
    void Save(Producto producto);
}
