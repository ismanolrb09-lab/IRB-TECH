-- IRB TECH
-- Proyecto final ISW-123-50

-- 1. Crear y usar la base de datos
CREATE DATABASE IRBTech;
GO

USE IRBTech;
GO

-- 2. Tablas

-- Usuarios del login
CREATE TABLE Usuarios (
    Id             INT IDENTITY(1,1) PRIMARY KEY,
    Usuario        VARCHAR(30) NOT NULL UNIQUE,
    Clave          VARCHAR(50) NOT NULL,
    NombreCompleto VARCHAR(80) NOT NULL
);

-- Clientes (la cedula no se puede repetir)
CREATE TABLE Clientes (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Cedula   VARCHAR(11) NOT NULL UNIQUE,
    Nombre   VARCHAR(60) NOT NULL,
    Telefono VARCHAR(10)
);

-- Equipos (el IMEI es la llave primaria)
-- Condicion: 0 = Nuevo, 1 = Usado
-- Estado:    0 = Disponible, 1 = Vendido, 2 = EnGarantia, 3 = Devuelto
CREATE TABLE Equipos (
    Imei           VARCHAR(15) PRIMARY KEY,
    Marca          VARCHAR(30) NOT NULL,
    Modelo         VARCHAR(40) NOT NULL,
    Condicion      TINYINT NOT NULL,
    Almacenamiento INT NOT NULL,
    Precio         DECIMAL(12,2) NOT NULL,
    Estado         TINYINT NOT NULL DEFAULT 0
);

-- Ventas (una por factura)
-- TipoPago: 0 = Contado, 1 = Tarjeta, 2 = Financiado
CREATE TABLE Ventas (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    ClienteId INT NOT NULL,
    Fecha     DATETIME NOT NULL,
    TipoPago  TINYINT NOT NULL,
    Subtotal  DECIMAL(12,2) NOT NULL,
    Descuento DECIMAL(12,2) NOT NULL,
    Itbis     DECIMAL(12,2) NOT NULL,
    Total     DECIMAL(12,2) NOT NULL,
    FOREIGN KEY (ClienteId) REFERENCES Clientes(Id)
);

-- Equipos que se vendieron en cada venta, con la fecha en que vence su garantia
CREATE TABLE VentaDetalle (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    VentaId       INT NOT NULL,
    Imei          VARCHAR(15) NOT NULL,
    PrecioVenta   DECIMAL(12,2) NOT NULL,
    GarantiaHasta DATE NOT NULL,
    FOREIGN KEY (VentaId) REFERENCES Ventas(Id),
    FOREIGN KEY (Imei) REFERENCES Equipos(Imei)
);

-- Bitacora de acciones del sistema
CREATE TABLE Bitacora (
    Id      INT IDENTITY(1,1) PRIMARY KEY,
    Fecha   DATETIME NOT NULL DEFAULT GETDATE(),
    Usuario VARCHAR(30),
    Accion  VARCHAR(40) NOT NULL,
    Detalle VARCHAR(300)
);

-- 3. Usuario para entrar al sistema
INSERT INTO Usuarios (Usuario, Clave, NombreCompleto)
VALUES ('admin', 'Admin123', 'Administrador');

-- 4. Comprobar que se creo
SELECT * FROM Usuarios;