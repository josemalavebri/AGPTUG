namespace AGPTUG.Data.Repositories.GestionAcademica.Propuestas.Implementations;

public class PropuestasRepository : IPropuestasRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public PropuestasRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<PropuestaListResponseDto>> GetAllAsync(
        PropuestaQueryDto query)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            const int estadoCicloVigenteId = 1;

            var propuestas = _context.Propuestas
                .AsNoTracking()
                .AsQueryable();

            if (query.CicloAcademicoId.HasValue)
            {
                propuestas = propuestas.Where(p =>
                    p.CicloAcademicoId == query.CicloAcademicoId.Value);
            }

            if (query.EstudianteId.HasValue)
            {
                propuestas = propuestas.Where(p =>
                    p.Participaciones.Any(participacion =>
                        participacion.EstudianteId == query.EstudianteId.Value));
            }

            if (query.PilotoId.HasValue)
            {
                propuestas = propuestas.Where(p =>
                    p.PilotoAntecedenteId == query.PilotoId.Value);
            }

            if (query.Vigente.HasValue)
            {
                propuestas = propuestas.Where(p =>
                    (p.CicloAcademico.EstadoCicloId == estadoCicloVigenteId)
                    == query.Vigente.Value);
            }

            if (query.FechaDesde.HasValue)
            {
                propuestas = propuestas.Where(p =>
                    p.FechaRegistro >= query.FechaDesde.Value);
            }

            if (query.FechaHasta.HasValue)
            {
                propuestas = propuestas.Where(p =>
                    p.FechaRegistro <= query.FechaHasta.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.Buscar))
            {
                var termino = query.Buscar.Trim();

                propuestas = propuestas.Where(p =>
                    p.Versiones.Any(v =>
                        v.EsActual &&
                        v.Titulo.Contains(termino)) ||
                    p.Participaciones.Any(participacion =>
                        participacion.Estudiante.Cedula.Contains(termino) ||
                        participacion.Estudiante.Nombres.Contains(termino) ||
                        participacion.Estudiante.Apellidos.Contains(termino)));
            }

            return await propuestas
                .OrderByDescending(p => p.FechaRegistro)
                .Select(p => new PropuestaListResponseDto
                {
                    Id = p.Id,
                    FechaRegistro = p.FechaRegistro,
                    CicloAcademicoId = p.CicloAcademicoId,
                    CicloAcademico = p.CicloAcademico.Nombre,

                    TieneAntecedentePiloto = p.PilotoAntecedenteId.HasValue,

                    Vigente = p.CicloAcademico.EstadoCicloId
                        == estadoCicloVigenteId,

                    Titulo = p.Versiones
                        .Where(v => v.EsActual)
                        .Select(v => v.Titulo)
                        .FirstOrDefault() ?? string.Empty,

                    Participantes = p.Participaciones
                        .Where(participacion =>
                            participacion.CicloAcademicoId == p.CicloAcademicoId)
                        .Select(participacion =>
                            new PropuestaParticipanteResponseDto
                            {
                                EstudianteId = participacion.EstudianteId,
                                Cedula = participacion.Estudiante.Cedula,
                                Nombres = participacion.Estudiante.Nombres,
                                Apellidos = participacion.Estudiante.Apellidos,
                                Correo = participacion.Estudiante.Correo
                            })
                        .ToList()
                })
                .ToListAsync();
        });
    }



    public async Task<PropuestaDetailResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Propuestas
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new PropuestaDetailResponseDto
                {
                    Id = p.Id,
                    FechaRegistro = p.FechaRegistro,
                    Activa = p.Activo,
                    CicloAcademicoId = p.CicloAcademicoId,
                    CicloAcademico = p.CicloAcademico.Nombre,
                    PilotoId = p.PilotoAntecedenteId,

                    Participantes = p.Participaciones
                        .Where(participacion =>
                            participacion.CicloAcademicoId == p.CicloAcademicoId)
                        .Select(participacion =>
                            new PropuestaParticipanteResponseDto
                            {
                                EstudianteId = participacion.EstudianteId,
                                Cedula = participacion.Estudiante.Cedula,
                                Nombres = participacion.Estudiante.Nombres,
                                Apellidos = participacion.Estudiante.Apellidos,
                                Correo = participacion.Estudiante.Correo
                            })
                        .ToList(),

                    VersionActual = p.Versiones
                        .Where(v => v.EsActual)
                        .Select(v => new VersionPropuestaResponseDto
                        {
                            Id = v.Id,
                            NumeroVersion = v.NumeroVersion,
                            VersionAnteriorId = v.VersionAnteriorId,
                            SublineaInvestigacionId = v.SublineaInvestigacionId,
                            SublineaInvestigacion = v.SublineaInvestigacion.Nombre,
                            Titulo = v.Titulo,
                            ObjetivoGeneral = v.ObjetivoGeneral,
                            ObjetivosEspecificos = v.ObjetivosEspecificos,
                            Alcance = v.Alcance,
                            Documento = v.Documento,
                            FechaCreacion = v.FechaCreacion,
                            EsActual = v.EsActual
                        })
                        .FirstOrDefault(),

                    Versiones = p.Versiones
                        .OrderByDescending(v => v.NumeroVersion)
                        .Select(v => new VersionPropuestaResponseDto
                        {
                            Id = v.Id,
                            NumeroVersion = v.NumeroVersion,
                            VersionAnteriorId = v.VersionAnteriorId,
                            SublineaInvestigacionId = v.SublineaInvestigacionId,
                            SublineaInvestigacion = v.SublineaInvestigacion.Nombre,
                            Titulo = v.Titulo,
                            ObjetivoGeneral = v.ObjetivoGeneral,
                            ObjetivosEspecificos = v.ObjetivosEspecificos,
                            Alcance = v.Alcance,
                            Documento = v.Documento,
                            FechaCreacion = v.FechaCreacion,
                            EsActual = v.EsActual
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        });
    }

    public async Task<PropuestaResponseDto?> CreateAsync(
        int cicloAcademicoId,
        PropuestaCreateRequestDto request)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var fechaActual = DateTime.UtcNow;

            var version = CreateVersion(request, fechaActual);

            var propuesta = CreatePropuesta(
                cicloAcademicoId,
                request,
                version,
                fechaActual);

            _context.Propuestas.Add(propuesta);

            await _persistenceService.SaveChangesAsync();

            if (request.EsPiloto)
            {
                await CreatePilotoAsync(
                    propuesta,
                    version,
                    cicloAcademicoId,
                    fechaActual);

                await _persistenceService.SaveChangesAsync();
            }

            await transaction.CommitAsync();

            return await GetResponseAsync(propuesta.Id);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }


    private static VersionPropuesta CreateVersion(
    PropuestaCreateRequestDto request,
    DateTime fechaActual)
    {
        return new VersionPropuesta
        {
            NumeroVersion = 1,
            VersionAnteriorId = null,

            SublineaInvestigacionId = request.SublineaInvestigacionId,

            DocenteAuspicia = request.TieneDocenteAuspiciante
                ? request.DocenteAuspicia.Trim()
                : string.Empty,

            TieneDocenteAuspiciante = request.TieneDocenteAuspiciante,

            EsProyectoFci = request.EsProyectoFci,

            NombreFci = request.EsProyectoFci
                ? request.NombreFci?.Trim()
                : null,

            Titulo = request.Titulo.Trim(),
            ObjetivoGeneral = request.ObjetivoGeneral.Trim(),
            ObjetivosEspecificos = request.ObjetivosEspecificos.Trim(),
            Alcance = request.Alcance.Trim(),

            Documento = request.Documento,

            FechaCreacion = fechaActual,
            EsActual = true
        };
    }

    private static Propuesta CreatePropuesta(
    int cicloAcademicoId,
    PropuestaCreateRequestDto request,
    VersionPropuesta version,
    DateTime fechaActual)
    {
        return new Propuesta
        {
            CicloAcademicoId = cicloAcademicoId,

            PilotoAntecedenteId = request.EsPiloto
                ? null
                : request.PilotoId,

            FechaRegistro = fechaActual,
            Activo = true,

            Versiones = [version],

            Participaciones = request.EstudiantesIds
                .Distinct()
                .Select(estudianteId => new ParticipacionPropuesta
                {
                    EstudianteId = estudianteId,
                    CicloAcademicoId = cicloAcademicoId
                })
                .ToList()
        };
    }

    private async Task CreatePilotoAsync(
        Propuesta propuesta,
        VersionPropuesta version,
        int cicloAcademicoId,
        DateTime fechaActual)
    {
        var piloto = new Piloto
        {
            VersionPropuestaId = version.Id,
            CicloInicioId = cicloAcademicoId,
            Activo = true,
            FechaCreacion = fechaActual
        };

        _context.Pilotos.Add(piloto);
    }

    private async Task<PropuestaResponseDto?> GetResponseAsync(
    int propuestaId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Propuestas
                .AsNoTracking()
                .Where(p => p.Id == propuestaId)
                .Select(p => new PropuestaResponseDto
                {
                    Id = p.Id,
                    FechaRegistro = p.FechaRegistro,
                    Activa = p.Activo,
                    CicloAcademicoId = p.CicloAcademicoId,
                    PilotoId = p.PilotoAntecedenteId,

                    NumeroVersionActual = p.Versiones
                        .Where(v => v.EsActual)
                        .Select(v => v.NumeroVersion)
                        .FirstOrDefault(),

                    Participantes = p.Participaciones
                        .Where(participacion =>
                            participacion.CicloAcademicoId == p.CicloAcademicoId)
                        .Select(participacion =>
                            new PropuestaParticipanteResponseDto
                            {
                                EstudianteId = participacion.EstudianteId,
                                Cedula = participacion.Estudiante.Cedula,
                                Nombres = participacion.Estudiante.Nombres,
                                Apellidos = participacion.Estudiante.Apellidos,
                                Correo = participacion.Estudiante.Correo
                            })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        });
    }

    public async Task<bool> UpdateAsync(
        int id,
        PropuestaUpdateRequestDto request)
    {
        var propuesta = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Propuestas
                .FirstOrDefaultAsync(p => p.Id == id);
        });

        if (propuesta is null)
            return false;

        propuesta.Activo = true;

        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var propuesta = await _context.Propuestas
                .FirstOrDefaultAsync(p => p.Id == id);

            if (propuesta is null)
                return false;

            propuesta.Activo = false;

            await _persistenceService.SaveChangesAsync();

            return true;
        });
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Propuestas
                .AnyAsync(p => p.Id == id);
        });
    }
}