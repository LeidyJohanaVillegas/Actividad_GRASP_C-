namespace Domain
{
    public class Categoria
    {
        public int CategoriaId { get; set; }
        public string Nombre { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
    
        // Relaciones
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}