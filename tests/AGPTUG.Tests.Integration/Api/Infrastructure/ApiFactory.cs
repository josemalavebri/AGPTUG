using AGPTUG.Business.Services.GestionInvestigacion.Interfaces;
using AGPTUG.Business.Services.GestionUsuarios.Interfaces;
using AGPTUG.Business.Services.RevisionAcademica.Interfaces;
using AGPTUG.Models.GestionUsuarios.PerfilUsuario.Request;
using AGPTUG.Models.GestionUsuarios.PerfilUsuario.Response;
using AGPTUG.Models.GestionInvestigacion.AreasConocimiento.Request;
using AGPTUG.Models.GestionInvestigacion.AreasConocimiento.Response;
using AGPTUG.Models.Common.Query;
using AGPTUG.Models.RevisionAcademica.Revisiones.Request;
using AGPTUG.Models.RevisionAcademica.Revisiones.Response;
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
    public PerfilDocenteServiceDouble PerfilesDocentes { get; } = new();
    public UsuarioCreateValidationServiceDouble UsuariosValidation { get; } = new();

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
            services.RemoveAll<IPerfilDocenteService>();
            services.AddSingleton<IPerfilDocenteService>(PerfilesDocentes);
            services.RemoveAll<IUsuarioCreateValidationService>();
            services.AddSingleton<IUsuarioCreateValidationService>(UsuariosValidation);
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

public sealed class UsuarioCreateValidationServiceDouble : IUsuarioCreateValidationService
{
    public IReadOnlyDictionary<string, string[]> Errors { get; set; }
        = new Dictionary<string, string[]>();

    public Task<IReadOnlyDictionary<string, string[]>> GetCreateErrorsAsync(
        UsuarioCreateRequestDto request) => Task.FromResult(Errors);
}

public sealed class RevisionesServiceDouble : IRevisionesService
{
    public int? LastUsuarioId { get; private set; }
    public int? LastPropietarioRequeridoId { get; private set; }
    public Task<List<RevisionListResponseDto>> GetAllByUsuarioAsync(int usuarioId, OrderQueryDto? query = null)
    {
        LastUsuarioId = usuarioId;
        return Task.FromResult(new List<RevisionListResponseDto>());
    }
    public Task<List<RevisionResponseDto>> GetAllAsync(RevisionQueryDto query, int? propietarioRequeridoId)
    {
        LastPropietarioRequeridoId = propietarioRequeridoId;
        return Task.FromResult(new List<RevisionResponseDto>());
    }
    public Task<RevisionDetailResponseDto?> GetDetailByAsignacionAsync(int asignacionId, int? propietarioRequeridoId) => throw new NotImplementedException();
    public Task<RevisionResponseDto?> GetByIdAsync(int id, int? propietarioRequeridoId) => throw new NotImplementedException();
    public Task<RevisionResponseDto?> CreateAsync(int asignacionId, RevisionCreateRequestDto request, int? propietarioRequeridoId) => throw new NotImplementedException();
    public Task<RevisionResponseDto?> RequestReviewerChangeAsync(int asignacionId, RevisionCreateRequestDto request, int? propietarioRequeridoId) => throw new NotImplementedException();
    public Task<bool> UpdateAsync(int id, RevisionUpdateRequestDto request, int? propietarioRequeridoId) => throw new NotImplementedException();
    public Task<bool> ExistsAsync(int id) => throw new NotImplementedException();
    public Task<bool> ExistsByVersionAsync(int versionPropuestaId) => throw new NotImplementedException();
    public Task<List<ObservacionResponseDto>> GetObservacionesAsync(int revisionId, int? propietarioRequeridoId) => throw new NotImplementedException();
    public Task<ObservacionResponseDto?> CreateObservacionAsync(ObservacionCreateRequestDto request, int? propietarioRequeridoId) => throw new NotImplementedException();
}

public sealed class PerfilUsuarioServiceDouble : IPerfilUsuarioService
{
    public int? LastDetailUsuarioId { get; private set; }
    public Task<PerfilUsuarioEditResponseDto?> GetByUsuarioIdAsync(int usuarioId) => throw new NotImplementedException();
    public Task<PerfilUsuarioDetailResponseDto?> GetDetailByUsuarioIdAsync(int usuarioId)
    {
        LastDetailUsuarioId = usuarioId;
        return Task.FromResult<PerfilUsuarioDetailResponseDto?>(new PerfilUsuarioDetailResponseDto());
    }
    public Task<bool> UpdateAsync(int usuarioId, PerfilUsuarioUpdateRequestDto request) => throw new NotImplementedException();
    public Task<bool> UpdatePasswordAsync(int usuarioId, PerfilUsuarioPasswordUpdateRequestDto request) => throw new NotImplementedException();
}

public sealed class AreasServiceDouble : IAreasConocimientoService
{
    public int Writes { get; private set; }
    public Task<List<AreaConocimientoResponseDto>> GetAllAsync(OrderQueryDto? query = null) =>
        Task.FromResult((query?.Orden == EOrderDirection.Asc
            ? new[] { 1, 2 } : new[] { 2, 1 })
            .Select(id => new AreaConocimientoResponseDto { Id = id, Nombre = $"Área {id}" })
            .ToList());
    public Task<AreaConocimientoResponseDto?> GetByIdAsync(int id) => Task.FromResult<AreaConocimientoResponseDto?>(new() { Id = id, Nombre = "Área de prueba" });
    public Task<AreaConocimientoResponseDto> CreateAsync(AreaConocimientoCreateRequestDto request)
    {
        Writes++;
        return Task.FromResult(new AreaConocimientoResponseDto { Id = 1, Nombre = request.Nombre, Descripcion = request.Descripcion });
    }
    public Task<bool> UpdateAsync(int id, AreaConocimientoUpdateRequestDto request) { Writes++; return Task.FromResult(true); }
    public Task<bool> DeleteAsync(int id) { Writes++; return Task.FromResult(true); }
}
