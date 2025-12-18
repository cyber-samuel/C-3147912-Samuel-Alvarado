using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace Chocofreso.Models;

public partial class Empleado
{
    public int EmpleadoId { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "El apellido es obligatorio")]
    [StringLength(100)]
    public string Apellido { get; set; } = null!;

    [Required(ErrorMessage = "La cédula es obligatoria")]
    [StringLength(20)]
    public string Cedula { get; set; } = null!;

    [Required(ErrorMessage = "El teléfono es obligatorio")]
    [StringLength(20)]
    public string Telefono { get; set; } = null!;

    [Required(ErrorMessage = "La dirección es obligatoria")]
    [StringLength(200)]
    public string Direccion { get; set; } = null!;

    [EmailAddress(ErrorMessage = "Email no válido")]
    [StringLength(150)]
    public string? Email { get; set; }

    [Required(ErrorMessage = "El salario es obligatorio")]
    [Range(0.01, 999999999, ErrorMessage = "El salario debe ser mayor a 0")]
    public decimal Salario { get; set; }

    public DateTime FechaContratacion { get; set; } = DateTime.Now;

    public bool Activo { get; set; } = true;

    public string? UserId { get; set; }

    [ForeignKey("UserId")]
    public IdentityUser? User { get; set; }
}
