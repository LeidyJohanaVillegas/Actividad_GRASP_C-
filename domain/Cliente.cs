namespace Domain;

public class Cliente
{
    public long Id { get; private set; }
    public string Nombre { get; private set; }

    public Cliente(long id, string nombre)
    {
        Id = id;
        Nombre = nombre;
    }
}
