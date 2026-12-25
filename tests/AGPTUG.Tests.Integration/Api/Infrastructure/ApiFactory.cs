using AGPTUG.Business.Services.GestionInvestigacion.Interfaces;
using AGPTUG.Models.GestionInvestigacion.AreasConocimiento.Request;
using AGPTUG.Models.GestionInvestigacion.AreasConocimiento.Response;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AGPTUG.Tests.Integration.Api.Infrastructure;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public AreasServiceDouble Areas { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Server=127.0.0.1,1;Database=UnusedTests;User Id=unused;Password=Unused123!;Connect Timeout=1;TrustServerCertificate=True",
                ["SimilarityApi:BaseUrl"] = "http://127.0.0.1:1"
            }));
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IAreasConocimientoService>();
            services.AddSingleton<IAreasConocimientoService>(Areas);
            services.AddControllers().AddApplicationPart(typeof(ContractProbeController).Assembly);
        });
    }

    public HttpClient CrearCliente() => CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false
    });
}

public sealed class AreasServiceDouble : IAreasConocimientoService
{
    public int Writes { get; private set; }
    public Task<List<AreaConocimientoResponseDto>> GetAllAsync() => Task.FromResult(new List<AreaConocimientoResponseDto>());
    public Task<AreaConocimientoResponseDto?> GetByIdAsync(int id) => Task.FromResult<AreaConocimientoResponseDto?>(new() { Id = id, Nombre = "Área de prueba" });
    public Task<AreaConocimientoResponseDto> CreateAsync(AreaConocimientoCreateRequestDto request)
    {
        Writes++;
        return Task.FromResult(new AreaConocimientoResponseDto { Id = 1, Nombre = request.Nombre });
    }
    public Task<bool> UpdateAsync(int id, AreaConocimientoUpdateRequestDto request) { Writes++; return Task.FromResult(true); }
    public Task<bool> DeleteAsync(int id) { Writes++; return Task.FromResult(true); }
}
