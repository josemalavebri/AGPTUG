using AGPTUG.Business.Services.GestionInvestigacion.Interfaces;
using AGPTUG.Business.Services.GestionUsuarios.Interfaces;
using AGPTUG.Business.Services.RevisionAcademica.Interfaces;
using AGPTUG.Models.GestionUsuarios.PerfilUsuario.Request;
using AGPTUG.Models.GestionUsuarios.PerfilUsuario.Response;
using AGPTUG.Models.GestionInvestigacion.AreasConocimiento.Request;
using AGPTUG.Models.GestionInvestigacion.AreasConocimiento.Response;
using AGPTUG.Models.RevisionAcademica.Revisiones.Request;
using AGPTUG.Models.RevisionAcademica.Revisiones.Response;
using AGPTUG.Shared.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace AGPTUG.Tests.Integration.Api.Infrastructure;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public AreasServiceDouble Areas { get; } = new();
    public RevisionesServiceDouble Revisiones { get; } = new();
    public PerfilUsuarioServiceDouble Perfiles { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseContentRoot(GetWebContentRoot());
        builder.ConfigureLogging(logging => logging.ClearProviders());
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Server=127.0.0.1,1;Database=UnusedTests;User Id=unused;Password=Unused123!;Connect Timeout=1;TrustServerCertificate=True",
                ["SimilarityApi:BaseUrl"] = "http://127.0.0.1:1"
            }));
        builder.ConfigureServices(services =>
        {
            var keysPath = Path.Combine(Path.GetTempPath(), "AGPTUG.Tests.Keys");
            Directory.CreateDirectory(keysPath);
            services.AddDataProtection()
                .PersistKeysToFileSystem(new DirectoryInfo(keysPath));
            services.RemoveAll<IAreasConocimientoService>();
            services.AddSingleton<IAreasConocimientoService>(Areas);
            services.RemoveAll<IRevisionesService>();
            services.AddSingleton<IRevisionesService>(Revisiones);
            services.RemoveAll<IPerfilUsuarioService>();
            services.AddSingleton<IPerfilUsuarioService>(Perfiles);
            services.AddControllers().AddApplicationPart(typeof(ContractProbeController).Assembly);
        });
    }

    private static string GetWebContentRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "AGPTUG.slnx")))
                return Path.Combine(directory.FullName, "src", "AGPTUG.Web");

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("No se encontró la raíz de AGPTUG.");
    }

    public HttpClient CrearCliente() => CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false
    });
}

public sealed class RevisionesServiceDouble : IRevisionesService
{
    public int? LastUsuarioId { get; private set; }
    public Task<List<RevisionListResponseDto>> GetAllByUsuarioAsync(UsuarioActor usuario)
    {
        LastUsuarioId = usuario.Id;
        return Task.FromResult(new List<RevisionListResponseDto>());
    }
    public Task<List<RevisionResponseDto>> GetAllAsync(UsuarioActor actor, RevisionQueryDto query) => throw new NotImplementedException();
    public Task<RevisionDetailResponseDto?> GetDetailByAsignacionAsync(UsuarioActor actor, int asignacionId) => throw new NotImplementedException();
    public Task<RevisionResponseDto?> GetByIdAsync(UsuarioActor actor, int id) => throw new NotImplementedException();
    public Task<RevisionResponseDto?> CreateAsync(UsuarioActor actor, int asignacionId, RevisionCreateRequestDto request) => throw new NotImplementedException();
    public Task<RevisionResponseDto?> RequestReviewerChangeAsync(UsuarioActor actor, int asignacionId, RevisionCreateRequestDto request) => throw new NotImplementedException();
    public Task<bool> UpdateAsync(UsuarioActor actor, int id, RevisionUpdateRequestDto request) => throw new NotImplementedException();
    public Task<bool> ExistsAsync(int id) => throw new NotImplementedException();
    public Task<bool> ExistsByVersionAsync(int versionPropuestaId) => throw new NotImplementedException();
    public Task<List<ObservacionResponseDto>> GetObservacionesAsync(UsuarioActor actor, int revisionId) => throw new NotImplementedException();
    public Task<ObservacionResponseDto?> CreateObservacionAsync(UsuarioActor actor, ObservacionCreateRequestDto request) => throw new NotImplementedException();
}

public sealed class PerfilUsuarioServiceDouble : IPerfilUsuarioService
{
    public int? LastDetailUsuarioId { get; private set; }
    public Task<PerfilUsuarioEditResponseDto?> GetByUsuarioIdAsync(UsuarioActor usuario) => throw new NotImplementedException();
    public Task<PerfilUsuarioDetailResponseDto?> GetDetailByUsuarioIdAsync(UsuarioActor actor, int usuarioId)
    {
        LastDetailUsuarioId = usuarioId;
        return Task.FromResult<PerfilUsuarioDetailResponseDto?>(new PerfilUsuarioDetailResponseDto());
    }
    public Task<bool> UpdateAsync(UsuarioActor usuario, PerfilUsuarioUpdateRequestDto request) => throw new NotImplementedException();
    public Task<bool> UpdatePasswordAsync(UsuarioActor usuario, PerfilUsuarioPasswordUpdateRequestDto request) => throw new NotImplementedException();
}

public sealed class AreasServiceDouble : IAreasConocimientoService
{
    public int Writes { get; private set; }
    public Task<List<AreaConocimientoResponseDto>> GetAllAsync(UsuarioActor actor) => Task.FromResult(new List<AreaConocimientoResponseDto>());
    public Task<AreaConocimientoResponseDto?> GetByIdAsync(UsuarioActor actor, int id) => Task.FromResult<AreaConocimientoResponseDto?>(new() { Id = id, Nombre = "Área de prueba" });
    public Task<AreaConocimientoResponseDto> CreateAsync(UsuarioActor actor, AreaConocimientoCreateRequestDto request)
    {
        Writes++;
        return Task.FromResult(new AreaConocimientoResponseDto { Id = 1, Nombre = request.Nombre });
    }
    public Task<bool> UpdateAsync(UsuarioActor actor, int id, AreaConocimientoUpdateRequestDto request) { Writes++; return Task.FromResult(true); }
    public Task<bool> DeleteAsync(UsuarioActor actor, int id) { Writes++; return Task.FromResult(true); }
}
