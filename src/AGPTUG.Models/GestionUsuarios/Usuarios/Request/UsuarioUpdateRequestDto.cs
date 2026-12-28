namespace AGPTUG.Models.GestionUsuarios.Usuarios.Request;

public class UsuarioUpdateRequestDto
{
    // Datos personales

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string CorreoPersonal { get; set; } = string.Empty;
    public string? CorreoInstitucional { get; set; }

    public string Telefono { get; set; } = string.Empty;

    public int CarreraId { get; set; }

    // Estado de la cuenta

    // Roles

    public List<int> RolesIds { get; set; } = [];
}
