using Domain;
using Microsoft.EntityFrameworkCore;

namespace Data;

// DbContext de la aplicación: configura el modelo y mapea a tablas y relaciones
public class PedidosDbContext : DbContext
{
	public PedidosDbContext(DbContextOptions<PedidosDbContext> options) : base(options) { }

	// DbSets (tablas)
	public DbSet<Cliente> Clientes => Set<Cliente>();
	public DbSet<Categoria> Categorias => Set<Categoria>();
	public DbSet<Producto> Productos => Set<Producto>();
	public DbSet<Pedido> Pedidos => Set<Pedido>();
	public DbSet<DetallePedido> DetallesPedidos => Set<DetallePedido>();

	// Configuración de mapeos: nombres de tablas, claves, tipos y relaciones
	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		// Cliente
		modelBuilder.Entity<Cliente>(entity =>
		{
			entity.ToTable("cliente");
			entity.HasKey(e => e.ClienteId);
			entity.Property(e => e.ClienteId).HasColumnName("clienteid");
			entity.Property(e => e.Nombre).HasMaxLength(50).IsRequired();
			entity.Property(e => e.Nombre).HasColumnName("nombre");
			entity.Property(e => e.Apellido).HasMaxLength(50).IsRequired(false);
			entity.Property(e => e.Apellido).HasColumnName("apellido");
			entity.Property(e => e.Email).HasMaxLength(100).IsRequired(false);
			entity.Property(e => e.Email).HasColumnName("email");
			entity.Property(e => e.Telefono).HasMaxLength(50).IsRequired(false);
			entity.Property(e => e.Telefono).HasColumnName("telefono");
			entity.Property(e => e.Direccion).HasMaxLength(200).IsRequired(false);
			entity.Property(e => e.Direccion).HasColumnName("direccion");
		});

		// Categoria
		modelBuilder.Entity<Categoria>(entity =>
		{
			entity.ToTable("categoria");
			entity.HasKey(e => e.CategoriaId);
			entity.Property(e => e.CategoriaId).HasColumnName("categoriaid");
			entity.Property(e => e.Nombre).HasMaxLength(50).IsRequired();
			entity.Property(e => e.Nombre).HasColumnName("nombre");
			entity.Property(e => e.Descripcion).HasMaxLength(255).IsRequired(false);
			entity.Property(e => e.Descripcion).HasColumnName("descripcion");
		});

		// Producto
		modelBuilder.Entity<Producto>(entity =>
		{
			entity.ToTable("producto");
			entity.HasKey(e => e.ProductoId);
			entity.Property(e => e.ProductoId).HasColumnName("productoid");
			entity.Property(e => e.Nombre).HasMaxLength(100).IsRequired();
			entity.Property(e => e.Nombre).HasColumnName("nombre");
			entity.Property(e => e.Descripcion).IsRequired(false);
			entity.Property(e => e.Descripcion).HasColumnName("descripcion");
			entity.Property(e => e.Precio).HasColumnType("decimal(10,2)").IsRequired();
			entity.Property(e => e.Precio).HasColumnName("precio");
			entity.Property(e => e.Stock).IsRequired();
			entity.Property(e => e.Stock).HasColumnName("stock");
			entity.Property(e => e.CategoriaId).HasColumnName("categoriaid");
			entity.HasOne(e => e.Categoria)
				.WithMany(c => c.Productos)
				.HasForeignKey(e => e.CategoriaId);
		});

		// Pedido
		modelBuilder.Entity<Pedido>(entity =>
		{
			entity.ToTable("pedido");
			entity.HasKey(e => e.PedidoId);
			entity.Property(e => e.PedidoId).HasColumnName("pedidoid");
			entity.Property(e => e.ClienteId).HasColumnName("clienteid");
			entity.Property(e => e.Fecha).IsRequired(false);
			entity.Property(e => e.Fecha).HasColumnName("fecha");
			entity.Property(e => e.Estado).HasMaxLength(20).IsRequired(false);
			entity.Property(e => e.Estado).HasColumnName("estado");
			entity.Property(e => e.MontoTotal).HasColumnType("decimal(10,2)").IsRequired(false);
			entity.Property(e => e.MontoTotal).HasColumnName("montototal");
			entity.Property(e => e.MetodoPago).HasMaxLength(50).IsRequired(false);
			entity.Property(e => e.MetodoPago).HasColumnName("metodopago");
			entity.Property(e => e.DireccionEnvio).HasMaxLength(200).IsRequired(false);
			entity.Property(e => e.DireccionEnvio).HasColumnName("direccionenvio");
			entity.HasOne(e => e.Cliente)
				.WithMany()
				.HasForeignKey(e => e.ClienteId);
		});

		// Detalle_Pedido
		modelBuilder.Entity<DetallePedido>(entity =>
		{
			entity.ToTable("detalle_pedido");
			entity.HasKey(e => e.DetalleId);
			entity.Property(e => e.DetalleId).HasColumnName("detalleid");
			entity.Property(e => e.Cantidad).IsRequired();
			entity.Property(e => e.Cantidad).HasColumnName("cantidad");
			entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(10,2)").IsRequired();
			entity.Property(e => e.PrecioUnitario).HasColumnName("preciounitario");
			entity.Property(e => e.PedidoId).HasColumnName("pedidoid");
			entity.Property(e => e.ProductoId).HasColumnName("productoid");
			entity.HasOne(e => e.Pedido)
				.WithMany()
				.HasForeignKey(e => e.PedidoId);
			entity.HasOne(e => e.Producto)
				.WithMany(p => p.DetallesPedido)
				.HasForeignKey(e => e.ProductoId);
		});
	}
}


