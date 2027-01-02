namespace AGPTUG.Data.Repositories.GestionInvestigacion.Implementations;

public class AreasConocimientoRepository : IAreasConocimientoRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public AreasConocimientoRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<AreaConocimientoResponseDto>> GetAllAsync(OrderQueryDto? query = null)
    {
        var orden = query?.Orden ?? EOrderDirection.Desc;
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.AreasConocimiento
                .AsNoTracking()
                .OrderByDirection(orden, area => area.Id)
                .Select(area => new AreaConocimientoResponseDto
                {
                    Id = area.Id,
                    Nombre = area.Nombre,
                    Descripcion = area.Descripcion
                })
                .ToListAsync());
    }

    public async Task<AreaConocimientoResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.AreasConocimiento
                .AsNoTracking()
                .Where(area => area.Id == id)
                .Select(area => new AreaConocimientoResponseDto
                {
                    Id = area.Id,
                    Nombre = area.Nombre,
                    Descripcion = area.Descripcion
                })
                .FirstOrDefaultAsync());
    }

    public async Task<AreaConocimientoResponseDto> CreateAsync(
        AreaConocimientoCreateRequestDto request)
    {
        var area = new AreaConocimiento
        {
            Nombre = request.Nombre.Trim(),
            Descripcion = request.Descripcion.Trim(),
            Activo = true
        };

        _context.AreasConocimiento.Add(area);
        await _persistenceService.SaveChangesAsync();

        return new AreaConocimientoResponseDto
        {
            Id = area.Id,
            Nombre = area.Nombre,
            Descripcion = area.Descripcion
        };
    }

    public async Task<bool> UpdateAsync(
        int id,
        AreaConocimientoUpdateRequestDto request)
    {
        var area = await _context.AreasConocimiento
            .FirstOrDefaultAsync(item => item.Id == id);

        if (area is null)
            return false;

        area.Nombre = request.Nombre.Trim();
        area.Descripcion = request.Descripcion.Trim();
        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeactivateAsync(int id)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var area = await _context.AreasConocimiento
                .Include(item => item.PerfilesDocentes)
                .FirstOrDefaultAsync(item => item.Id == id);

            if (area is null)
                return false;

            foreach (var relacion in area.PerfilesDocentes)
                relacion.Activo = false;
            area.Activo = false;
            await _persistenceService.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> ExistsByNombreAsync(
        string nombre,
        int? excludedId = null)
    {
        var nombreNormalizado = nombre.Trim().ToUpperInvariant();
        var query = _context.AreasConocimiento
            .IgnoreQueryFilters()
            .AsQueryable();

        if (excludedId.HasValue)
            query = query.Where(area => area.Id != excludedId.Value);

        return await _persistenceService.ExecuteAsync(
            () => query.AnyAsync(area =>
                area.Nombre.ToUpper() == nombreNormalizado));
    }

}
