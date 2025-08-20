using Dto;
using Domain;
using Repository;

namespace Service;

// Servicio de dominio para la creación de pedidos
public class PedidoService
{
    private readonly IClienteRepository _clienteRepo;
    private readonly IProductoRepository _productoRepo;
    private readonly IPedidoRepository _pedidoRepo;

    public PedidoService(
        IClienteRepository clienteRepo,
        IProductoRepository productoRepo,
        IPedidoRepository pedidoRepo)
    {
        _clienteRepo = clienteRepo;
        _productoRepo = productoRepo;
        _pedidoRepo = pedidoRepo;
    }

    // Crea un pedido a partir del request con validaciones de existencia y stock
    public CrearPedidoResponse CrearPedido(CrearPedidoRequest req)
    {
        var cliente = _clienteRepo.FindById(req.ClienteId)
            ?? throw new ArgumentException($"Cliente no existe: {req.ClienteId}");

        var pedido = new Pedido(cliente);

        foreach (var item in req.Items)
        {
            var producto = _productoRepo.FindById(item.ProductoId)
                ?? throw new ArgumentException($"Producto no existe: {item.ProductoId}");

            if (producto.Stock < item.Cantidad)
            {
                throw new InvalidOperationException($"Stock insuficiente para producto {producto.ProductoId}");
            }

            pedido.AgregarDetalle(producto, item.Cantidad, producto.Precio);
            producto.DescontarStock(item.Cantidad);
            _productoRepo.Save(producto);
        }

        var guardado = _pedidoRepo.Save(pedido);
        return new CrearPedidoResponse(guardado.PedidoId, (double)guardado.CalcularTotal());
    }
}
