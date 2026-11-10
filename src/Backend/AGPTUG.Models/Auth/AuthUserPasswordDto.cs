namespace AGPTUG.Models.Auth;

public class AuthUserPasswordDto
{
    public int IdUsuario { get; set; }
    public string PasswordHash { get; set; } = null!;
}