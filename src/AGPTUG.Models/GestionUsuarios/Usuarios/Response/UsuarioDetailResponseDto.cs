namespace AGPTUG.Models.GestionUsuarios.Usuarios.Response;

public class UsuarioDetailResponseDto
{
    public int Id { get; set; }

    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;
    public string CorreoPersonal { get; set; } = string.Empty;
    public string? CorreoInstitucional { get; set; }

    public string Telefono { get; set; } = string.Empty;

    public bool Activo { get; set; }

    public int CarreraId { get; set; }

    public int TipoTrabajoTitulacionId { get; set; }

    public string TipoTrabajoTitulacion { get; set; } = string.Empty;

    public List<UsuarioRolResponseDto> Roles { get; set; } = [];
}
