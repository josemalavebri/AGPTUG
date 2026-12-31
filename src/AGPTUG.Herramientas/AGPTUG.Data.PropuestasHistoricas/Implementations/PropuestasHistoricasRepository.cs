namespace AGPTUG.Data.PropuestasHistoricas.Implementations;

public class PropuestasHistoricasRepository : IPropuestasHistoricasRepository
{
    private readonly PropuestasHistoricasDbContext _context;

    public PropuestasHistoricasRepository(PropuestasHistoricasDbContext context)
    {
        _context = context;
    }


    public async Task<PagedResult<PropuestaHistoricaDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search,
        EOrderDirection orden = EOrderDirection.Desc)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page));

        if (pageSize < 1)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        var query = _context.PropuestasHistoricas
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();

            query = query.Where(p =>
                (p.Titulo != null && p.Titulo.Contains(term)) ||
                (p.Autores != null && p.Autores.Contains(term)) ||
                (p.Tutor != null && p.Tutor.Contains(term)) ||
                (p.Carrera != null && p.Carrera.Contains(term)) ||
                (p.Estudiantes != null && p.Estudiantes.Contains(term)) ||
                (p.Numero != null && p.Numero.Contains(term))
            );
        }

        var totalRecords = await query.CountAsync();

        var ordenados = orden == EOrderDirection.Asc
            ? query.OrderBy(p => p.Id)
            : query.OrderByDescending(p => p.Id);
        var items = await ordenados
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PropuestaHistoricaDto
            {
                Id = p.Id,
                Carrera = string.IsNullOrWhiteSpace(p.Carrera) ? "Sin Carrera" : p.Carrera,
                Numero = p.Numero,
                CodigoInventario = p.CodigoInventario,
                FechaIngresoBiblioteca = p.FechaIngresoBiblioteca,
                Ejemplares = p.Ejemplares,
                Titulo = string.IsNullOrWhiteSpace(p.Titulo) ? "Sin titulo" : p.Titulo,
                Autores = p.Autores,
                Tutor = p.Tutor,
                AnioPublicacion = p.AnioPublicacion,
                Cd = p.Cd,
                EstadoRepositorio = p.EstadoRepositorio,
                Url = p.Url,
                Estudiantes = p.Estudiantes,
                Estado = p.Estado
            })
            .ToListAsync();

        return new PagedResult<PropuestaHistoricaDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                (double)totalRecords / pageSize)
        };
    }


    public async Task<PropuestaHistoricaDto?> GetByIdAsync(int id)
    {
        return await _context.PropuestasHistoricas
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PropuestaHistoricaDto
            {
                Id = p.Id,
                Carrera = string.IsNullOrWhiteSpace(p.Carrera) ? "Sin Carrera" : p.Carrera,
                Numero = p.Numero,
                CodigoInventario = p.CodigoInventario,
                FechaIngresoBiblioteca = p.FechaIngresoBiblioteca,
                Ejemplares = p.Ejemplares,
                Titulo = string.IsNullOrWhiteSpace(p.Titulo) ? "Sin titulo" : p.Titulo,
                Autores = p.Autores,
                Tutor = p.Tutor,
                AnioPublicacion = p.AnioPublicacion,
                Cd = p.Cd,
                EstadoRepositorio = p.EstadoRepositorio,
                Url = p.Url,
                Estudiantes = p.Estudiantes,
                Estado = p.Estado
            })
            .FirstOrDefaultAsync();
    }
}
