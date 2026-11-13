namespace AGPTUG.Models.Auth;

public sealed class AuthResponseDto
{
    public required AuthUserDto Data { get; init; }

    public required string Token { get; init; }
}

