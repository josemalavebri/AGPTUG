using System.Net;
using System.Net.Http.Json;
using System.Text;
using AGPTUG.Tests.Integration.Api.Infrastructure;

namespace AGPTUG.Tests.Integration.Api;

public sealed class ValidationContractTests
{
    [Theory]
    [InlineData("Asignaciones", "usuarioId", "0")]
    [InlineData("Asignaciones", "estadoAsignacionId", "-1")]
    [InlineData("Asignaciones", "cicloAcademicoId", "0")]
    [InlineData("Revisiones", "asignacionId", "0")]
    [InlineData("Revisiones", "versionPropuestaId", "-1")]
    [InlineData("Revisiones", "estadoRevisionId", "0")]
    [InlineData("Revisiones", "estadoRevisionId", "texto")]
    public async Task Get_FiltroInvalido_Devuelve400ConElCampo(string controller, string field, string value)
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var login = await client.PostAsync("/api/test-contract/session/Dev", null);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);

        using var response = await client.GetAsync($"/api/{controller}?{field}={value}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var error = body.RootElement.GetProperty("error");
        Assert.Equal("Validation", error.GetProperty("code").GetString());
        Assert.NotEmpty(error.GetProperty("validationErrors").GetProperty(field).EnumerateArray());
    }

    [Theory]
    [InlineData("{\"nombre\":\"\"}", "nombre")]
    [InlineData("{}", "nombre")]
    [InlineData("{\"nombre\":\"Área de prueba\"}", "descripcion")]
    [InlineData("{\"nombre\":123}", "nombre")]
    [InlineData("{", "$")]
    [InlineData("", "")]
    [InlineData("null", "")]
    public async Task Post_DatosInvalidos_DevuelveContrato400SinEscribir(string json, string field)
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var login = await client.PostAsync("/api/test-contract/session/Dev", null);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
        using var response = await client.PostAsync("/api/AreasConocimiento", new StringContent(json, Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var error = body.RootElement.GetProperty("error");
        Assert.Equal("Validation", error.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(error.GetProperty("message").GetString()));
        var fields = error.GetProperty("validationErrors");
        Assert.NotEmpty(fields.EnumerateObject());
        if (field.Length > 0) Assert.True(fields.TryGetProperty(field, out _));
        Assert.All(fields.EnumerateObject(), entry =>
        {
            Assert.Equal(JsonValueKind.Array, entry.Value.ValueKind);
            Assert.NotEmpty(entry.Value.EnumerateArray());
            Assert.All(entry.Value.EnumerateArray(), message => Assert.False(string.IsNullOrWhiteSpace(message.GetString())));
        });
        Assert.Equal(0, factory.Areas.Writes);
    }

    [Fact]
    public async Task Post_SolicitudValida_LlegaAlServicioYDevuelve201()
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var login = await client.PostAsync("/api/test-contract/session/Dev", null);
        using var response = await client.PostAsJsonAsync("/api/AreasConocimiento", new { nombre = "Área de prueba", descripcion = "Descripción de prueba" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("Área de prueba", body.RootElement.GetProperty("data").GetProperty("nombre").GetString());
        Assert.Equal("Descripción de prueba", body.RootElement.GetProperty("data").GetProperty("descripcion").GetString());
        Assert.Equal(1, factory.Areas.Writes);
    }

    [Fact]
    public async Task Post_ListaInvalida_UsaNombreJsonEIndiceYNoDuplicaErroresDeAnotaciones()
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var response = await client.PostAsJsonAsync("/api/test-contract/usuario", new
        {
            cedula = "0912345678", nombres = "María", apellidos = "Pérez", correoPersonal = "persona@example.test",
            telefono = "0912345678", carreraId = 1, password = "Clave123", rolesIds = new[] { 0 }
        });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var fields = body.RootElement.GetProperty("error").GetProperty("validationErrors");
        Assert.Single(fields.EnumerateObject());
        Assert.NotEmpty(fields.GetProperty("rolesIds[0]").EnumerateArray());
    }

    [Fact]
    public async Task Post_UsuarioConPerfilIncompleto_UsaNombresJsonAnidados()
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var response = await client.PostAsJsonAsync("/api/test-contract/usuario", new
        {
            cedula = "0912345678", nombres = "María", apellidos = "Pérez",
            correoPersonal = "persona@example.test", telefono = "0912345678",
            carreraId = 1, password = "Clave123", rolesIds = new[] { 1 },
            perfilDocente = new { tituloTercerNivel = "", tipoTrabajoTitulacionId = 0, areasConocimientoIds = Array.Empty<int>() }
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var fields = body.RootElement.GetProperty("error").GetProperty("validationErrors");
        Assert.NotEmpty(fields.GetProperty("perfilDocente.tituloTercerNivel").EnumerateArray());
        Assert.NotEmpty(fields.GetProperty("perfilDocente.areasConocimientoIds").EnumerateArray());
    }

    [Fact]
    public async Task Post_UsuarioConFormatoYDuplicados_DevuelveTodosLosCampos()
    {
        await using var factory = new ApiFactory();
        factory.UsuariosValidation.Errors = new Dictionary<string, string[]>
        {
            ["cedula"] = ["La cédula ya está registrada."],
            ["correoPersonal"] = ["El correo personal ya está registrado."]
        };
        using var client = factory.CrearCliente();

        using var response = await client.PostAsJsonAsync("/api/test-contract/usuario", new
        {
            cedula = "0912345678", nombres = "José7", apellidos = "Pérez",
            correoPersonal = "persona@example.test", telefono = "0912345678",
            carreraId = 1, password = "Clave123", rolesIds = new[] { 1 }
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var fields = body.RootElement.GetProperty("error").GetProperty("validationErrors");
        Assert.NotEmpty(fields.GetProperty("nombres").EnumerateArray());
        Assert.NotEmpty(fields.GetProperty("cedula").EnumerateArray());
        Assert.NotEmpty(fields.GetProperty("correoPersonal").EnumerateArray());
    }
}
