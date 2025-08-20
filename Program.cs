using Controller;
using Domain;
using Dto;
using Service;
using Repository.Impl;


public class Program
{
    public static void Main(string[] args)
    {
        // Semilla de datos
        var clienteRepo = new InMemoryClienteRepository();
        var productoRepo = new InMemoryProductoRepository();
        var pedidoRepo = new InMemoryPedidoRepository();

        clienteRepo.Seed(new Cliente(1L, "Ana"), new Cliente(2L, "Luis"));
        productoRepo.Seed(
            new Producto(10L, "Teclado", 25.0, 5),
            new Producto(11L, "Mouse", 15.0, 10),
            new Producto(12L, "Monitor", 150.0, 3)
        );

        // Wiring manual
        var service = new PedidoService(clienteRepo, productoRepo, pedidoRepo);
        var controller = new PedidoController(service);

        try
        {
            Console.Clear();
            Console.WriteLine("==============================================================");
            Console.WriteLine("===================== Sistema de Pedidos =====================");
            Console.WriteLine("==============================================================");


            Cliente cliente = null;

            // Pedir ID cliente hasta que sea válido
            while (cliente == null)
            {
                Console.Write("Ingrese ID del cliente: ");
                var input = Console.ReadLine();

                if (!long.TryParse(input, out var clienteId))
                {
                    Console.WriteLine("==============================================================");
                    Console.WriteLine("❌ ID inválido. Intente nuevamente.");
                    Console.WriteLine("==============================================================");
                    continue;
                }

                cliente = clienteRepo.FindById(clienteId);

                if (cliente == null)
                {
                    Console.WriteLine("==============================================================");
                    Console.WriteLine($"❌ Cliente con ID {clienteId} no existe. Intente nuevamente.");
                    Console.WriteLine("==============================================================");
                }
                else
                {
                    Console.WriteLine("==============================================================");
                    Console.WriteLine($"🧾 Cliente encontrado: {cliente.Nombre} (ID: {cliente.Id})");
                    Console.WriteLine("==============================================================");
                }
            }

            var items = new List<CrearPedidoRequest.Item>();
            int index = 1;

            while (true)
            {
                long productoId;
                Producto producto = null;

                // Pedir producto válido
                while (true)
                {
                    Console.WriteLine("==============================================================");
                    Console.Write($"Producto {index} - ID: ");
                    Console.WriteLine("==============================================================");
                    if (!long.TryParse(Console.ReadLine(), out productoId))
                    {
                        Console.WriteLine("==============================================================");
                        Console.WriteLine("❌ ID de producto inválido. Intente nuevamente.");
                        Console.WriteLine("==============================================================");
                        continue;
                    }

                    producto = productoRepo.FindById(productoId);
                    if (producto == null)
                    {
                        Console.WriteLine("==============================================================");
                        Console.WriteLine($"❌ Producto con ID {productoId} no existe. Intente nuevamente.");
                        Console.WriteLine("==============================================================");
                        continue;
                    }
                    Console.WriteLine("==============================================================");
                    Console.WriteLine($"📦 Producto encontrado: {producto.Nombre} - Precio: ${producto.Precio} - Stock: {producto.Stock}");
                    Console.WriteLine("==============================================================");
                    break;
                }

                int cantidad;

                // Pedir cantidad válida
                while (true)
                {
                    Console.WriteLine("==============================================================");
                    Console.Write($"Producto {index} - Cantidad: ");
                    if (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
                    {
                        Console.WriteLine("==============================================================");
                        Console.WriteLine("❌ Cantidad inválida. Intente nuevamente.");
                        Console.WriteLine("==============================================================");
                        continue;
                    }

                    if (cantidad > producto.Stock)
                    {
                        Console.WriteLine("==============================================================");
                        Console.WriteLine($"❌ Stock insuficiente. Solo hay {producto.Stock} unidades.");
                        Console.WriteLine("==============================================================");
                        continue;
                    }

                    break;
                }

                items.Add(new CrearPedidoRequest.Item(productoId, cantidad));
                index++;

                // Preguntar si desea agregar más productos
                Console.WriteLine("==============================================================");
                Console.Write("¿Desea agregar otro producto? (s/n): ");
                var respuesta = Console.ReadLine().Trim().ToLower();

                if (respuesta != "s" && respuesta != "si")
                {
                    break;
                }
            }

            if (items.Count == 0)
            {
                Console.WriteLine("==============================================================");
                Console.WriteLine("❌ No se agregó ningún producto. Terminando proceso.");
                Console.WriteLine("==============================================================");
                return;
            }

            // Crear pedido
            var request = new CrearPedidoRequest(cliente.Id, items);
            var response = controller.CrearPedido(request);

            Console.WriteLine($"\n✅ Pedido creado exitosamente!");
            Console.WriteLine($"🆔 ID Pedido: {response.PedidoId}");
            Console.WriteLine($"👤 Cliente: {cliente.Nombre} (ID: {cliente.Id})");
            Console.WriteLine($"💵 Total: ${response.Total:F2}");

            // 👉 Mostrar detalle del pedido
            Console.WriteLine("\n📋 Detalle del pedido:");
            Console.WriteLine("-------------------------------------------");

            foreach (var item in items)
            {
                var producto = productoRepo.FindById(item.ProductoId);
                var subtotal = producto.Precio * item.Cantidad;

                Console.WriteLine($"🆔 Producto ID: {producto.Id}");
                Console.WriteLine($"📦 Nombre: {producto.Nombre}");
                Console.WriteLine($"💲 Precio unitario: ${producto.Precio:F2}");
                Console.WriteLine($"🔢 Cantidad: {item.Cantidad}");
                Console.WriteLine($"💵 Subtotal: ${subtotal:F2}");
                Console.WriteLine("-------------------------------------------");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
        }
    }
}