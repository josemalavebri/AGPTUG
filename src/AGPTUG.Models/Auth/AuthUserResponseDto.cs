namespace AGPTUG.Models.Auth;

public class AuthUserResponseDto
{
    public int IdUsuario { get; set; }

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public List<string> Roles { get; set; } = [];
}