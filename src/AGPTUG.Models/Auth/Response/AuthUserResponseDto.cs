namespace AGPTUG.Models.Auth.Response;

public class AuthUserResponseDto
{
    public int UsuarioId { get; set; }

    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public List<string> Roles { get; set; } = [];
}
