using System.Net;
using AGPTUG.Tests.Integration.Api.Infrastructure;

namespace AGPTUG.Tests.Integration.Api;

public sealed class AuthorizationTests
{
    [Fact]
    public async Task Post_SinSesion_Devuelve401SinRedireccionNiEscritura()
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var response = await client.PostAsync("/api/AreasConocimiento", null);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Null(response.Headers.Location);
        Assert.Equal(0, factory.Areas.Writes);
    }

    [Theory]
    [InlineData("Revisor", HttpStatusCode.Forbidden)]
    [InlineData("Administrador", HttpStatusCode.NoContent)]
    [InlineData("Dev", HttpStatusCode.NoContent)]
    public async Task Get_PoliticaAdministrador_RespetaRolDeCookie(string role, HttpStatusCode expected)
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var login = await client.PostAsync($"/api/test-contract/session/{role}", null);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
        using var response = await client.GetAsync("/api/test-contract/admin");
        Assert.Equal(expected, response.StatusCode);
        Assert.Null(response.Headers.Location);
    }
}
