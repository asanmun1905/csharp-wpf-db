-- Base de datos de la aplicación "Alquiler de bicicletas" (SQLite)

CREATE TABLE IF NOT EXISTS Alquiler (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre     TEXT    NOT NULL,
    Apellidos  TEXT    NOT NULL,
    Edad       INTEGER NOT NULL,
    Tipo       TEXT    NOT NULL,   -- Por horas / Por día / Por semana
    MetodoPago TEXT    NOT NULL,   -- Tarjeta / Efectivo
    Kilometros INTEGER NOT NULL    -- Kilómetros previstos (0-100)
);

-- Datos de ejemplo
INSERT INTO Alquiler (Nombre, Apellidos, Edad, Tipo, MetodoPago, Kilometros) VALUES ('Lucía',  'García Ruiz',   28, 'Por día',    'Tarjeta',  35);
INSERT INTO Alquiler (Nombre, Apellidos, Edad, Tipo, MetodoPago, Kilometros) VALUES ('Carlos', 'Pérez Moreno',  41, 'Por semana', 'Efectivo', 80);
INSERT INTO Alquiler (Nombre, Apellidos, Edad, Tipo, MetodoPago, Kilometros) VALUES ('Marta',  'López Díaz',    19, 'Por horas',  'Tarjeta',  12);
