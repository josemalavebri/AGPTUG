using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.GestionAcademica.Usuarios.Request;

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
    public string Correo { get; set; } = string.Empty;

    [StringLength(15)]
    public string? Telefono { get; set; }

    public int? CarreraId { get; set; }

    // Estado de la cuenta

    [Required]
    public bool Activo { get; set; } = true;

    // Roles

    [Required]
    [MinLength(1)]
    public List<int> RolesIds { get; set; } = [];
}