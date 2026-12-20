namespace AGPTUG.Models.GestionAcademica.Usuarios.Response;

public class UsuarioResponseDto
{
    public int Id { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public bool Activo { get; set; }
}
