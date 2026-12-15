using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.GestionAcademica.Usuarios.Usuarios;

public class UsuarioUpdateRequestDto
{
    // Datos personales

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

    // Estado de la cuenta

    [Required]
    public bool Activo { get; set; } = true;

    // Roles

    [Required]
    [MinLength(1)]
    public List<int> RolesIds { get; set; } = [];
}
