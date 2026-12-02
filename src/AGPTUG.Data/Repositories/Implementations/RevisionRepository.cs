namespace AGPTUG.Data.Repositories.Implementations;

public class RevisionRepository : IRevisionRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public RevisionRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<RevisionListResponseDto>> GetAllAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Revisiones
                .AsNoTracking()
                .Select(r => new RevisionListResponseDto
                {
                    AsignacionId = r.AsignacionId,
                    PropuestaId = r.Asignacion.PropuestaId,
                    TituloPropuesta = r.Asignacion.Propuesta.Titulo,
                    EstadoRevisionId = r.EstadoRevisionId,
                    EstadoRevision = r.EstadoRevision.Nombre,
                    Observacion = r.Observacion
                })
                .ToListAsync());
    }

    public async Task<RevisionDetailResponseDto?> GetByAsignacionIdAsync(
        int asignacionId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Revisiones
                .AsNoTracking()
                .Where(r => r.AsignacionId == asignacionId)
                .Select(r => new RevisionDetailResponseDto
                {
                    AsignacionId = r.AsignacionId,
                    EstadoRevisionId = r.EstadoRevisionId,
                    EstadoRevision = r.EstadoRevision.Nombre,
                    Observacion = r.Observacion,

                    Fases = r.Fases
                        .Select(fr => new RevisionFaseResponseDto
                        {
                            Id = fr.Id,
                            FaseId = fr.FaseId,
                            Nombre = fr.Fase.Nombre,
                            FechaInicio = fr.FechaInicio
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync());
    }

    public async Task<bool> UpdateAsync(
        int asignacionId,
        RevisionUpdateRequestDto request)
    {
        var revision = await _persistenceService.ExecuteAsync(async () =>
            await _context.Revisiones
                .FirstOrDefaultAsync(r => r.AsignacionId == asignacionId));

        if (revision is null)
            return false;

        revision.EstadoRevisionId = request.EstadoRevisionId;
        revision.Observacion = request.Observacion;

        await _persistenceService.SaveChangesAsync();

        return true;
    }
}
