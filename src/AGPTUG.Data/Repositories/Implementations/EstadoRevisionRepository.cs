namespace AGPTUG.Data.Repositories.Implementations;

public class EstadoRevisionRepository : IEstadoRevisionRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public EstadoRevisionRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<EstadoRevisionListResponseDto>> GetAllAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.EstadosRevisiones
                .AsNoTracking()
                .Select(er => new EstadoRevisionListResponseDto
                {
                    Id = er.Id,
                    Nombre = er.Nombre
                })
                .ToListAsync());
    }
}
