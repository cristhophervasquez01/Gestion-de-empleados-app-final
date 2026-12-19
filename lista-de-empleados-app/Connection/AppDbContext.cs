using Microsoft.EntityFrameworkCore;
using ProyectoTarea.Models;

namespace ProyectoTarea.Database;

public class AppDbContext : DbContext
{
    private readonly string _dbPath;

    public AppDbContext(string dbPath)
    {
        _dbPath = Path.GetFullPath(dbPath);
    }

    public DbSet<Empleado> Empleados => Set<Empleado>();

    public DbSet<Departamento> Departamentos =>
        Set<Departamento>();

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite(
            $"Data Source={_dbPath}");
    }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Empleado>()
            .HasOne(e => e.Departamento)
            .WithMany(d => d.Empleados)
            .HasForeignKey(e => e.DepartamentoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Departamento>()
            .HasIndex(d => d.Nombre)
            .IsUnique();
    }

    public void Initialize()
    {
        string? directory =
            Path.GetDirectoryName(_dbPath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        Database.EnsureCreated();
    }
}