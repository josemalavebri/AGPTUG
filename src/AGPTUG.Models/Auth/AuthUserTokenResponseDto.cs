namespace AGPTUG.Models.Auth;


public class AuthUserTokenResponseDto
{
    public AuthUserDto User { get; set; } = null!;
    public string Token { get; set; } = null!;
}