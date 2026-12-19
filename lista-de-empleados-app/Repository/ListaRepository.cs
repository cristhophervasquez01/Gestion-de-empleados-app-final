using Microsoft.EntityFrameworkCore;
using ProyectoTarea.Database;
using ProyectoTarea.Models;

namespace ProyectoTarea.Repositories;

public class ListaRepository
{
    private readonly AppDbContext _dbContext;

    public ListaRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<Empleado> FindAll()
    {
        return _dbContext.Empleados
            .Include(e => e.Departamento)
            .AsNoTracking()
            .OrderBy(e => e.Id)
            .ToList();
    }

    public Empleado? FindById(int id)
    {
        return _dbContext.Empleados
            .Include(e => e.Departamento)
            .AsNoTracking()
            .FirstOrDefault(e => e.Id == id);
    }

    public Empleado? FindByCedula(string cedula)
    {
        return _dbContext.Empleados
            .Include(e => e.Departamento)
            .AsNoTracking()
            .FirstOrDefault(e => e.Cedula == cedula);
    }

    public bool ExistsCedula(string cedula, int excludeId = 0)
    {
        return _dbContext.Empleados.Any(
            e => e.Cedula == cedula && e.Id != excludeId);
    }

    public bool Create(Empleado empleado)
    {
        _dbContext.Empleados.Add(empleado);
        return _dbContext.SaveChanges() > 0;
    }

    public bool Update(Empleado empleado)
    {
        Empleado? actual = _dbContext.Empleados
            .FirstOrDefault(e => e.Id == empleado.Id);

        if (actual is null)
            return false;

        actual.Nombre = empleado.Nombre;
        actual.Cedula = empleado.Cedula;
        actual.Telefono = empleado.Telefono;
        actual.Cargo = empleado.Cargo;
        actual.Horario = empleado.Horario;
        actual.DepartamentoId = empleado.DepartamentoId;

        return _dbContext.SaveChanges() > 0;
    }

    public bool Delete(int id)
    {
        Empleado? empleado = _dbContext.Empleados
            .FirstOrDefault(e => e.Id == id);

        if (empleado is null)
            return false;

        _dbContext.Empleados.Remove(empleado);
        return _dbContext.SaveChanges() > 0;
    }

    public bool DeleteByCedula(string cedula)
    {
        Empleado? empleado = _dbContext.Empleados
            .FirstOrDefault(e => e.Cedula == cedula);

        if (empleado is null)
            return false;

        return Delete(empleado.Id);
    }

    public List<Departamento> FindAllDepartamentos()
    {
        return _dbContext.Departamentos
            .AsNoTracking()
            .OrderBy(d => d.Nombre)
            .ToList();
    }

    public Departamento? FindDepartamentoById(int id)
    {
        return _dbContext.Departamentos
            .AsNoTracking()
            .FirstOrDefault(d => d.Id == id);
    }

    public Departamento? FindDepartamentoByNombre(string nombre)
    {
        return _dbContext.Departamentos
            .AsNoTracking()
            .FirstOrDefault(d => d.Nombre == nombre);
    }

    public bool CreateDepartamento(Departamento departamento)
    {
        _dbContext.Departamentos.Add(departamento);
        return _dbContext.SaveChanges() > 0;
    }

    public bool UpdateDepartamento(int id, string nombre)
    {
        Departamento? departamento = _dbContext.Departamentos
            .FirstOrDefault(d => d.Id == id);

        if (departamento is null)
            return false;

        departamento.Nombre = nombre;
        return _dbContext.SaveChanges() > 0;
    }

    public bool DeleteDepartamento(int id)
    {
        Departamento? departamento = _dbContext.Departamentos
            .FirstOrDefault(d => d.Id == id);

        if (departamento is null)
            return false;

        if (_dbContext.Empleados.Any(e => e.DepartamentoId == id))
            return false;

        _dbContext.Departamentos.Remove(departamento);
        return _dbContext.SaveChanges() > 0;
    }
}