-- Script de la base de datos SoporteTecnico
-- Proyecto: Soporte tecnico para computadoras y laptops

-- Borrar la base de datos y crearla de nuevo
USE master;
DROP DATABASE SoporteTecnico;
CREATE DATABASE SoporteTecnico;
GO
USE SoporteTecnico;

-- Nota: IDENTITY(1,1) es el auto incremento de SQL Server (empieza en 1 y suma 1)

-- Tabla de clientes
-- EsMiembro: 1 = tiene membresia, 0 = no tiene
-- Activo: 1 = activo, 0 = dado de baja
CREATE TABLE Clientes
(
    ClienteId INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100),
    Telefono VARCHAR(20),
    EsMiembro INT,
    Activo INT
);

-- Tabla de equipos (laptops o computadoras de escritorio) de cada cliente
CREATE TABLE Equipos
(
    EquipoId INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    ClienteId INT FOREIGN KEY REFERENCES Clientes(ClienteId),
    Tipo VARCHAR(20),
    Marca VARCHAR(50),
    Modelo VARCHAR(50),
    Activo INT
);

-- Tabla de tecnicos
CREATE TABLE Tecnicos
(
    TecnicoId INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100),
    Activo INT
);

-- Tabla del catalogo de servicios y refacciones
CREATE TABLE Catalogo
(
    Codigo VARCHAR(20) NOT NULL PRIMARY KEY,
    Nombre VARCHAR(100),
    Precio DECIMAL(10,2)
);

-- Tabla de ordenes de servicio
-- TipoServicio: Estandar, Express o Garantia
-- Estatus: Pendiente, En Proceso, Finalizada o Cancelada
CREATE TABLE Ordenes
(
    OrdenId INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    ClienteId INT FOREIGN KEY REFERENCES Clientes(ClienteId),
    EquipoId INT FOREIGN KEY REFERENCES Equipos(EquipoId),
    TecnicoId INT FOREIGN KEY REFERENCES Tecnicos(TecnicoId),
    FechaInicio DATETIME,
    FechaFin DATETIME,
    TipoServicio VARCHAR(20),
    Diagnostico VARCHAR(300),
    Estatus VARCHAR(20),
    Subtotal DECIMAL(10,2),
    Impuesto DECIMAL(10,2),
    Total DECIMAL(10,2)
);

-- Tabla con los servicios y refacciones de cada orden
CREATE TABLE DetalleOrden
(
    DetalleId INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    OrdenId INT FOREIGN KEY REFERENCES Ordenes(OrdenId),
    Codigo VARCHAR(20) FOREIGN KEY REFERENCES Catalogo(Codigo),
    Cantidad INT,
    PrecioUnitario DECIMAL(10,2)
);

-- Datos de prueba
INSERT INTO Clientes (Nombre, Telefono, EsMiembro, Activo) VALUES ('Ana Lopez', '4491234567', 1, 1);
INSERT INTO Clientes (Nombre, Telefono, EsMiembro, Activo) VALUES ('Carlos Ramirez', '4497654321', 0, 1);
INSERT INTO Clientes (Nombre, Telefono, EsMiembro, Activo) VALUES ('Maria Torres', '4495558899', 0, 1);

INSERT INTO Equipos (ClienteId, Tipo, Marca, Modelo, Activo) VALUES (1, 'Laptop', 'HP', 'Pavilion 15', 1);
INSERT INTO Equipos (ClienteId, Tipo, Marca, Modelo, Activo) VALUES (1, 'Escritorio', 'Dell', 'OptiPlex 3080', 1);
INSERT INTO Equipos (ClienteId, Tipo, Marca, Modelo, Activo) VALUES (2, 'Laptop', 'Lenovo', 'IdeaPad 3', 1);
INSERT INTO Equipos (ClienteId, Tipo, Marca, Modelo, Activo) VALUES (3, 'Laptop', 'Asus', 'VivoBook 14', 1);

INSERT INTO Tecnicos (Nombre, Activo) VALUES ('Jorge Hernandez', 1);
INSERT INTO Tecnicos (Nombre, Activo) VALUES ('Laura Martinez', 1);

INSERT INTO Catalogo (Codigo, Nombre, Precio) VALUES ('DIAGNOSTICO', 'Diagnostico general', 150.00);
INSERT INTO Catalogo (Codigo, Nombre, Precio) VALUES ('LIMPIEZA', 'Limpieza interna', 350.00);
INSERT INTO Catalogo (Codigo, Nombre, Precio) VALUES ('FORMATEO', 'Formateo e instalacion de Windows', 500.00);
INSERT INTO Catalogo (Codigo, Nombre, Precio) VALUES ('PASTA', 'Pasta termica', 120.00);
INSERT INTO Catalogo (Codigo, Nombre, Precio) VALUES ('SSD', 'Disco SSD 480 GB', 1200.00);
INSERT INTO Catalogo (Codigo, Nombre, Precio) VALUES ('RAM', 'Memoria RAM 8 GB', 800.00);

INSERT INTO Ordenes (ClienteId, EquipoId, TecnicoId, FechaInicio, FechaFin, TipoServicio, Diagnostico, Estatus, Subtotal, Impuesto, Total)
VALUES (1, 1, 1, '2026-12-01T10:00:00', '2026-12-01T12:00:00', 'Estandar', 'Se calienta y se apaga sola', 'Finalizada', 423.00, 67.68, 490.68);
INSERT INTO Ordenes (ClienteId, EquipoId, TecnicoId, FechaInicio, FechaFin, TipoServicio, Diagnostico, Estatus, Subtotal, Impuesto, Total)
VALUES (2, 3, 2, '2026-12-02T09:00:00', '2026-12-02T11:00:00', 'Estandar', 'Muy lenta, disco duro danado', 'En Proceso', 1757.50, 281.20, 2038.70);
INSERT INTO Ordenes (ClienteId, EquipoId, TecnicoId, FechaInicio, FechaFin, TipoServicio, Diagnostico, Estatus, Subtotal, Impuesto, Total)
VALUES (3, 4, 1, '2026-12-03T16:00:00', '2026-12-03T17:00:00', 'Express', 'No enciende', 'Pendiente', 0, 0, 0);

INSERT INTO DetalleOrden (OrdenId, Codigo, Cantidad, PrecioUnitario) VALUES (1, 'LIMPIEZA', 1, 350.00);
INSERT INTO DetalleOrden (OrdenId, Codigo, Cantidad, PrecioUnitario) VALUES (1, 'PASTA', 1, 120.00);
INSERT INTO DetalleOrden (OrdenId, Codigo, Cantidad, PrecioUnitario) VALUES (2, 'DIAGNOSTICO', 1, 150.00);
INSERT INTO DetalleOrden (OrdenId, Codigo, Cantidad, PrecioUnitario) VALUES (2, 'FORMATEO', 1, 500.00);
INSERT INTO DetalleOrden (OrdenId, Codigo, Cantidad, PrecioUnitario) VALUES (2, 'SSD', 1, 1200.00);

-- Ver los datos
SELECT * FROM Clientes;
SELECT * FROM Equipos;
SELECT * FROM Tecnicos;
SELECT * FROM Catalogo;
SELECT * FROM Ordenes;
SELECT * FROM DetalleOrden;
