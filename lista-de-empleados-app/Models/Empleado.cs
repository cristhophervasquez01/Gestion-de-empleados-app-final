using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoTarea.Models;

[Table("empleado")]
[Index(nameof(Uuid), IsUnique = true)]
[Index(nameof(Cedula), IsUnique = true)]
public class Empleado
{
    [Key]
    [Column("id_empleado")]
    public int Id { get; set; }

    [Required]
    [MaxLength(36)]
    [Column("uuid")]
    public string Uuid { get; set; } =
        Guid.NewGuid().ToString();

    [Required]
    [MaxLength(100)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("cargo")]
    public string Cargo { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("horario")]
    public string Horario { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    [Column("cedula")]
    public string Cedula { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    [Column("telefono")]
    public string Telefono { get; set; } = string.Empty;

    [Column("id_departamento")]
    public int DepartamentoId { get; set; }

    [ForeignKey(nameof(DepartamentoId))]
    public Departamento Departamento { get; set; } = null!;
}