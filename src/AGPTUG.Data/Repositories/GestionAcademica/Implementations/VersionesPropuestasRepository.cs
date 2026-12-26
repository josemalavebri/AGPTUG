namespace AGPTUG.Data.Repositories.GestionAcademica.Implementations;

public class VersionesPropuestasRepository : IVersionesPropuestasRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public VersionesPropuestasRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<VersionPropuestaResponseDto>> GetAllByPropuestaAsync(
        int propuestaId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.VersionesPropuestas
                .AsNoTracking()
                .Where(v => v.PropuestaId == propuestaId)
                .OrderByDescending(v => v.NumeroVersion)
                .Select(v => new VersionPropuestaResponseDto
                {
                    Id = v.Id,
                    NumeroVersion = v.NumeroVersion,
                    VersionAnteriorId = v.VersionAnteriorId,
                    SublineaInvestigacionId = v.SublineaInvestigacionId,
                    SublineaInvestigacion = v.SublineaInvestigacion.Nombre,
                    Titulo = v.Titulo,
                    ObjetivoGeneral = v.ObjetivoGeneral,
                    ObjetivosEspecificos = v.ObjetivosEspecificos,
                    Alcance = v.Alcance,
                    Documento = v.Documento,
                    FechaCreacion = v.FechaCreacion,
                    EsActual = v.EsActual
                })
                .ToListAsync();
        });
    }

    public async Task<VersionPropuestaResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.VersionesPropuestas
                .AsNoTracking()
                .Where(v => v.Id == id)
                .Select(v => new VersionPropuestaResponseDto
                {
                    Id = v.Id,
                    NumeroVersion = v.NumeroVersion,
                    VersionAnteriorId = v.VersionAnteriorId,
                    SublineaInvestigacionId = v.SublineaInvestigacionId,
                    SublineaInvestigacion = v.SublineaInvestigacion.Nombre,
                    Titulo = v.Titulo,
                    ObjetivoGeneral = v.ObjetivoGeneral,
                    ObjetivosEspecificos = v.ObjetivosEspecificos,
                    Alcance = v.Alcance,
                    Documento = v.Documento,
                    FechaCreacion = v.FechaCreacion,
                    EsActual = v.EsActual
                })
                .FirstOrDefaultAsync();
        });
    }

    public async Task<VersionPropuestaResponseDto?> CreateAsync(
        int propuestaId,
        VersionPropuestaCreateRequestDto request)
    {
        var versionActual = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.VersionesPropuestas
                .FirstOrDefaultAsync(v =>
                    v.PropuestaId == propuestaId &&
                    v.EsActual);
        });

        if (versionActual is null)
            return null;

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        versionActual.EsActual = false;

        await _persistenceService.SaveChangesAsync();

        var nuevaVersion = new VersionPropuesta
        {
            PropuestaId = propuestaId,
            NumeroVersion = versionActual.NumeroVersion + 1,
            VersionAnteriorId = versionActual.Id,
            SublineaInvestigacionId = request.SublineaInvestigacionId,
            Titulo = request.Titulo,
            ObjetivoGeneral = request.ObjetivoGeneral,
            ObjetivosEspecificos = request.ObjetivosEspecificos,
            Alcance = request.Alcance,
            Documento = request.Documento,
            EsActual = true
        };

        _context.VersionesPropuestas.Add(nuevaVersion);

        await _persistenceService.SaveChangesAsync();

        await transaction.CommitAsync();

        return await GetByIdAsync(nuevaVersion.Id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.VersionesPropuestas
                .AnyAsync(v => v.Id == id);
        });
    }

    public async Task<bool> HasCurrentVersionAsync(int propuestaId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.VersionesPropuestas
                .AnyAsync(v =>
                    v.PropuestaId == propuestaId &&
                    v.EsActual);
        });
    }

    public async Task<bool> BelongsToPropuestaAsync(
        int versionId,
        int propuestaId)
    {
        return await _persistenceService.ExecuteAsync(() =>
            _context.VersionesPropuestas
                .AsNoTracking()
                .AnyAsync(version =>
                    version.Id == versionId &&
                    version.PropuestaId == propuestaId));
    }
}
