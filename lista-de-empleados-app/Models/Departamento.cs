using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoTarea.Models;

[Table("departamento")]
public class Departamento
{
    [Key]
    [Column("id_departamento")]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    public List<Empleado> Empleados { get; set; } = new();
}