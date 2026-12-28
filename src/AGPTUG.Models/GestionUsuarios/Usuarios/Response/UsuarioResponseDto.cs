namespace AGPTUG.Models.GestionUsuarios.Usuarios.Response;

public class UsuarioResponseDto
{
    public int Id { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;
    public string CorreoPersonal { get; set; } = string.Empty;
    public string? CorreoInstitucional { get; set; }

    public bool Activo { get; set; }
}
