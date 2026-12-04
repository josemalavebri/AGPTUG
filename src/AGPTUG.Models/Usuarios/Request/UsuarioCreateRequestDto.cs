using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.Usuarios.Request;

public class UsuarioCreateRequestDto
{
    // Datos personales

    [Required]
    [StringLength(10, MinimumLength = 10)]
    public string Cedula { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Apellidos { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string CorreoPersonal { get; set; } = string.Empty;

    [StringLength(15)]
    public string? Telefono { get; set; }

    [Required]
    public int TipoTrabajoTitulacionId { get; set; }

    // Credenciales

    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;

    // Roles iniciales

    [Required]
    [MinLength(1)]
    public List<int> RolesIds { get; set; } = [];
}
