using Dto;
using Service;

namespace Controller;

public class PedidoController
{
    private readonly PedidoService _servicio;

    public PedidoController(PedidoService servicio)
    {
        _servicio = servicio;
    }

    public CrearPedidoResponse CrearPedido(CrearPedidoRequest request)
    {
        return _servicio.CrearPedido(request);
    }
}
