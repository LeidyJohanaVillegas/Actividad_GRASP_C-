using Domain;
using Data;
using Microsoft.EntityFrameworkCore;

namespace Repository.Impl;

// Implementación de repositorio de Cliente con Entity Framework Core
public class EfClienteRepository : IClienteRepository
{
    private readonly PedidosDbContext _db;

    public EfClienteRepository(PedidosDbContext db)
    {
        _db = db;
    }

    // Semilla de clientes iniciales si no existen
    public void Seed(params Cliente[] clientes)
    {
        foreach (var cliente in clientes)
        {
            if (!_db.Clientes.Any(c => c.ClienteId == cliente.ClienteId))
            {
                _db.Clientes.Add(cliente);
            }
        }
        _db.SaveChanges();
    }

    // Busca un cliente por ID (o null si no existe)
    public Cliente? FindById(long id)
    {
        return _db.Clientes.FirstOrDefault(c => c.ClienteId == id);
    }
}