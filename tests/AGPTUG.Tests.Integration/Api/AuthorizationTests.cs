using System.Net;
using AGPTUG.Tests.Integration.Api.Infrastructure;

namespace AGPTUG.Tests.Integration.Api;

public sealed class AuthorizationTests
{
    [Fact]
    public async Task Get_Sesion_SoloEntregaVigenciaConCookieValida()
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();

        using var unauthorized = await client.GetAsync("/api/Auth/session");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Null(unauthorized.Headers.Location);

        using var login = await client.PostAsync("/api/test-contract/session/Dev", null);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);

        using var response = await client.GetAsync("/api/Auth/session");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("no-store", response.Headers.CacheControl?.ToString());

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("data")
            .GetProperty("remainingMilliseconds").GetInt64() > 0);
    }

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

    [Fact]
    public async Task Get_RevisionesDelUsuario_UsaIdentidadDeLaCookie()
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var login = await client.PostAsync("/api/test-contract/session/Revisor", null);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);

        using var response = await client.GetAsync("/api/Revisiones/usuarios");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, factory.Revisiones.LastUsuarioId);
    }

    [Fact]
    public async Task Get_RevisionesDelUsuario_SinCookie_Devuelve401()
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var response = await client.GetAsync("/api/Revisiones/usuarios");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Null(factory.Revisiones.LastUsuarioId);
    }

    [Theory]
    [InlineData("Revisor", 1)]
    [InlineData("Dev", null)]
    public async Task Get_Revisiones_AplicaAlcanceDesdeLaSesion(
        string role, int? expectedOwnerId)
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var login = await client.PostAsync($"/api/test-contract/session/{role}", null);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);

        using var response = await client.GetAsync("/api/Revisiones?asignacionId=4");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expectedOwnerId, factory.Revisiones.LastPropietarioRequeridoId);
    }

    [Theory]
    [InlineData("Revisor", HttpStatusCode.Forbidden)]
    [InlineData("Administrador", HttpStatusCode.OK)]
    [InlineData("Coordinador", HttpStatusCode.OK)]
    public async Task Get_DetalleDeOtroPerfil_RespetaRolDeCookie(string role, HttpStatusCode expected)
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var login = await client.PostAsync($"/api/test-contract/session/{role}", null);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);

        using var response = await client.GetAsync("/api/Perfilusuario/detail/2");
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal(expected == HttpStatusCode.OK ? 2 : null, factory.Perfiles.LastDetailUsuarioId);
    }

    [Theory]
    [InlineData("Revisor", "/api/AreasConocimiento", HttpStatusCode.Forbidden)]
    [InlineData("Coordinador", "/api/AreasConocimiento", HttpStatusCode.Forbidden)]
    [InlineData("Administrador", "/api/AreasConocimiento", HttpStatusCode.OK)]
    [InlineData("Revisor", "/api/Usuarios", HttpStatusCode.Forbidden)]
    [InlineData("Administrador", "/api/DashboardAcademico", HttpStatusCode.Forbidden)]
    [InlineData("Revisor", "/api/Asignaciones", HttpStatusCode.Forbidden)]
    [InlineData("Coordinador", "/api/Revisiones/usuarios", HttpStatusCode.Forbidden)]
    public async Task Get_Modulos_RespetaAccesoDelSidebar(
        string role, string route, HttpStatusCode expected)
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var login = await client.PostAsync($"/api/test-contract/session/{role}", null);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);

        using var response = await client.GetAsync(route);
        Assert.Equal(expected, response.StatusCode);
    }

    [Theory]
    [InlineData("Coordinador", "/api/AreasConocimiento")]
    [InlineData("Coordinador", "/api/Propuestas")]
    public async Task Post_EscrituraFueraDelModulo_Devuelve403(string role, string route)
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var login = await client.PostAsync($"/api/test-contract/session/{role}", null);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);

        using var response = await client.PostAsync(route, null);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(0, factory.Areas.Writes);
    }

    [Theory]
    [InlineData("POST", "/api/Pilotos")]
    [InlineData("PUT", "/api/Pilotos/1")]
    public async Task Pilotos_NoPermiteEscriturasIndependientes(string method, string route)
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var login = await client.PostAsync("/api/test-contract/session/Coordinador", null);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);

        using var request = new HttpRequestMessage(new HttpMethod(method), route);
        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }

    [Theory]
    [InlineData(null, HttpStatusCode.Unauthorized)]
    [InlineData("Revisor", HttpStatusCode.Forbidden)]
    [InlineData("Coordinador", HttpStatusCode.NoContent)]
    [InlineData("Administrador", HttpStatusCode.NoContent)]
    [InlineData("Dev", HttpStatusCode.NoContent)]
    public async Task Put_ReactivarPerfilDocente_RespetaRolYSoloRecibeId(
        string? role, HttpStatusCode expected)
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        if (role is not null)
        {
            using var login = await client.PostAsync($"/api/test-contract/session/{role}", null);
            Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
        }

        using var response = await client.PutAsync("/api/PerfilDocente/personas/42/reactivar", null);
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal(expected == HttpStatusCode.NoContent ? 42 : null, factory.PerfilesDocentes.PersonaReactivadaId);
    }

    [Theory]
    [InlineData("POST", "/api/PerfilDocente")]
    [InlineData("PUT", "/api/PerfilDocente/1")]
    [InlineData("DELETE", "/api/PerfilDocente/1")]
    [InlineData("GET", "/Usuario/CrearUsuario")]
    [InlineData("GET", "/Usuario/EditarUsuario/1")]
    public async Task Coordinador_NoPuedeCrearEditarODarDeBaja(string method, string route)
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var login = await client.PostAsync("/api/test-contract/session/Coordinador", null);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);

        using var request = new HttpRequestMessage(new HttpMethod(method), route);
        using var response = await client.SendAsync(request);
        if (method == "GET")
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        else
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_UsuariosComoCoordinador_MuestraReactivarSinAccionesDeAdministracion()
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var login = await client.PostAsync("/api/test-contract/session/Coordinador", null);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);

        using var response = await client.GetAsync("/Usuario");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("data-action=\"perfil-reactivar\"", html);
        Assert.DoesNotContain("data-action=\"perfil-edit\"", html);
        Assert.DoesNotContain("data-action=\"perfil-delete\"", html);
        Assert.DoesNotContain("Nuevo perfil", html);
        Assert.DoesNotContain("Nuevo usuario", html);
    }
}
