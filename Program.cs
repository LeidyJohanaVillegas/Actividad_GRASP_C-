using Controller;
using Domain;
using Dto;
using Service;
using Repository.Impl;
using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using Npgsql;
using Pomelo.EntityFrameworkCore.MySql;

public class Program
{
	public static void Main(string[] args)
	{
		// Cargar configuración
		var configuration = new ConfigurationBuilder()
			.SetBasePath(Directory.GetCurrentDirectory())
			.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
			.Build();

		// Intentar PostgreSQL (MySQL comentado por solicitud)
		PedidosDbContext CreateDbContext()
		{
			/*
			// MySQL (comentado)
			try
			{
				var mysqlCs = configuration.GetConnectionString("MySqlDB");
				var mysqlOptions = new DbContextOptionsBuilder<PedidosDbContext>()
					.UseMySql(mysqlCs, ServerVersion.AutoDetect(mysqlCs))
					.Options;
				var ctxMysql = new PedidosDbContext(mysqlOptions);
				ctxMysql.Database.EnsureCreated();
				Console.WriteLine("Base de datos conectada: MySQL");
				return ctxMysql;
			}
			catch (Exception)
			{
			}
			*/

			// PostgreSQL directo
			// Usar exclusivamente appsettings.json (ConnectionStrings:PostgresDB)
			var pgCsBase = configuration.GetConnectionString("PostgresDB");
			var csb = new NpgsqlConnectionStringBuilder(pgCsBase);

			var finalPgCs = csb.ConnectionString;
			Console.WriteLine($"Intentando conectar a PostgreSQL → Host={csb.Host}; Port={csb.Port}; Database={csb.Database}; User={csb.Username}");
			var pgOptions = new DbContextOptionsBuilder<PedidosDbContext>()
				.UseNpgsql(finalPgCs)
				.Options;
			var ctx = new PedidosDbContext(pgOptions);
			try
			{
				ctx.Database.EnsureCreated();
				Console.WriteLine("Base de datos conectada: PostgreSQL");
				return ctx;
			}
			catch (PostgresException pex) when (pex.SqlState == "28P01")
			{
				Console.WriteLine("❌ Autenticación fallida en PostgreSQL (SqlState 28P01). Verifica usuario/contraseña.");
				Console.WriteLine($"Intentado: Host={csb.Host}; Port={csb.Port}; Database={csb.Database}; User={csb.Username}");
				throw;
			}
		}

		// Modo prueba de conexión: si se pasa "--dbtest" como argumento, solo probar y salir
		if (args.Any(a => string.Equals(a, "--dbtest", StringComparison.OrdinalIgnoreCase)))
		{

			using var testContext = CreateDbContext();
			Console.WriteLine("Prueba de conexión completada.");
			return;
		}

		using var dbContext = CreateDbContext();

		// Repositorios EF Core
		var clienteRepo = new EfClienteRepository(dbContext);
		var pedidoRepo = new EfPedidoRepository(dbContext);
		var productoRepo = new EfProductoRepository(dbContext);

		// Wiring manual (controlador y servicio). Ideal para futuro: API HTTP
		var service = new PedidoService(clienteRepo, productoRepo, pedidoRepo);
		var controller = new PedidoController(service);

		try
		{
			Console.Clear();
			Console.WriteLine("==============================================================");
			Console.WriteLine("===================== Sistema de Pedidos =====================");
			Console.WriteLine("==============================================================");

			Cliente? cliente = null;

			// Pedir ID cliente hasta que sea válido
			while (cliente == null)
			{
				Console.Write("Ingrese ID del cliente: ");
				var input = Console.ReadLine();

				if (!long.TryParse(input, out var clienteId))
				{
					Console.WriteLine("❌ ID inválido. Intente nuevamente.");
					Console.Clear();
					continue;
				}

				cliente = clienteRepo.FindById(clienteId);

				if (cliente == null)
				{
					Console.WriteLine($"❌ Cliente con ID {clienteId} no existe. Intente nuevamente.");
					Console.Clear();
					continue;
				}
				else
				{
					Console.WriteLine($"🧾 Cliente encontrado: {cliente.Nombre} (ID: {cliente.ClienteId})");
					Console.Clear();
					break;
				}
			}

			var items = new List<CrearPedidoRequest.Item>();
			int index = 1;

			while (true)
			{
				long productoId;
				Producto? producto = null;

				// Pedir producto válido
				while (true)
				{
					Console.Write($"Producto {index} - ID: ");
					if (!long.TryParse(Console.ReadLine(), out productoId))
					{
						Console.WriteLine("❌ ID de producto inválido. Intente nuevamente.");
						continue;
					}

					producto = productoRepo.FindById(productoId);
					if (producto == null)
					{
						Console.WriteLine($"❌ Producto con ID {productoId} no existe. Intente nuevamente.");
						continue;
					}
					Console.WriteLine($"📦 Producto encontrado: {producto.Nombre} - Precio: ${producto.Precio} - Stock: {producto.Stock}");
					break;
				}

				int cantidad;

				// Pedir cantidad válida
				while (true)
				{
					Console.Write($"Producto {index} - Cantidad: ");
					if (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
					{
						Console.WriteLine("❌ Cantidad inválida. Intente nuevamente.");
						continue;
					}

					if (cantidad > producto!.Stock)
					{
						Console.WriteLine($"❌ Stock insuficiente. Solo hay {producto.Stock} unidades.");
						continue;
					}
					if (cantidad < producto!.Stock)
					{
						break;
					}

					break;
				}

				items.Add(new CrearPedidoRequest.Item(productoId, cantidad));
				index++;

				// Preguntar si desea agregar más productos
				Console.WriteLine("==============================================================");
				Console.Write("¿Desea agregar otro producto? (s/n): ");
				var respuesta = (Console.ReadLine() ?? string.Empty).Trim().ToLower();

				if (respuesta != "s" && respuesta != "si")
				{
					break;
				}
			}

			if (items.Count == 0)
			{
				Console.Write("❌ No se agregó ningún producto. Terminando proceso.");
				Console.WriteLine("==============================================================");
				return;
			}

			// Crear pedido
			Console.Clear();
			var request = new CrearPedidoRequest(cliente!.ClienteId, items);
			var response = controller.CrearPedido(request);

			Console.Clear();
			Console.WriteLine("==============================================================");
			Console.WriteLine($"\n✅ Pedido creado exitosamente!");
			Console.WriteLine("==============================================================");

			Console.WriteLine($"🆔 ID Pedido: {response.PedidoId}");
			Console.WriteLine($"👤 Cliente: {cliente.Nombre} (ID: {cliente.ClienteId})");
			Console.WriteLine($"💵 Total: ${response.Total:F2}");

			// Mostrar detalle del pedido
			Console.Clear();
			Console.WriteLine("==============================================================");
			Console.WriteLine("\n📋 Detalle del pedido:");
			Console.WriteLine("==============================================================");

			foreach (var item in items)
			{
				var producto = productoRepo.FindById(item.ProductoId)!;
				var subtotal = producto.Precio * item.Cantidad;

				Console.WriteLine($"🆔 Producto ID: {producto.ProductoId}");
				Console.WriteLine($"📦 Nombre: {producto.Nombre}");
				Console.WriteLine($"💲 Precio unitario: ${producto.Precio:F2}");
				Console.WriteLine($"🔢 Cantidad: {item.Cantidad}");
				Console.WriteLine($"💵 Subtotal: ${subtotal:F2}");
				Console.WriteLine("==============================================================");
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine($"❌ Error: {ex.Message}");
			var inner = ex.InnerException;
			while (inner != null)
			{
				Console.WriteLine($"➡️  Inner: {inner.Message}");
				inner = inner.InnerException;
			}
			Console.WriteLine("==============================================================");
		}
	}
}