
namespace AGPTUG.Data.Repositories.Implementations;

public class RolRepository : IRolRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public RolRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<RolListResponseDto>> GetAllAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Roles
                .AsNoTracking()
                .Select(r => new RolListResponseDto
                {
                    Id = r.Id,
                    Nombre = r.Nombre
                })
                .ToListAsync());
    }
}
