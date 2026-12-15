namespace AGPTUG.Models.GestionAcademica.Usuarios.Usuarios;

public class UsuarioListResponseDto
{
    public int Id { get; set; }

    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public bool Activo { get; set; }

    public string TipoTrabajoTitulacion { get; set; } = string.Empty;

    public List<string> Roles { get; set; } = [];
}
