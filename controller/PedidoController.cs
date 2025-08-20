using Dto;
using Service;

namespace Controller;

// Controlador simple (pensado para ser reemplazado por un controlador HTTP en un futuro)
public class PedidoController
{
    private readonly PedidoService _servicio;

    public PedidoController(PedidoService servicio)
    {
        _servicio = servicio;
    }

    // Endpoint de creación de pedido (sin HTTP): delega al servicio
    public CrearPedidoResponse CrearPedido(CrearPedidoRequest request)
    {
        return _servicio.CrearPedido(request);
    }
}
