using System.Net;
using AGPTUG.Tests.Integration.Api.Infrastructure;

namespace AGPTUG.Tests.Integration.Api;

public sealed class ListOrderContractTests
{
    [Fact]
    public async Task Get_AreasConocimiento_OrdenInvalido_DevuelveErrorPorCampo()
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var login = await client.PostAsync("/api/test-contract/session/Administrador", null);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);

        using var response = await client.GetAsync("/api/AreasConocimiento?orden=999");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("error")
            .GetProperty("validationErrors").TryGetProperty("orden", out _));
    }

    [Theory]
    [InlineData("Desc", 2, 1)]
    [InlineData("Asc", 1, 2)]
    public async Task Get_AreasConocimiento_OrdenaSegunConsulta(string orden, int primero, int segundo)
    {
        await using var factory = new ApiFactory();
        using var client = factory.CrearCliente();
        using var login = await client.PostAsync("/api/test-contract/session/Administrador", null);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);

        using var response = await client.GetAsync($"/api/AreasConocimiento?orden={orden}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var items = json.RootElement.GetProperty("data");
        Assert.Equal(primero, items[0].GetProperty("id").GetInt32());
        Assert.Equal(segundo, items[1].GetProperty("id").GetInt32());
    }
}
