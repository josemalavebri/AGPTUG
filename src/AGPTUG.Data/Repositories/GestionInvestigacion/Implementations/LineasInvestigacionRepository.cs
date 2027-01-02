namespace AGPTUG.Data.Repositories.GestionInvestigacion.Implementations;

public class LineasInvestigacionRepository
    : ILineasInvestigacionRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public LineasInvestigacionRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<LineaInvestigacionListResponseDto>> GetAllAsync(OrderQueryDto? query = null)
    {
        var orden = query?.Orden ?? EOrderDirection.Desc;
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.LineasInvestigacion
                .AsNoTracking()
                .OrderByDirection(orden, l => l.Id)
                .Select(l => new LineaInvestigacionListResponseDto
                {
                    Id = l.Id,
                    Nombre = l.Nombre,
                    Descripcion = l.Descripcion,
                    TotalSublineas = l.Sublineas.Count()
                })
                .ToListAsync());
    }

    public async Task<List<SublineaInvestigacionResponseDto>>
        GetAllSublineasAsync(CancellationToken cancellationToken)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.SublineasInvestigacion
                .AsNoTracking()
                .Where(s => s.Activo && s.LineaInvestigacion.Activo)
                .OrderBy(s => s.Nombre)
                .Select(s => new SublineaInvestigacionResponseDto
                {
                    Id = s.Id,
                    Nombre = s.Nombre,
                    Descripcion = s.Descripcion,
                    LineaInvestigacionId = s.LineaInvestigacionId
                })
                .ToListAsync(cancellationToken));
    }

    public async Task<LineaInvestigacionDetailResponseDto?> GetByIdAsync(
        int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.LineasInvestigacion
                .AsNoTracking()
                .Where(l => l.Id == id)
                .Select(l => new LineaInvestigacionDetailResponseDto
                {
                    Id = l.Id,
                    Nombre = l.Nombre,
                    Descripcion = l.Descripcion,
                    Sublineas = l.Sublineas
                        .OrderBy(s => s.Nombre)
                        .Select(s => new SublineaInvestigacionResponseDto
                        {
                            Id = s.Id,
                            Nombre = s.Nombre,
                            Descripcion = s.Descripcion,
                            LineaInvestigacionId =
                                s.LineaInvestigacionId
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync());
    }

    public async Task<SublineaInvestigacionResponseDto?>
        GetSublineaByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.SublineasInvestigacion
                .AsNoTracking()
                .Where(s => s.Id == id)
                .Select(s => new SublineaInvestigacionResponseDto
                {
                    Id = s.Id,
                    Nombre = s.Nombre,
                    Descripcion = s.Descripcion,
                    LineaInvestigacionId = s.LineaInvestigacionId
                })
                .FirstOrDefaultAsync());
    }

    public async Task<LineaInvestigacionDetailResponseDto?> CreateAsync(
        LineaInvestigacionCreateRequestDto request)
    {
        var linea = new LineaInvestigacion
        {
            Nombre = request.Nombre.Trim(),
            Descripcion = request.Descripcion
        };

        _context.LineasInvestigacion.Add(linea);

        await _persistenceService.SaveChangesAsync();

        return new LineaInvestigacionDetailResponseDto
        {
            Id = linea.Id,
            Nombre = linea.Nombre,
            Descripcion = linea.Descripcion
        };
    }

    public async Task<bool> UpdateAsync(
        int id,
        LineaInvestigacionUpdateRequestDto request)
    {
        var linea = await _context.LineasInvestigacion
            .FirstOrDefaultAsync(l => l.Id == id);

        if (linea is null)
            return false;

        linea.Nombre = request.Nombre.Trim();
        linea.Descripcion = request.Descripcion;

        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<SublineaInvestigacionResponseDto?>
        CreateSublineaAsync(SublineaInvestigacionCreateRequestDto request)
    {
        var sublinea = new SublineaInvestigacion
        {
            Nombre = request.Nombre.Trim(),
            Descripcion = request.Descripcion,
            LineaInvestigacionId = request.LineaInvestigacionId
        };

        _context.SublineasInvestigacion.Add(sublinea);

        await _persistenceService.SaveChangesAsync();

        return new SublineaInvestigacionResponseDto
        {
            Id = sublinea.Id,
            Nombre = sublinea.Nombre,
            Descripcion = sublinea.Descripcion,
            LineaInvestigacionId = sublinea.LineaInvestigacionId
        };
    }

    public async Task<bool> UpdateSublineaAsync(
        int id,
        SublineaInvestigacionUpdateRequestDto request)
    {
        var sublinea = await _context.SublineasInvestigacion
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sublinea is null)
            return false;

        sublinea.Nombre = request.Nombre.Trim();
        sublinea.Descripcion = request.Descripcion;
        sublinea.LineaInvestigacionId = request.LineaInvestigacionId;

        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var linea = await _context.LineasInvestigacion
            .FirstOrDefaultAsync(item => item.Id == id);

        if (linea is null)
            return false;

        linea.Activo = false;
        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteSublineaAsync(int id)
    {
        var sublinea = await _context.SublineasInvestigacion
            .FirstOrDefaultAsync(item => item.Id == id);

        if (sublinea is null)
            return false;

        sublinea.Activo = false;
        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(
            () => _context.LineasInvestigacion
                .AnyAsync(l => l.Id == id));
    }

    public async Task<bool> ExistsSublineaAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(
            () => _context.SublineasInvestigacion
                .AnyAsync(s => s.Id == id));
    }

    public async Task<bool> ExistsByNombreAsync(
        string nombre,
        int? excludedId = null)
    {
        var nombreNormalizado = nombre.Trim().ToUpperInvariant();
        var query = _context.LineasInvestigacion
            .IgnoreQueryFilters()
            .AsQueryable();

        if (excludedId.HasValue)
            query = query.Where(linea => linea.Id != excludedId.Value);

        return await _persistenceService.ExecuteAsync(
            () => query.AnyAsync(linea =>
                linea.Nombre.ToUpper() == nombreNormalizado));
    }

    public async Task<bool> ExistsSublineaByNombreAsync(
        int lineaId,
        string nombre,
        int? excludedId = null)
    {
        var nombreNormalizado = nombre.Trim().ToUpperInvariant();
        var query = _context.SublineasInvestigacion
            .IgnoreQueryFilters()
            .Where(sublinea => sublinea.LineaInvestigacionId == lineaId)
            .AsQueryable();

        if (excludedId.HasValue)
            query = query.Where(sublinea => sublinea.Id != excludedId.Value);

        return await _persistenceService.ExecuteAsync(
            () => query.AnyAsync(sublinea =>
                sublinea.Nombre.ToUpper() == nombreNormalizado));
    }

    public async Task<bool> HasSublineasAsync(int lineaId)
    {
        return await _persistenceService.ExecuteAsync(
            () => _context.SublineasInvestigacion
                .AnyAsync(sublinea =>
                    sublinea.LineaInvestigacionId == lineaId));
    }

    public async Task<bool> HasVersionesAsync(int sublineaId)
    {
        return await _persistenceService.ExecuteAsync(
            () => _context.VersionesPropuestas
                .IgnoreQueryFilters()
                .AnyAsync(version =>
                    version.SublineaInvestigacionId == sublineaId));
    }
}
