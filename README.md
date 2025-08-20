# Sistema de Pedidos - Patrones GRASP (C#)

Este proyecto implementa un sistema de gestión de pedidos utilizando los patrones GRASP en C#.

## Estructura del Proyecto

```
Actividad_clase_Grasp_CSharp/
├── Dto/                           # Data Transfer Objects
│   ├── CrearPedidoRequest.cs      # DTO para solicitudes de pedidos
│   └── CrearPedidoResponse.cs     # DTO para respuestas de pedidos
├── Domain/                        # Capa de Dominio
│   ├── Cliente.cs                # Entidad Cliente
│   ├── Categoria.cs              # Entidad Categoria
│   ├── Producto.cs               # Entidad Producto
│   ├── DetallePedido.cs          # Entidad DetallePedido
│   └── Pedido.cs                 # Entidad Pedido (con patrones GRASP)
├── Data/
│   └── PedidosDbContext.cs       # DbContext EF Core (MySQL / PostgreSQL)
├── Repository/                    # Capa de Repositorios
│   ├── IClienteRepository.cs     # Interfaz repositorio clientes
│   ├── IProductoRepository.cs    # Interfaz repositorio productos
│   ├── IPedidoRepository.cs      # Interfaz repositorio pedidos
│   └── Impl/                     # Implementaciones EF Core
│       ├── EfClienteRepository.cs
│       ├── EfProductoRepository.cs
│       └── EfPedidoRepository.cs
├── Service/                       # Capa de Servicios
│   └── PedidoService.cs          # Caso de uso crear pedido
├── Controller/                    # Capa de Controladores
│   └── PedidoController.cs       # GRASP Controller (interfaz futura HTTP)
├── database/
│   └── ddl/
│       ├── mysql_ddl.sql         # Script DDL MySQL
│       └── postgres_ddl.sql      # Script DDL PostgreSQL
├── Program.cs                    # Punto de entrada (failover MySQL→PostgreSQL)
├── appsettings.json              # Cadenas de conexión
├── Actividad_clase_Grasp_CSharp.csproj
└── README.md                     # Este archivo
```

## Patrones GRASP Implementados

### 1. **Creator (Creador)**
- **Clase**: `Pedido`
- **Responsabilidad**: Crear instancias de `DetallePedido`
- **Implementación**: El método `AgregarDetalle()` crea nuevos objetos `DetallePedido`

### 2. **Information Expert (Experto en Información)**
- **Clase**: `Pedido`
- **Responsabilidad**: Calcular el total del pedido
- **Implementación**: El método `CalcularTotal()` accede a los detalles del pedido para calcular el total

### 3. **Controller (Controlador)**
- **Clase**: `PedidoController`
- **Responsabilidad**: Manejar eventos del sistema y coordinar casos de uso
- **Implementación**: Delega la lógica de negocio al `PedidoService`

## Cómo Ejecutar

```bash
dotnet restore
dotnet build
dotnet run
```

## Requisitos

- .NET 8.0 o superior
- Visual Studio 2022 o VS Code
- MySQL o PostgreSQL en local (el programa intenta MySQL y si falla usa PostgreSQL)

## Base de Datos y DDL

- Fallover automático: la app intenta conectarse primero a MySQL y si ocurre cualquier error de conexión, cae a PostgreSQL.
- Cadenas de conexión en `appsettings.json`:

  - MySQL: "MySqlDB": `server=localhost; database=pedidos; user=root; password=123456`
  - PostgreSQL: "PostgresDB": `Host=localhost;Port=5432;Database=pedidos;Username=postgres;Password=postgres`

- Scripts DDL (comentados en español) en `database/ddl/`:
  - `mysql_ddl.sql`
  - `postgres_ddl.sql`

Puedes ejecutar estos scripts si prefieres crear las tablas manualmente. Si no, la app creará el esquema automáticamente con EF Core al iniciar (EnsureCreated).

## Ejemplo de Uso

El programa demo crea un pedido con:
- Cliente: Ana (ID: 1)
- Productos: 
  - Teclado (ID: 10, Precio: $25, Stock: 5)
  - Mouse (ID: 11, Precio: $15, Stock: 10)
- Cantidades: 2 teclados + 1 mouse

El resultado muestra el ID del pedido creado y el total calculado.

## Integración con Frontend

- Endpoints sugeridos (a implementar con Web API/Minimal API):
  - POST `/pedidos` con body `CrearPedidoRequest` → devuelve `CrearPedidoResponse`.
- El servicio `PedidoService` encapsula la lógica de negocio y los repositorios EF acceden a la base.
- Si deseas, puedo agregar una Web API con Swagger para consumir desde un frontend (Angular/React/Vue).

## Características C#

- Uso de namespaces para organización
- Tipado fuerte con nullable reference types
- Properties con getters/setters apropiados
- LINQ para operaciones de colecciones
- Pattern matching con null-coalescing operator (??)
- Top-level statements (C# 9.0+)
- Implicit usings (C# 10.0+)
- File-scoped namespaces (C# 10.0+)

## Arquitectura

El proyecto sigue una arquitectura en capas:

1. **DTOs**: Objetos de transferencia de datos entre capas
2. **Domain**: Entidades del dominio de negocio
3. **Repository**: Abstracción para acceso a datos
4. **Service**: Lógica de casos de uso
5. **Controller**: Manejo de eventos del sistema
