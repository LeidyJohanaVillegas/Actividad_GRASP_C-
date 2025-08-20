using Domain;
using Data;
using Microsoft.EntityFrameworkCore;

namespace Repository.Impl;

// Implementación de repositorio de Producto con Entity Framework Core
public class EfProductoRepository : IProductoRepository
{
    private readonly PedidosDbContext _db;

    public EfProductoRepository(PedidosDbContext db)
    {
        _db = db;
    }

    // Semilla de productos iniciales si no existen
    public void Seed(params Producto[] productos)
    {
        foreach (var producto in productos)
        {
            if (!_db.Productos.Any(p => p.ProductoId == producto.ProductoId))
            {
                _db.Productos.Add(producto);
            }
        }
        _db.SaveChanges();
    }

    // Busca un producto por ID (o null si no existe)
    public Producto? FindById(long id)
    {
        return _db.Productos.FirstOrDefault(p => p.ProductoId == id);
    }

    // Guarda cambios de un producto
    public void Save(Producto producto)
    {
        _db.Productos.Update(producto);
        _db.SaveChanges();
    }
}

