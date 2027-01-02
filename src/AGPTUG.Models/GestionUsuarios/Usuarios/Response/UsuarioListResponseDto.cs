namespace AGPTUG.Models.GestionUsuarios.Usuarios.Response;

public class UsuarioListResponseDto
{
    public int Id { get; set; }
    public int PersonaId { get; set; }
    public int? PerfilDocenteId { get; set; }
    public bool TienePerfilDocenteInactivo { get; set; }

    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;
    public string CorreoPersonal { get; set; } = string.Empty;
    public string? CorreoInstitucional { get; set; }

    public bool Activo { get; set; }

    public string TipoTrabajoTitulacion { get; set; } = string.Empty;

    public List<string> Roles { get; set; } = [];
}
