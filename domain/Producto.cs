namespace Domain;

public class Producto
{
    public long Id { get; private set; }
    public string Nombre { get; private set; }
    public double Precio { get; private set; }
    public int Stock { get; private set; }

    public Producto(long id, string nombre, double precio, int stock)
    {
        Id = id;
        Nombre = nombre;
        Precio = precio;
        Stock = stock;
    }

    public void DescontarStock(int cantidad)
    {
        Stock -= cantidad;
    }
}
