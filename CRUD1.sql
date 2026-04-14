CREATE DATABASE CRUDApp;
USE CRUDApp;

CREATE TABLE Estudiantes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Edad INT NOT NULL
);

INSERT INTO Estudiantes (Nombre, Edad) VALUES 
('Juan Pérez', 20),
('María García', 22),
('Carlos López', 19);