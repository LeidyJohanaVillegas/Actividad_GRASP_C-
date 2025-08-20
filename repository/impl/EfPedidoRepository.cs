using Domain;
using Data;
using Microsoft.EntityFrameworkCore;

namespace Repository.Impl;

// Implementación de repositorio de Pedido con Entity Framework Core
public class EfPedidoRepository : IPedidoRepository
{
    private readonly PedidosDbContext _db;

    public EfPedidoRepository(PedidosDbContext db)
    {
        _db = db;
    }

    // Guarda un nuevo pedido junto con sus detalles
    public Pedido Save(Pedido pedido)
    {
        // Persistir cabecera
        _db.Pedidos.Add(pedido);
        _db.SaveChanges();

        // Persistir detalles asociados
        foreach (var detalle in pedido.Detalles)
        {
            var entidadDetalle = new DetallePedido
            {
                PedidoId = pedido.PedidoId,
                ProductoId = detalle.ProductoId,
                Cantidad = detalle.Cantidad,
                PrecioUnitario = detalle.PrecioUnitario
            };
            _db.DetallesPedidos.Add(entidadDetalle);
        }
        _db.SaveChanges();

        return pedido;
    }

    // Busca un pedido por ID (o null si no existe)
    public Pedido? FindById(long id )
    {
        return _db.Pedidos
            .Include(p => p.Cliente)
            .FirstOrDefault(p => p.PedidoId == id);
    }
}
