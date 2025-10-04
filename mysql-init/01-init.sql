-- Script de inicialización para la base de datos StudentDB
-- Este script se ejecuta automáticamente cuando se crea el contenedor de MySQL

USE StudentDB;

-- Crear tabla de estudiantes (si no existe)
CREATE TABLE IF NOT EXISTS Students (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    Email VARCHAR(255) NOT NULL UNIQUE,
    Phone VARCHAR(20),
    DateOfBirth DATE NOT NULL,
    Major VARCHAR(100),
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

-- Insertar datos de prueba (si la tabla está vacía)
INSERT IGNORE INTO Students (Id, FirstName, LastName, Email, Phone, DateOfBirth, Major, CreatedAt, UpdatedAt) VALUES
(1, 'Juan', 'Pérez', 'juan.perez@example.com', '555-0001', '2000-01-15', 'Ingeniería de Software', NOW(), NOW()),
(2, 'María', 'García', 'maria.garcia@example.com', '555-0002', '1999-08-22', 'Ciencias de la Computación', NOW(), NOW()),
(3, 'Carlos', 'López', 'carlos.lopez@example.com', '555-0003', '2001-03-10', 'Ingeniería de Sistemas', NOW(), NOW()),
(4, 'Ana', 'Martínez', 'ana.martinez@example.com', '555-0004', '2000-12-05', 'Matemáticas', NOW(), NOW()),
(5, 'Luis', 'Rodríguez', 'luis.rodriguez@example.com', '555-0005', '1998-07-18', 'Física', NOW(), NOW());