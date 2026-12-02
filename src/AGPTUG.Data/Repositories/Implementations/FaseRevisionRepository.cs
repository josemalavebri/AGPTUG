namespace AGPTUG.Data.Repositories.Implementations;

public class FaseRevisionRepository : IFaseRevisionRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public FaseRevisionRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<FaseRevisionListResponseDto>> GetByRevisionIdAsync(
        int revisionId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.FasesRevisiones
                .AsNoTracking()
                .Where(fr => fr.RevisionId == revisionId)
                .Select(fr => new FaseRevisionListResponseDto
                {
                    Id = fr.Id,
                    RevisionId = fr.RevisionId,
                    FaseId = fr.FaseId,
                    NombreFase = fr.Fase.Nombre,
                    FechaInicio = fr.FechaInicio
                })
                .ToListAsync());
    }

    public async Task<FaseRevisionResponseDto> CreateAsync(
        FaseRevisionCreateRequestDto request)
    {
        var faseRevision = new FaseRevision
        {
            RevisionId = request.RevisionId,
            FaseId = request.FaseId
        };

        _context.FasesRevisiones.Add(faseRevision);

        await _persistenceService.SaveChangesAsync();

        return new FaseRevisionResponseDto
        {
            Id = faseRevision.Id,
            RevisionId = faseRevision.RevisionId,
            FaseId = faseRevision.FaseId,
            FechaInicio = faseRevision.FechaInicio
        };
    }
}
