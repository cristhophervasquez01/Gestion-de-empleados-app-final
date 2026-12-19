# Lista de empleados

Aplicación de consola en C# que administra empleados con Entity Framework Core y SQLite. Spectre.Console se utiliza para la interfaz.

## Requisitos

- .NET SDK 10
- Windows con soporte para consolas interactivas

## Ejecutar

Desde la carpeta del proyecto:

```powershell
dotnet run
```

## Funciones

- Registrar empleados
- Listar todos los empleados
- Buscar empleados por cédula
- Actualizar el teléfono
- Eliminar empleados
- Salir

## Base de datos

La aplicación utiliza `Database/empleados-ef.db`, creada por `AppDbContext` si todavía no existe. La base anterior `Database/empleados .db` se conserva sin cambios.

## Arquitectura

`Models/` contiene la entidad `Empleado`; `Database/AppDbContext` configura SQLite; `Repository/ListaRepository` realiza las consultas y operaciones con LINQ y `DbContext`; y `Services/` delega la persistencia. La aplicación registra, busca y elimina por cédula, y permite actualizar el teléfono.
 
 
## Tecnologías utilizadas

- C#: lenguaje de programación principal.
- .NET 10: plataforma de desarrollo.
- SQLite: base de datos relacional.
- Entity Framework Core: herramienta ORM para gestionar los datos.
- LINQ: consultas de información.
- Spectre.Console: interfaz interactiva de consola.
- Visual Studio Code: editor de código
