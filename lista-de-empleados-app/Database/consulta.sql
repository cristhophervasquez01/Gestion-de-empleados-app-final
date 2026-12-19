-- SISTEMA DE GESTIÓN DE EMPLEADOS
-- Base de datos SQLite
-- Autor: Cristhopher Vásquez Jiménez

PRAGMA foreign_keys = ON;

-- =====================================
-- TABLA DEPARTAMENTO
-- =====================================

CREATE TABLE IF NOT EXISTS departamento (
    id_departamento INTEGER PRIMARY KEY AUTOINCREMENT,
    nombre TEXT NOT NULL UNIQUE
);

-- =====================================
-- TABLA EMPLEADO
-- =====================================

CREATE TABLE IF NOT EXISTS empleado (
    id_empleado INTEGER PRIMARY KEY AUTOINCREMENT,
    uuid TEXT NOT NULL UNIQUE,
    nombre TEXT NOT NULL,
    cargo TEXT NOT NULL,
    horario TEXT NOT NULL,
    cedula TEXT NOT NULL UNIQUE,
    telefono TEXT NOT NULL,
    id_departamento INTEGER NOT NULL,

    FOREIGN KEY (id_departamento)
        REFERENCES departamento(id_departamento)
        ON DELETE RESTRICT
);

-- =====================================
-- REGISTRO DE DEPARTAMENTOS
-- =====================================

INSERT OR IGNORE INTO departamento
(id_departamento, nombre)
VALUES
(1, 'Administracion'),
(2, 'Tecnologia'),
(3, 'Recursos Humanos'),
(4, 'Finanzas'),
(5, 'Ventas');

-- =====================================
-- CONSULTAR DEPARTAMENTOS
-- =====================================

SELECT *
FROM departamento;

-- =====================================
-- CONSULTAR EMPLEADOS
-- =====================================

SELECT *
FROM empleado;

-- =====================================
-- CONSULTA CON INNER JOIN
-- =====================================

SELECT
    e.id_empleado,
    e.nombre,
    e.cedula,
    e.telefono,
    e.cargo,
    e.horario,
    d.nombre AS departamento
FROM empleado e
INNER JOIN departamento d
    ON e.id_departamento = d.id_departamento
ORDER BY e.id_empleado;
