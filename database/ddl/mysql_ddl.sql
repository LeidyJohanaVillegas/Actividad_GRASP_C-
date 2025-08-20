-- DDL MySQL para el Sistema de Pedidos
-- Este script crea la base de datos, tablas e índices necesarios

-- Crear base de datos (opcional)
CREATE DATABASE IF NOT EXISTS pedidos CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE pedidos;

-- Tabla Categoria
CREATE TABLE IF NOT EXISTS Categoria (
  CategoriaId INT NOT NULL,
  Nombre VARCHAR(50) NOT NULL,
  Descripcion VARCHAR(255) NULL,
  CONSTRAINT PK_Categoria PRIMARY KEY (CategoriaId)
) ENGINE=InnoDB;

-- Tabla Cliente
CREATE TABLE IF NOT EXISTS Cliente (
  ClienteId BIGINT NOT NULL,
  Nombre VARCHAR(50) NOT NULL,
  Apellido VARCHAR(50) NULL,
  Email VARCHAR(100) NULL,
  Telefono VARCHAR(50) NULL,
  Direccion VARCHAR(200) NULL,
  CONSTRAINT PK_Cliente PRIMARY KEY (ClienteId)
) ENGINE=InnoDB;

-- Tabla Producto
CREATE TABLE IF NOT EXISTS Producto (
  ProductoId BIGINT NOT NULL,
  Nombre VARCHAR(100) NOT NULL,
  Descripcion TEXT NULL,
  Precio DECIMAL(10,2) NOT NULL,
  Stock INT NOT NULL,
  CategoriaId INT NOT NULL,
  CONSTRAINT PK_Producto PRIMARY KEY (ProductoId),
  CONSTRAINT FK_Producto_Categoria
    FOREIGN KEY (CategoriaId) REFERENCES Categoria (CategoriaId)
) ENGINE=InnoDB;

CREATE INDEX IX_Producto_CategoriaId ON Producto (CategoriaId);

-- Tabla Pedido
CREATE TABLE IF NOT EXISTS Pedido (
  PedidoId BIGINT NOT NULL,
  ClienteId BIGINT NOT NULL,
  Fecha DATETIME NULL,
  Estado VARCHAR(20) NULL,
  MontoTotal DECIMAL(10,2) NULL,
  MetodoPago VARCHAR(50) NULL,
  DireccionEnvio VARCHAR(200) NULL,
  CONSTRAINT PK_Pedido PRIMARY KEY (PedidoId),
  CONSTRAINT FK_Pedido_Cliente
    FOREIGN KEY (ClienteId) REFERENCES Cliente (ClienteId)
) ENGINE=InnoDB;

CREATE INDEX IX_Pedido_ClienteId ON Pedido (ClienteId);

-- Tabla Detalle_Pedido
CREATE TABLE IF NOT EXISTS Detalle_Pedido (
  DetalleId INT NOT NULL AUTO_INCREMENT,
  PedidoId BIGINT NOT NULL,
  ProductoId BIGINT NOT NULL,
  Cantidad INT NOT NULL,
  PrecioUnitario DECIMAL(10,2) NOT NULL,
  CONSTRAINT PK_Detalle_Pedido PRIMARY KEY (DetalleId),
  CONSTRAINT FK_Detalle_Pedido_Pedido
    FOREIGN KEY (PedidoId) REFERENCES Pedido (PedidoId),
  CONSTRAINT FK_Detalle_Pedido_Producto
    FOREIGN KEY (ProductoId) REFERENCES Producto (ProductoId)
) ENGINE=InnoDB;

CREATE INDEX IX_Detalle_Pedido_PedidoId ON Detalle_Pedido (PedidoId);
CREATE INDEX IX_Detalle_Pedido_ProductoId ON Detalle_Pedido (ProductoId);


