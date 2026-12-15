using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.GestionAcademica.Estudiantes.Request;

public class EstudianteUpdateRequestDto
{
    [Required]
    [StringLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Apellidos { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Correo { get; set; } = string.Empty;

    [StringLength(15)]
    public string? Telefono { get; set; }

    public bool Activo { get; set; } = true;
}
