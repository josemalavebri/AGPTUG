
using AGPTUG.Models.Auth;
using System.Net;
using System.Net.Http.Json;

using AGPTUG.Models.Auth;
using AGPTUG.Web.Interfaces;

namespace AGPTUG.Web.Services.Auth;




public class AuthResponseDto
{
    public AuthUserDto Data { get; set; } = null!;

    public string Token { get; set; } = null!;
}

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(AuthUserRequestDto dto);
}





public sealed class AuthService(
    HttpClient httpClient) : IAuthService
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task<AuthResponseDto> LoginAsync(
        AuthUserRequestDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/auth/login",
            dto);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new UnauthorizedAccessException(
                "Las credenciales proporcionadas son incorrectas.");
        }

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();

        return result
            ?? throw new InvalidOperationException(
                "La API devolvió una respuesta de autenticación vacía.");
    }
}
