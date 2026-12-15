
namespace AGPTUG.Models.GestionAcademica.Usuarios.Usuarios;

public class UsuarioCreateRequestDto
{
    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string CorreoPersonal { get; set; } = string.Empty;

    public string? Telefono { get; set; }

    public int TipoTrabajoTitulacionId { get; set; }

    public string Password { get; set; } = string.Empty;

    public List<int> RolesIds { get; set; } = [];
}
