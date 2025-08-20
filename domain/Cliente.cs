namespace Domain;

// Entidad de dominio que representa a un cliente
public class Cliente
{
    public long ClienteId { get; set; }          //Id del cliente
    public string Nombre { get; set; } = null!;   // Nombre del cliente
    public string Apellido { get; set; } = null!; // Apellido del cliente
    public string Email { get; set; } = null!;    // Email de contacto
    public string Telefono { get; set; } = null!; // Teléfono de contacto
    public string Direccion { get; set; } = null!;// Dirección

    // Relación con pedidos (navegación). No usada directamente por el flujo de consola.
    public ICollection<Pedido> pedidos {get; set;} = new List<Pedido>();

    public Cliente() {}

    // Ctor de conveniencia para semillas simples
    public Cliente(long clienteId, string nombre)
    {
        ClienteId = clienteId;
        Nombre = nombre;
        Apellido = string.Empty;
        Email = string.Empty;
        Telefono = string.Empty;
        Direccion = string.Empty;
    }
}
