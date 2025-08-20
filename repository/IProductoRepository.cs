using Domain;

namespace Repository;

// Repositorio de acceso a datos de Producto
public interface IProductoRepository
{
    // Busca un producto por su ID. Devuelve null si no existe.
    Producto? FindById(long id);
    // Persiste los cambios de un producto
    void Save(Producto producto);
}
