using ProyectoTarea.Models;
using ProyectoTarea.Repositories;

namespace ProyectoTarea.Services;

public class GestorService
{
    private readonly ListaRepository _repository;

    public GestorService(ListaRepository repository)
    {
        _repository = repository;
    }

    public List<Empleado> FindAll() =>
        _repository.FindAll();

    public Empleado? FindById(int id) =>
        _repository.FindById(id);

    public Empleado? FindByCedula(string cedula) =>
        _repository.FindByCedula(cedula.Trim());

    public List<Departamento> FindAllDepartamentos() =>
        _repository.FindAllDepartamentos();

    private static void ValidarTexto(string valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException(
                $"El campo {campo} es obligatorio.");
    }

    private static void ValidarEmpleado(Empleado empleado)
    {
        ValidarTexto(empleado.Nombre, "Nombre");
        ValidarTexto(empleado.Cargo, "Cargo");
        ValidarTexto(empleado.Horario, "Horario");
        ValidarTexto(empleado.Cedula, "Cédula");
        ValidarTexto(empleado.Telefono, "Teléfono");

        if (empleado.Nombre.Length > 100 ||
            empleado.Cargo.Length > 100 ||
            empleado.Horario.Length > 100)
            throw new ArgumentException(
                "Nombre, cargo y horario deben tener máximo 100 caracteres.");

        if (empleado.Cedula.Length != 11 ||
            !empleado.Cedula.All(char.IsDigit))
            throw new ArgumentException(
                "La cédula debe contener exactamente 11 dígitos.");

        if (empleado.Telefono.Length != 10 ||
            !empleado.Telefono.All(char.IsDigit))
            throw new ArgumentException(
                "El teléfono debe contener exactamente 10 dígitos.");
    }

    public bool Create(Empleado empleado)
    {
        Normalizar(empleado);
        ValidarEmpleado(empleado);

        if (_repository.ExistsCedula(empleado.Cedula))
            throw new InvalidOperationException(
                "Ya existe un empleado con esa cédula.");

        ValidarDepartamento(empleado.DepartamentoId);

        return _repository.Create(empleado);
    }

    public bool Update(Empleado empleado)
    {
        Normalizar(empleado);
        ValidarEmpleado(empleado);

        if (_repository.FindById(empleado.Id) is null)
            return false;

        if (_repository.ExistsCedula(
            empleado.Cedula, empleado.Id))
            throw new InvalidOperationException(
                "La cédula pertenece a otro empleado.");

        ValidarDepartamento(empleado.DepartamentoId);

        return _repository.Update(empleado);
    }

    private static void Normalizar(Empleado empleado)
    {
        empleado.Nombre = empleado.Nombre.Trim();
        empleado.Cargo = empleado.Cargo.Trim();
        empleado.Horario = empleado.Horario.Trim();
        empleado.Cedula = empleado.Cedula.Trim();
        empleado.Telefono = empleado.Telefono.Trim();
    }

    private void ValidarDepartamento(int departamentoId)
    {
        if (_repository.FindDepartamentoById(departamentoId) is null)
            throw new ArgumentException(
                "El departamento seleccionado no existe.");
    }

    public bool UpdateTelefono(string cedula, string telefono)
    {
        Empleado? empleado = FindByCedula(cedula);

        if (empleado is null)
            return false;

        empleado.Telefono = telefono;
        return Update(empleado);
    }

    public bool Delete(int id) =>
        _repository.Delete(id);

    public bool DeleteByCedula(string cedula) =>
        _repository.DeleteByCedula(cedula.Trim());

    public bool CreateDepartamento(string nombre)
    {
        nombre = nombre.Trim();
        ValidarTexto(nombre, "Departamento");

        if (nombre.Length > 100)
            throw new ArgumentException(
                "El nombre del departamento es demasiado largo.");

        if (_repository.FindDepartamentoByNombre(nombre) is not null)
            throw new InvalidOperationException(
                "Ese departamento ya existe.");

        return _repository.CreateDepartamento(
            new Departamento { Nombre = nombre });
    }

    public bool UpdateDepartamento(int id, string nombre)
    {
        nombre = nombre.Trim();
        ValidarTexto(nombre, "Departamento");

        if (nombre.Length > 100)
            throw new ArgumentException(
                "El nombre del departamento es demasiado largo.");

        Departamento? existente =
            _repository.FindDepartamentoByNombre(nombre);

        if (existente is not null && existente.Id != id)
            throw new InvalidOperationException(
                "Ya existe otro departamento con ese nombre.");

        return _repository.UpdateDepartamento(id, nombre);
    }

    public bool DeleteDepartamento(int id) =>
        _repository.DeleteDepartamento(id);
}