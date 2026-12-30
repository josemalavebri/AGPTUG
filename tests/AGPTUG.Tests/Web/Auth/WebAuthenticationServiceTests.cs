using System.Security.Claims;
using AGPTUG.Business.Services.GestionUsuarios.Interfaces;
using AGPTUG.Models.Auth;
using AGPTUG.Shared.Enums;
using AGPTUG.Web.Common.Exceptions;
using AGPTUG.Web.Services.Auth;

namespace AGPTUG.Tests.Unit.Web.Auth;

public sealed class WebAuthenticationServiceTests
{
    [Theory]
    [InlineData(false, false, ErrorCode.InvalidCredentials, "La contraseña no es correcta.")]
    [InlineData(true, true, ErrorCode.AccountNotFound, "El correo electrónico o cédula que ingresaste no está conectado a una cuenta.")]
    [InlineData(false, true, ErrorCode.AccountNotFound, "El correo electrónico o cédula que ingresaste no está conectado a una cuenta.")]
    public async Task LoginAsync_CredencialesInvalidas_IndicaElCampoCorrespondiente(
        bool credencialesValidas, bool usuarioAusente, ErrorCode codigo, string mensaje)
    {
        var auth = new AuthServiceDouble
        {
            CredencialesValidas = credencialesValidas,
            Usuario = usuarioAusente ? null : new AuthUserResponseDto { UsuarioId = 12 }
        };
        var cookie = new CookieServiceDouble();
        var service = new WebAuthenticationService(auth, cookie);

        var error = await Assert.ThrowsAsync<WebException>(() => service.LoginAsync(
            new AuthLoginRequestDto { Identificador = "ausente@example.test", Password = "clave" }));

        Assert.Equal(codigo, error.Code);
        Assert.Equal(mensaje, error.Message);
        Assert.Equal(0, cookie.IniciosSesion);
        Assert.Equal(usuarioAusente ? 0 : 1, auth.Verificaciones);
    }

    [Fact]
    public async Task LoginAsync_CredencialesValidas_IniciaSesion()
    {
        var auth = new AuthServiceDouble
        {
            CredencialesValidas = true,
            Usuario = new AuthUserResponseDto
            {
                UsuarioId = 12,
                Nombres = "Ana",
                Apellidos = "Pérez",
                Correo = "ana@example.test",
                Roles = ["Revisor"]
            }
        };
        var cookie = new CookieServiceDouble();
        var service = new WebAuthenticationService(auth, cookie);

        var result = await service.LoginAsync(new AuthLoginRequestDto
        {
            Identificador = "ana@example.test",
            Password = "clave"
        });

        Assert.Equal(12, result.UsuarioId);
        Assert.Equal(1, cookie.IniciosSesion);
        Assert.Equal(1, auth.Verificaciones);
    }

    private sealed class AuthServiceDouble : IAuthService
    {
        public bool CredencialesValidas { get; init; }
        public AuthUserResponseDto? Usuario { get; init; }
        public int Verificaciones { get; private set; }

        public Task<bool> VerifyCredentialsAsync(string identificador, string password)
        {
            Verificaciones++;
            return Task.FromResult(CredencialesValidas);
        }

        public Task<AuthUserResponseDto?> GetAuthUserByIdentificadorAsync(string identificador) =>
            Task.FromResult(Usuario);
    }

    private sealed class CookieServiceDouble : ICookieAuthenticationService
    {
        public int IniciosSesion { get; private set; }

        public Task SignInAsync(ClaimsPrincipal principal)
        {
            IniciosSesion++;
            return Task.CompletedTask;
        }

        public Task SignOutAsync() => Task.CompletedTask;
    }
}
