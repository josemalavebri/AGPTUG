namespace AGPTUG.Models.GestionUsuarios.Usuarios.Request;

public class UsuarioCreateRequestDto
{
    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string CorreoPersonal { get; set; } = string.Empty;
    public string? CorreoInstitucional { get; set; }

    public string Telefono { get; set; } = string.Empty;

    public int CarreraId { get; set; }

    public string Password { get; set; } = string.Empty;

    public List<int> RolesIds { get; set; } = [];

    public UsuarioPerfilDocenteCreateRequestDto? PerfilDocente { get; set; }
}
