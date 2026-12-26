using System.Security.Claims;
using AGPTUG.Shared.Enums;
using AGPTUG.Web.Common.Exceptions;
using AGPTUG.Web.Services.Security;

namespace AGPTUG.Tests.Unit.Web.Security;

public sealed class AuthenticatedUserTests
{
    [Fact]
    public void Usuario_DevuelveIdYTodosLosRolesSinDuplicados()
    {
        var provider = new UserProviderDouble
        {
            Id = "12",
            Roles = ["Administrador", "Revisor", "Revisor"]
        };

        var usuario = new AuthenticatedUser(provider).Usuario;

        Assert.Equal(12, usuario.Id);
        Assert.Equal(2, usuario.Roles.Count);
        Assert.Contains(Role.Administrador, usuario.Roles);
        Assert.Contains(Role.Revisor, usuario.Roles);
    }

    [Theory]
    [InlineData("0", "Revisor")]
    [InlineData("12", "RolDesconocido")]
    public void Usuario_IdentidadInvalida_RechazaSolicitud(string id, string rol)
    {
        var provider = new UserProviderDouble { Id = id, Roles = [rol] };

        Assert.Throws<UnauthorizedWebException>(
            () => new AuthenticatedUser(provider).Usuario);
    }

    private sealed class UserProviderDouble : IHttpContextUserProvider
    {
        public string? Id { get; init; }
        public IReadOnlyList<string> Roles { get; init; } = [];
        public bool IsAuthenticated => true;
        public string? Name => "Usuario de prueba";

        public string? GetClaim(string claimType) =>
            claimType == ClaimTypes.NameIdentifier ? Id : null;

        public IReadOnlyList<string> GetClaims(string claimType) =>
            claimType == ClaimTypes.Role ? Roles : [];
    }
}
