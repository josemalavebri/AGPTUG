namespace AGPTUG.Models.GestionAcademica.Usuarios.Response;

public class UsuarioDetailResponseDto
{
    public int Id { get; set; }

    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string? Telefono { get; set; }

    public bool Activo { get; set; }

    public int? CarreraId { get; set; }

    public int TipoTrabajoTitulacionId { get; set; }

    public string TipoTrabajoTitulacion { get; set; } = string.Empty;

    public List<UsuarioRolResponseDto> Roles { get; set; } = [];
}