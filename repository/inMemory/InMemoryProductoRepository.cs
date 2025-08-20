using Domain;

namespace Repository.Impl;

public class InMemoryProductoRepository : IProductoRepository
{
    private readonly Dictionary<long, Producto> _data = new Dictionary<long, Producto>();

    public void Seed(params Producto[] productos)
    {
        foreach (var producto in productos)
            _data[producto.Id] = producto;
    }

    public Producto FindById(long id)
    {
        _data.TryGetValue(id, out var producto);
        return producto;
    }

    public void Save(Producto producto)
    {
        _data[producto.Id] = producto;
    }
}

