using Domain;

namespace Repository.Impl;

public class InMemoryClienteRepository : IClienteRepository
{
    private readonly Dictionary<long, Cliente> _data = new Dictionary<long, Cliente>();

    public void Seed(params Cliente[] clientes)
    {
        foreach (var cliente in clientes)
            _data[cliente.Id] = cliente;
    }

    public Cliente FindById(long id)
    {
        _data.TryGetValue(id, out var cliente);
        return cliente;
    }
}