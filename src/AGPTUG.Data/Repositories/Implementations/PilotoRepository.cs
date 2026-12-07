namespace AGPTUG.Data.Repositories.Implementations;

public class PilotoRepository : IPilotoRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public PilotoRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<PilotoListResponseDto>> GetAllAsync(
     PilotoQueryDto query)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var pilotos = _context.Pilotos
                .AsNoTracking()
                .AsQueryable();

            if (query.CicloInicioId.HasValue)
            {
                pilotos = pilotos.Where(p =>
                    p.CicloInicioId == query.CicloInicioId.Value);
            }

            if (query.Activo.HasValue)
            {
                pilotos = pilotos.Where(p =>
                    p.Activo == query.Activo.Value);
            }

            if (query.CicloAcademicoId.HasValue)
            {
                pilotos = pilotos.Where(p =>
                    p.PropuestasDerivadas.Any(propuesta =>
                        propuesta.CicloAcademicoId ==
                        query.CicloAcademicoId.Value));
            }

            return await pilotos
                .OrderByDescending(p => p.CicloInicio.FechaInicio)
                .Select(p => new PilotoListResponseDto
                {
                    Id = p.Id,
                    VersionPropuestaId = p.VersionPropuestaId,
                    Titulo = p.VersionPropuesta.Titulo,
                    CicloInicioId = p.CicloInicioId,
                    CicloInicio = p.CicloInicio.Nombre,
                    Activo = p.Activo
                })
                .ToListAsync();
        });
    }



    public async Task<List<PilotoListResponseDto>> GetAllCoordinacionAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var cicloVigente = await GetCicloVigenteAsync();

            if (cicloVigente is null)
                return [];

            var ciclos = await _context.CiclosAcademicos
                .AsNoTracking()
                .OrderBy(c => c.FechaInicio)
                .ThenBy(c => c.Id)
                .ToListAsync();

            var posicionVigente = ciclos.FindIndex(
                c => c.Id == cicloVigente.Id);

            var ciclosAnterioresYActuales = ciclos
                .Take(posicionVigente + 1)
                .Select(c => c.Id)
                .ToList();

            var pilotos = await _context.Pilotos
                .AsNoTracking()
                .Where(p => ciclosAnterioresYActuales.Contains(p.CicloInicioId))
                .Select(p => new
                {
                    p.Id,
                    p.VersionPropuestaId,
                    Titulo = p.VersionPropuesta.Titulo,
                    p.CicloInicioId,
                    CicloInicio = p.CicloInicio.Nombre,
                    p.FechaCreacion,
                    p.Activo,
                    TotalPropuestasRelacionadas = p.PropuestasDerivadas.Count()
                })
                .ToListAsync();

            var resultado = new List<PilotoListResponseDto>();

            foreach (var piloto in pilotos)
            {
                var ciclosVigencia = await GetCiclosVigenciaAsync(
                    piloto.CicloInicioId);

                resultado.Add(new PilotoListResponseDto
                {
                    Id = piloto.Id,
                    VersionPropuestaId = piloto.VersionPropuestaId,
                    Titulo = piloto.Titulo,
                    CicloInicioId = piloto.CicloInicioId,
                    CicloInicio = piloto.CicloInicio,
                    FechaCreacion = piloto.FechaCreacion,
                    Activo = piloto.Activo,
                    EstadoVigencia = CalcularEstadoVigencia(
                        cicloVigente.Id,
                        ciclosVigencia),
                    TotalPropuestasRelacionadas =
                        piloto.TotalPropuestasRelacionadas
                });
            }

            return resultado
                .OrderBy(p => p.EstadoVigencia == "Vencido")
                .ThenBy(p => p.Titulo)
                .ToList();
        });
    }


    public async Task<PilotoDetailResponseDto?> GetDetailCoordinacionAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var piloto = await _context.Pilotos
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new
                {
                    p.Id,
                    p.VersionPropuestaId,
                    p.VersionPropuesta.NumeroVersion,
                    Titulo = p.VersionPropuesta.Titulo,
                    p.CicloInicioId,
                    CicloInicio = p.CicloInicio.Nombre,
                    p.FechaCreacion,
                    p.Activo,
                    Propuestas = p.PropuestasDerivadas
                        .Select(propuesta => new PropuestaRelacionadaResponseDto
                        {
                            Id = propuesta.Id,
                            Titulo = propuesta.Versiones
                                .Where(v => v.EsActual)
                                .Select(v => v.Titulo)
                                .FirstOrDefault() ?? string.Empty,
                            NumeroVersion = propuesta.Versiones
                                .Where(v => v.EsActual)
                                .Select(v => v.NumeroVersion)
                                .FirstOrDefault(),
                            CicloAcademico = propuesta.CicloAcademico.Nombre,
                            FechaRegistro = propuesta.FechaRegistro,
                            Activo = propuesta.Activo
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (piloto is null)
                return null;

            var cicloVigente = await GetCicloVigenteAsync();

            if (cicloVigente is null)
                return null;

            var ciclosVigencia = await GetCiclosVigenciaAsync(
                piloto.CicloInicioId);

            return new PilotoDetailResponseDto
            {
                Id = piloto.Id,
                VersionPropuestaId = piloto.VersionPropuestaId,
                NumeroVersion = piloto.NumeroVersion,
                Titulo = piloto.Titulo,
                CicloInicioId = piloto.CicloInicioId,
                CicloInicio = piloto.CicloInicio,
                FechaCreacion = piloto.FechaCreacion,
                Activo = piloto.Activo,
                EstadoVigencia = CalcularEstadoVigencia(
                    cicloVigente.Id,
                    ciclosVigencia),
                CiclosVigencia = ciclosVigencia
                    .Select(c => new PilotoCicloVigenciaResponseDto
                    {
                        Id = c.Id,
                        Nombre = c.Nombre,
                        FechaInicio = c.FechaInicio,
                        FechaFin = c.FechaFin,
                        EsCicloVigente = c.Id == cicloVigente.Id
                    })
                    .ToList(),
                PropuestasRelacionadas = piloto.Propuestas
            };
        });
    }

    private async Task<CicloAcademico?> GetCicloVigenteAsync()
    {
        return await _context.CiclosAcademicos
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.EstadoCicloId == 1);
    }

    private async Task<List<CicloAcademico>> GetCiclosVigenciaAsync(
        int cicloInicioId)
    {
        var cicloInicio = await _context.CiclosAcademicos
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == cicloInicioId);

        if (cicloInicio is null)
            return [];

        return await _context.CiclosAcademicos
            .AsNoTracking()
            .Where(c => c.FechaInicio >= cicloInicio.FechaInicio)
            .OrderBy(c => c.FechaInicio)
            .ThenBy(c => c.Id)
            .Take(3)
            .ToListAsync();
    }

    private static string CalcularEstadoVigencia(
        int cicloVigenteId,
        List<CicloAcademico> ciclosVigencia)
    {
        var posicion = ciclosVigencia.FindIndex(
            c => c.Id == cicloVigenteId);

        if (posicion == -1)
            return "Vencido";

        return posicion == 2
            ? "Por vencer"
            : "Vigente";
    }


    public async Task<PilotoDetailResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Pilotos
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new PilotoDetailResponseDto
                {
                    Id = p.Id,
                    VersionPropuestaId = p.VersionPropuestaId,
                    Titulo = p.VersionPropuesta.Titulo,
                    CicloInicioId = p.CicloInicioId,
                    CicloInicio = p.CicloInicio.Nombre,
                    Activo = p.Activo,
                    NumeroVersion = p.VersionPropuesta.NumeroVersion,
                    // PropuestasDerivadas = p.PropuestasDerivadas.Count()
                })
                .FirstOrDefaultAsync();
        });
    }

    public async Task<PilotoDetailResponseDto?> CreateAsync(
        int cicloInicioId,
        PilotoCreateRequestDto request)
    {
        var piloto = new Piloto
        {
            VersionPropuestaId = request.VersionPropuestaId,
            CicloInicioId = cicloInicioId,
            Activo = true
        };

        _context.Pilotos.Add(piloto);

        await _persistenceService.SaveChangesAsync();

        return await GetByIdAsync(piloto.Id);
    }

    public async Task<bool> UpdateAsync(
        int id,
        PilotoUpdateRequestDto request)
    {
        var piloto = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Pilotos
                .FirstOrDefaultAsync(p => p.Id == id);
        });

        if (piloto is null)
            return false;

        piloto.Activo = request.Activo;

        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Pilotos
                .AnyAsync(p => p.Id == id);
        });
    }

    public async Task<bool> ExistsByVersionPropuestaAsync(
        int versionPropuestaId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Pilotos
                .AnyAsync(p =>
                    p.VersionPropuestaId == versionPropuestaId);
        });
    }
}