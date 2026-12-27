using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.GestionUsuarios.Usuarios.Request;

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
    public string? CorreoEstudiantil { get; set; }

    [Required]
    [StringLength(10)]
    public string Telefono { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int CarreraId { get; set; }

    // Estado de la cuenta

    [Required]
    public bool Activo { get; set; } = true;

    // Roles

    [Required]
    [MinLength(1)]
    public List<int> RolesIds { get; set; } = [];
}
