namespace AGPTUG.Data.Repositories.Implementations;

public class PropuestaRepository : IPropuestaRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public PropuestaRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<PropuestaListResponseDto>> GetAllAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Propuestas
                .AsNoTracking()
                .Select(p => new PropuestaListResponseDto
                {
                    Id = p.Id,
                    Titulo = p.Titulo,
                    FechaRegistro = p.FechaRegistro.ToString("yyyy-MM-dd HH:mm:ss"),

                    EstadoAsignacionId = p.Asignacion != null
                        ? p.Asignacion.EstadoAsignacionId
                        : null,

                    EstadoAsignacion = p.Asignacion != null
                        ? p.Asignacion.EstadoAsignacion.Nombre
                        : null,

                    Estudiante1 = new PropuestaEstudianteResponseDto
                    {
                        Id = p.Estudiante1.Id,
                        Cedula = p.Estudiante1.Cedula,
                        Nombres = p.Estudiante1.Nombres,
                        Apellidos = p.Estudiante1.Apellidos
                    },

                    Estudiante2 = p.Estudiante2 == null
                        ? null
                        : new PropuestaEstudianteResponseDto
                        {
                            Id = p.Estudiante2.Id,
                            Cedula = p.Estudiante2.Cedula,
                            Nombres = p.Estudiante2.Nombres,
                            Apellidos = p.Estudiante2.Apellidos
                        }
                })
                .ToListAsync());
    }

    public async Task<PropuestaDetailResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Propuestas
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new PropuestaDetailResponseDto
                {
                    Id = p.Id,
                    Titulo = p.Titulo,
                    ObjetivoGeneral = p.ObjetivoGeneral,
                    ObjetivosEspecificos = p.ObjetivosEspecificos,
                    Alcance = p.Alcance,
                    Documento = p.Documento,

                    Estudiante1 = new PropuestaEstudianteResponseDto
                    {
                        Id = p.Estudiante1.Id,
                        Cedula = p.Estudiante1.Cedula,
                        Nombres = p.Estudiante1.Nombres,
                        Apellidos = p.Estudiante1.Apellidos
                    },

                    Estudiante2 = p.Estudiante2 == null
                        ? null
                        : new PropuestaEstudianteResponseDto
                        {
                            Id = p.Estudiante2.Id,
                            Cedula = p.Estudiante2.Cedula,
                            Nombres = p.Estudiante2.Nombres,
                            Apellidos = p.Estudiante2.Apellidos
                        },

                    Asignacion = p.Asignacion == null
                        ? null
                        : new PropuestaAsignacionResponseDto
                        {
                            Id = p.Asignacion.Id,
                            UsuarioId = p.Asignacion.UsuarioId,
                            Revisor = p.Asignacion.Usuario.Nombres
                                + " " + p.Asignacion.Usuario.Apellidos,
                            EstadoRevisionId = p.Asignacion.Revision.EstadoRevisionId,
                            EstadoRevision = p.Asignacion.Revision.EstadoRevision.Nombre
                        }
                })
                .FirstOrDefaultAsync());
    }

    public async Task<PropuestaResponseDto> CreateAsync(
        PropuestaCreateRequestDto request)
    {
        var propuesta = new Propuesta
        {
            Estudiante1Id = request.Estudiante1Id,
            Estudiante2Id = request.Estudiante2Id,
            Titulo = request.Titulo,
            ObjetivoGeneral = request.ObjetivoGeneral,
            ObjetivosEspecificos = request.ObjetivosEspecificos,
            Alcance = request.Alcance,
            Documento = request.Documento,
            Piloto = request.Piloto,
            Activo = true,
        };

        _context.Propuestas.Add(propuesta);

        await _persistenceService.SaveChangesAsync();

        return new PropuestaResponseDto
        {
            Id = propuesta.Id,
            Titulo = propuesta.Titulo
        };
    }

    public async Task<bool> UpdateAsync(
        int id,
        PropuestaUpdateRequestDto request)
    {
        var propuesta = await _persistenceService.ExecuteAsync(async () =>
            await _context.Propuestas
                .FirstOrDefaultAsync(p => p.Id == id));

        if (propuesta is null)
            return false;

        propuesta.Estudiante1Id = request.Estudiante1Id;
        propuesta.Estudiante2Id = request.Estudiante2Id;
        propuesta.Titulo = request.Titulo;
        propuesta.ObjetivoGeneral = request.ObjetivoGeneral;
        propuesta.ObjetivosEspecificos = request.ObjetivosEspecificos;
        propuesta.Alcance = request.Alcance;
        propuesta.Documento = request.Documento;

        await _persistenceService.SaveChangesAsync();

        return true;
    }
}
