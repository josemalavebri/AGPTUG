namespace AGPTUG.Data.Repositories.GestionAcademica.Implementations;

public class EstudiantesRepository : IEstudiantesRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public EstudiantesRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<EstudianteListResponseDto>> GetAllAsync(
        EstudianteQueryDto query)
    {
        return await ConsultarAsync(query, null);
    }

    public async Task<List<EstudianteListResponseDto>> GetParaSelectorAsync(
        string? buscar)
    {
        return await ConsultarAsync(new EstudianteQueryDto
        {
            Buscar = buscar,
            Activo = true
        }, 5);
    }

    private async Task<List<EstudianteListResponseDto>> ConsultarAsync(
        EstudianteQueryDto query,
        int? limite)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var consulta = _context.Estudiantes
                .AsNoTracking()
                .AsQueryable();

            if (query.Activo.HasValue)
            {
                consulta = consulta.Where(e =>
                    e.Activo == query.Activo.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.Buscar))
            {
                var termino = query.Buscar.Trim();

                consulta = consulta.Where(e =>
                    e.Persona.Cedula.Contains(termino) ||
                    e.Persona.Nombres.Contains(termino) ||
                    e.Persona.Apellidos.Contains(termino) ||
                    e.Persona.CorreoPersonal.Contains(termino) ||
                    (e.Persona.CorreoInstitucional != null && e.Persona.CorreoInstitucional.Contains(termino)) ||
                    e.Persona.Carrera.Nombre.Contains(termino));
            }

            consulta = consulta.OrderByDirection(query.Orden, e => e.Id);
            if (limite.HasValue)
                consulta = consulta.Take(limite.Value);

            return await consulta
                .Select(e => new EstudianteListResponseDto
                {
                    Id = e.Id,
                    Cedula = e.Persona.Cedula,
                    Nombres = e.Persona.Nombres,
                    Apellidos = e.Persona.Apellidos,
                    Telefono = e.Persona.Telefono,
                    Correo = e.Persona.CorreoInstitucional ?? string.Empty,
                    CorreoPersonal = e.Persona.CorreoPersonal,
                    CorreoInstitucional = e.Persona.CorreoInstitucional ?? string.Empty,
                    CarreraId = e.Persona.CarreraId,
                    Carrera = e.Persona.Carrera.Nombre,
                    Activo = e.Activo
                })
                .ToListAsync();
        });
    }

    public async Task<EstudianteDetailResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Estudiantes
                .AsNoTracking()
                .Where(e => e.Id == id)
                .Select(e => new EstudianteDetailResponseDto
                {
                    Id = e.Id,
                    Cedula = e.Persona.Cedula,
                    Nombres = e.Persona.Nombres,
                    Apellidos = e.Persona.Apellidos,
                    Correo = e.Persona.CorreoInstitucional ?? string.Empty,
                    CorreoPersonal = e.Persona.CorreoPersonal,
                    CorreoInstitucional = e.Persona.CorreoInstitucional ?? string.Empty,
                    Telefono = e.Persona.Telefono,
                    CarreraId = e.Persona.CarreraId,
                    Carrera = e.Persona.Carrera.Nombre,
                    Activo = e.Activo
                })
                .FirstOrDefaultAsync());
    }

    public async Task<EstudianteResponseDto?> GetByCedulaAsync(
        string cedula)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Estudiantes
                .AsNoTracking()
                .Where(e => e.Persona.Cedula == cedula)
                .Select(e => new EstudianteResponseDto
                {
                    Id = e.Id,
                    Cedula = e.Persona.Cedula,
                    Nombres = e.Persona.Nombres,
                    Apellidos = e.Persona.Apellidos,
                    Correo = e.Persona.CorreoInstitucional ?? string.Empty,
                    CorreoPersonal = e.Persona.CorreoPersonal,
                    CorreoInstitucional = e.Persona.CorreoInstitucional ?? string.Empty,
                    CarreraId = e.Persona.CarreraId,
                    Carrera = e.Persona.Carrera.Nombre
                })
                .FirstOrDefaultAsync());
    }

    public async Task<EstudianteResponseDto?> CreateAsync(EstudianteCreateRequestDto request)
    {
        var persona = await _context.Personas.IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Cedula == request.Cedula);
        if (persona is null)
        {
            persona = new Persona
            {
                Cedula = request.Cedula,
                Nombres = request.Nombres,
                Apellidos = request.Apellidos,
                CorreoPersonal = request.CorreoPersonal.Trim(),
                CorreoInstitucional = request.CorreoInstitucional.Trim(),
                Telefono = request.Telefono,
                CarreraId = request.CarreraId,
                Activo = true
            };
        }
        else
        {
            persona.Nombres = request.Nombres;
            persona.Apellidos = request.Apellidos;
            persona.CorreoPersonal = request.CorreoPersonal.Trim();
            persona.CorreoInstitucional = request.CorreoInstitucional.Trim();
            persona.Telefono = request.Telefono;
            persona.CarreraId = request.CarreraId;
        }
        var estudiante = new Estudiante
        {
            Persona = persona,
            Activo = true
        };

        _context.Estudiantes.Add(estudiante);

        await _persistenceService.SaveChangesAsync();

        return new EstudianteResponseDto
        {
            Id = estudiante.Id,
            Cedula = estudiante.Persona.Cedula,
            Nombres = estudiante.Persona.Nombres,
            Apellidos = estudiante.Persona.Apellidos,
            Correo = persona.CorreoInstitucional ?? string.Empty,
            CorreoPersonal = persona.CorreoPersonal,
            CorreoInstitucional = persona.CorreoInstitucional ?? string.Empty,
            Telefono = estudiante.Persona.Telefono,
            CarreraId = estudiante.Persona.CarreraId
        };
    }

    public async Task<EstudianteResponseDto?> UpdateAsync(
        int id,
        EstudianteUpdateRequestDto request)
    {
        var estudiante = await _context.Estudiantes
            .Include(e => e.Persona)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (estudiante is null)
            return null;

        estudiante.Persona.CorreoPersonal = request.CorreoPersonal.Trim();
        estudiante.Persona.CorreoInstitucional = request.CorreoInstitucional.Trim();
        estudiante.Persona.Nombres = request.Nombres;
        estudiante.Persona.Apellidos = request.Apellidos;
        estudiante.Persona.Cedula = request.Cedula;
        estudiante.Persona.Telefono = request.Telefono;
        estudiante.Persona.CarreraId = request.CarreraId;

        await _persistenceService.SaveChangesAsync();

        return new EstudianteResponseDto
        {
            Id = estudiante.Id,
            Cedula = estudiante.Persona.Cedula,
            Nombres = estudiante.Persona.Nombres,
            Apellidos = estudiante.Persona.Apellidos,
            Correo = estudiante.Persona.CorreoInstitucional ?? string.Empty,
            CorreoPersonal = estudiante.Persona.CorreoPersonal,
            CorreoInstitucional = estudiante.Persona.CorreoInstitucional ?? string.Empty,
            Telefono = estudiante.Persona.Telefono,
            CarreraId = estudiante.Persona.CarreraId
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var estudiante = await _context.Estudiantes
            .Include(e => e.Persona)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (estudiante is null)
            return false;

        estudiante.Activo = false;
        estudiante.Persona.Activo = false;
        await _persistenceService.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(
            () => _context.Estudiantes
                .AnyAsync(e => e.Id == id));
    }

    public async Task<bool> ExistsByCedulaAsync(string cedula)
    {
        return await _persistenceService.ExecuteAsync(
            () => _context.Estudiantes.IgnoreQueryFilters()
                .AnyAsync(e => e.Persona.Cedula == cedula));
    }

    public async Task<bool> HasParticipationInCycleAsync(
        int estudianteId,
        int cicloAcademicoId)
    {
        return await _persistenceService.ExecuteAsync(
            () => _context.ParticipacionesPropuestas.AnyAsync(p =>
                p.EstudianteId == estudianteId &&
                p.CicloAcademicoId == cicloAcademicoId));
    }

    public async Task<bool> HasProposalsAsync(int estudianteId)
    {
        return await _persistenceService.ExecuteAsync(
            () => _context.ParticipacionesPropuestas
                .AnyAsync(p => p.EstudianteId == estudianteId));
    }
}
