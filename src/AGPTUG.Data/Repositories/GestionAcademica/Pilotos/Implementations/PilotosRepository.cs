
namespace AGPTUG.Data.Repositories.GestionAcademica.Pilotos.Implementations;

public class PilotosRepository : IPilotosRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public PilotosRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    // =========================================================
    // CONSULTAS PRINCIPALES
    // =========================================================

    public async Task<List<PilotoListResponseDto>> GetAllAsync(
        PilotoQueryDto query)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var cicloVigente = await GetCicloVigenteAsync();

            var ciclos = await _context.CiclosAcademicos
                .AsNoTracking()
                .OrderBy(c => c.FechaInicio)
                .ThenBy(c => c.Id)
                .ToListAsync();

            var pilotosQuery = _context.Pilotos
                .AsNoTracking()
                .AsQueryable();

            // Búsqueda opcional
            AplicarBusqueda(pilotosQuery, query);
            var pilotos = await pilotosQuery
                .Select(p => new
                {
                    p.Id,
                    p.VersionPropuestaId,
                    p.VersionPropuesta.Titulo,
                    p.CicloInicioId,
                    CicloInicio = p.CicloInicio.Nombre,
                    FechaInicioCiclo = p.CicloInicio.FechaInicio,
                    p.FechaCreacion,
                    p.Activo,
                    TotalPropuestasRelacionadas =
                        p.PropuestasDerivadas.Count()
                })
                .ToListAsync();

            return pilotos
                .Select(p =>
                {
                    var ciclosVigencia = ciclos
                        .Where(c => c.FechaInicio >= p.FechaInicioCiclo)
                        .Take(3)
                        .ToList();

                    return new PilotoListResponseDto
                    {
                        Id = p.Id,
                        VersionPropuestaId = p.VersionPropuestaId,
                        Titulo = p.Titulo,
                        CicloInicioId = p.CicloInicioId,
                        CicloInicio = p.CicloInicio,
                        FechaCreacion = p.FechaCreacion,
                        Activo = p.Activo,

                        EstadoVigencia = CalcularEstadoVigencia(
                            cicloVigente?.Id,
                            ciclosVigencia),

                        TotalPropuestasRelacionadas =
                            p.TotalPropuestasRelacionadas
                    };
                })
                .OrderBy(p => p.EstadoVigencia == "Vencido")
                .ThenBy(p => p.Titulo)
                .ToList();
        });
    }

    private IQueryable<Piloto> AplicarBusqueda(
        IQueryable<Piloto> pilotosQuery,
        PilotoQueryDto query)
    {
        Console.WriteLine("========== DEPURACIÓN BÚSQUEDA PILOTOS ==========");

        // Verificar DTO
        Console.WriteLine($"1. Query es null: {query is null}");

        if (query is null)
            throw new ArgumentNullException(nameof(query));

        Console.WriteLine($"2. Buscar recibido: '{query.Buscar ?? "NULL"}'");

        // Verificar si existe un término de búsqueda
        if (string.IsNullOrWhiteSpace(query.Buscar))
        {
            Console.WriteLine("3. Búsqueda vacía. Se devuelve la consulta original.");
            return pilotosQuery;
        }

        // Obtener término
        var termino = query.Buscar.Trim();

        Console.WriteLine($"4. Término procesado: '{termino}'");

        // Verificar la consulta
        Console.WriteLine($"5. pilotosQuery es null: {pilotosQuery is null}");

        if (pilotosQuery is null)
            throw new ArgumentNullException(nameof(pilotosQuery));

        // Verificar navegación VersionPropuesta
        Console.WriteLine("6. Verificando VersionPropuesta...");

        // Verificar navegación CicloInicio
        Console.WriteLine("7. Verificando CicloInicio...");

        // Aplicar búsqueda por título
        Console.WriteLine("8. Aplicando búsqueda por título...");

        pilotosQuery = pilotosQuery.Where(p =>
            p.VersionPropuesta.Titulo.Contains(termino));

        // Aplicar búsqueda por ciclo
        Console.WriteLine("9. Aplicando búsqueda por ciclo...");

        pilotosQuery = pilotosQuery.Where(p =>
            p.CicloInicio.Nombre.Contains(termino));

        Console.WriteLine("10. Búsqueda aplicada correctamente.");

        return pilotosQuery;
    }

    public async Task<PilotoDetailResponseDto?> GetDetailAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            // Datos principales del piloto
            var piloto = await GetPilotoAsync(id);

            if (piloto is null)
                return null;

            // Ciclos de vigencia
            var cicloVigente = await GetCicloVigenteAsync();

            var ciclosVigencia = await GetCiclosVigenciaAsync(
                piloto.CicloInicioId);

            // Identificar propuesta de origen
            var propuestaOrigenId = await GetPropuestaOrigenIdAsync(
                piloto.VersionPropuestaId);

            if (propuestaOrigenId is null)
                throw new InvalidOperationException(
                    $"No se encontró la propuesta de origen del piloto {id}.");

            // Recuperar propuestas derivadas
            var propuestasDerivadas = await GetPropuestasDerivadasAsync(
                piloto.Id);

            // Recuperar propuesta original y derivadas
            var propuestas = await GetPropuestasAsync(
                propuestaOrigenId.Value,
                propuestasDerivadas);

            // Recuperar versiones, revisiones y observaciones
            var propuestasIds = propuestas
                .Select(p => p.Id)
                .ToList();

            var versiones = await GetVersionesAsync(propuestasIds);

            // Asociar versiones con sus respectivas propuestas
            AsociarVersiones(propuestas, versiones);

            // Identificar propuesta original
            var propuestaOrigen = propuestas.First(
                p => p.Id == propuestaOrigenId.Value);

            // Construir respuesta
            return BuildDetailResponse(
                piloto,
                cicloVigente,
                ciclosVigencia,
                propuestaOrigen,
                propuestasDerivadas,
                propuestas);
        });
    }

    // =========================================================
    // CONSULTAS DE PILOTO Y PROPUESTAS
    // =========================================================

    private async Task<Piloto?> GetPilotoAsync(int id)
    {
        return await _context.Pilotos
            .AsNoTracking()
            .Include(p => p.CicloInicio)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    private async Task<int?> GetPropuestaOrigenIdAsync(
        int versionPropuestaId)
    {
        return await _context.Set<VersionPropuesta>()
            .AsNoTracking()
            .Where(v => v.Id == versionPropuestaId)
            .Select(v => (int?)v.PropuestaId)
            .FirstOrDefaultAsync();
    }

    private async Task<List<Propuesta>> GetPropuestasDerivadasAsync(
        int pilotoId)
    {
        return await _context.Set<Propuesta>()
            .AsNoTracking()
            .Include(p => p.CicloAcademico)
            .Where(p => p.PilotoAntecedenteId == pilotoId)
            .OrderBy(p => p.CicloAcademico.FechaInicio)
            .ThenBy(p => p.Id)
            .ToListAsync();
    }

    private async Task<List<Propuesta>> GetPropuestasAsync(
        int propuestaOrigenId,
        List<Propuesta> propuestasDerivadas)
    {
        var propuestasIds = propuestasDerivadas
            .Select(p => p.Id)
            .Append(propuestaOrigenId)
            .Distinct()
            .ToList();

        return await _context.Set<Propuesta>()
            .AsNoTracking()
            .Include(p => p.CicloAcademico)
            .Where(p => propuestasIds.Contains(p.Id))
            .ToListAsync();
    }

    // =========================================================
    // CONSULTA DE VERSIONES, REVISIONES Y OBSERVACIONES
    // =========================================================

    private async Task<List<VersionPropuesta>> GetVersionesAsync(
        List<int> propuestasIds)
    {
        if (propuestasIds.Count == 0)
            return [];

        return await _context.Set<VersionPropuesta>()
            .AsNoTracking()

            .Where(v => propuestasIds.Contains(v.PropuestaId))

            .Include(v => v.Revisiones)
                .ThenInclude(r => r.EstadoRevision)

            .Include(v => v.Revisiones)
                .ThenInclude(r => r.Asignacion)
                    .ThenInclude(a => a.Usuario)
                        .ThenInclude(u => u.Persona)

            .Include(v => v.Revisiones)
                .ThenInclude(r => r.Observaciones)

            .OrderBy(v => v.NumeroVersion)
            .ToListAsync();
    }

    private static void AsociarVersiones(
        List<Propuesta> propuestas,
        List<VersionPropuesta> versiones)
    {
        foreach (var propuesta in propuestas)
        {
            propuesta.Versiones = versiones
                .Where(v => v.PropuestaId == propuesta.Id)
                .OrderBy(v => v.NumeroVersion)
                .ToList();
        }
    }

    // =========================================================
    // CONSTRUCCION DEL DTO PRINCIPAL
    // =========================================================

    private static PilotoDetailResponseDto BuildDetailResponse(
        Piloto piloto,
        CicloAcademico? cicloVigente,
        List<CicloAcademico> ciclosVigencia,
        Propuesta propuestaOrigen,
        List<Propuesta> propuestasDerivadas,
        List<Propuesta> propuestas)
    {
        var propuestasPorId = propuestas.ToDictionary(p => p.Id);

        return new PilotoDetailResponseDto
        {
            Id = piloto.Id,
            VersionPropuestaId = piloto.VersionPropuestaId,
            CicloInicioId = piloto.CicloInicioId,
            CicloInicio = piloto.CicloInicio.Nombre,
            FechaCreacion = piloto.FechaCreacion,
            Activo = piloto.Activo,

            EstadoVigencia = CalcularEstadoVigencia(
                cicloVigente?.Id,
                ciclosVigencia),

            CiclosVigencia = ciclosVigencia
                .Select(c => new PilotoCicloVigenciaResponseDto
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    FechaInicio = c.FechaInicio,
                    FechaFin = c.FechaFin,
                    EsCicloVigente = cicloVigente is not null &&
                                     c.Id == cicloVigente.Id
                })
                .ToList(),

            PropuestaOriginal = MapPropuesta(propuestaOrigen),

            PropuestasDerivadas = propuestasDerivadas
                .Select(p => MapPropuesta(propuestasPorId[p.Id]))
                .ToList()
        };
    }

    // =========================================================
    // MAPEO DE PROPUESTAS Y VERSIONES
    // =========================================================

    private static PilotoPropuestaResponseDto MapPropuesta(
        Propuesta propuesta)
    {
        return new PilotoPropuestaResponseDto
        {
            Id = propuesta.Id,
            CicloAcademicoId = propuesta.CicloAcademicoId,
            CicloAcademico = propuesta.CicloAcademico.Nombre,
            FechaRegistro = propuesta.FechaRegistro,
            Activo = propuesta.Activo,

            Versiones = propuesta.Versiones
                .OrderBy(v => v.NumeroVersion)
                .Select(v => new PilotoVersionResponseDto
                {
                    Id = v.Id,
                    NumeroVersion = v.NumeroVersion,
                    VersionAnteriorId = v.VersionAnteriorId,
                    SublineaInvestigacionId =
                        v.SublineaInvestigacionId,
                    DocenteAuspicia = v.DocenteAuspicia,
                    TieneDocenteAuspiciante =
                        v.TieneDocenteAuspiciante,
                    EsProyectoFci = v.EsProyectoFci,
                    NombreFci = v.NombreFci,
                    Titulo = v.Titulo,
                    ObjetivoGeneral = v.ObjetivoGeneral,
                    ObjetivosEspecificos = v.ObjetivosEspecificos,
                    Alcance = v.Alcance,
                    Documento = v.Documento,
                    FechaCreacion = v.FechaCreacion,
                    EsActual = v.EsActual,

                    Revisiones = v.Revisiones
                        .OrderBy(r => r.FechaRevision)
                        .Select(MapRevision)
                        .ToList()
                })
                .ToList()
        };
    }

    // =========================================================
    // MAPEO DE REVISIONES Y OBSERVACIONES
    // =========================================================

    private static PilotoRevisionResponseDto MapRevision(
        Revision revision)
    {
        return new PilotoRevisionResponseDto
        {
            Id = revision.Id,
            AsignacionId = revision.AsignacionId,
            EstadoRevisionId = revision.EstadoRevisionId,
            EstadoRevision = revision.EstadoRevision.Nombre,
            EsFinal = revision.EstadoRevision.EsFinal,
            FechaRevision = revision.FechaRevision,

            Revisor = string.Join(
                " ",
                new[]
                {
                    revision.Asignacion.Usuario.Persona.Nombres,
                    revision.Asignacion.Usuario.Persona.Apellidos
                }.Where(nombre => !string.IsNullOrWhiteSpace(nombre))),

            Observaciones = revision.Observaciones
                .OrderBy(o => o.FechaObservacion)
                .Select(o => new PilotoObservacionResponseDto
                {
                    Id = o.Id,
                    Contenido = o.Contenido,
                    FechaObservacion = o.FechaObservacion
                })
                .ToList()
        };
    }

    // =========================================================
    // CICLOS ACADEMICOS
    // =========================================================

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
        int? cicloVigenteId,
        List<CicloAcademico> ciclosVigencia)
    {
        if (cicloVigenteId is null)
            return "Sin ciclo vigente";

        var posicion = ciclosVigencia.FindIndex(
            c => c.Id == cicloVigenteId.Value);

        if (posicion == -1)
            return "Vencido";

        return posicion == 2
            ? "Por vencer"
            : "Vigente";
    }

    // =========================================================
    // CREACION
    // =========================================================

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

        return await GetDetailAsync(piloto.Id);
    }

    // =========================================================
    // ACTUALIZACION
    // =========================================================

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

    // =========================================================
    // VALIDACIONES DE EXISTENCIA
    // =========================================================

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
                .AnyAsync(p => p.VersionPropuestaId == versionPropuestaId);
        });
    }
}
