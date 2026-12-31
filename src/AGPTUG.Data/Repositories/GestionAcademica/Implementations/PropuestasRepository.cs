namespace AGPTUG.Data.Repositories.GestionAcademica.Implementations;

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

            if (query.PropuestaPilotoAntecedenteId.HasValue)
            {
                propuestas = propuestas.Where(p =>
                    p.PropuestaPilotoAntecedenteId == query.PropuestaPilotoAntecedenteId.Value);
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
                        participacion.Estudiante.Persona.Cedula.Contains(termino) ||
                        participacion.Estudiante.Persona.Nombres.Contains(termino) ||
                        participacion.Estudiante.Persona.Apellidos.Contains(termino)));
            }

            return await propuestas
                .OrderByDirection(query.Orden, p => p.FechaRegistro, p => p.Id)
                .Select(p => new PropuestaListResponseDto
                {
                    Id = p.Id,
                    FechaRegistro = p.FechaRegistro,
                    CicloAcademicoId = p.CicloAcademicoId,
                    CicloAcademico = p.CicloAcademico.Nombre,

                    TieneAntecedentePiloto = p.PropuestaPilotoAntecedenteId.HasValue,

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
                                Cedula = participacion.Estudiante.Persona.Cedula,
                                Nombres = participacion.Estudiante.Persona.Nombres,
                                Apellidos = participacion.Estudiante.Persona.Apellidos,
                                Correo = participacion.Estudiante.Persona.CorreoInstitucional ?? string.Empty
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
                    EsPiloto = p.EsPiloto,
                    CicloAcademicoId = p.CicloAcademicoId,
                    CicloAcademico = p.CicloAcademico.Nombre,
                    PropuestaPilotoAntecedenteId = p.PropuestaPilotoAntecedenteId,

                    Participantes = p.Participaciones
                        .Where(participacion =>
                            participacion.CicloAcademicoId == p.CicloAcademicoId)
                        .Select(participacion =>
                            new PropuestaParticipanteResponseDto
                            {
                                EstudianteId = participacion.EstudianteId,
                                Cedula = participacion.Estudiante.Persona.Cedula,
                                Nombres = participacion.Estudiante.Persona.Nombres,
                                Apellidos = participacion.Estudiante.Persona.Apellidos,
                                Correo = participacion.Estudiante.Persona.CorreoInstitucional ?? string.Empty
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
                            TieneDocenteAuspiciante = v.TieneDocenteAuspiciante,
                            DocenteAuspicia = v.DocenteAuspicia,
                            EsProyectoFci = v.EsProyectoFci,
                            NombreFci = v.NombreFci,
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
                            TieneDocenteAuspiciante = v.TieneDocenteAuspiciante,
                            DocenteAuspicia = v.DocenteAuspicia,
                            EsProyectoFci = v.EsProyectoFci,
                            NombreFci = v.NombreFci,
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

            EsPiloto = request.EsPiloto,

            PropuestaPilotoAntecedenteId = request.EsPiloto
                ? null
                : request.PropuestaPilotoAntecedenteId,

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
                    PropuestaPilotoAntecedenteId = p.PropuestaPilotoAntecedenteId,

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
                                Cedula = participacion.Estudiante.Persona.Cedula,
                                Nombres = participacion.Estudiante.Persona.Nombres,
                                Apellidos = participacion.Estudiante.Persona.Apellidos,
                                Correo = participacion.Estudiante.Persona.CorreoInstitucional ?? string.Empty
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
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var propuesta = await _context.Propuestas
                .Include(p => p.Participaciones)
                .Include(p => p.Versiones.Where(v => v.EsActual))
                .FirstOrDefaultAsync(p => p.Id == id);

            if (propuesta is null)
                return false;

            var versionActual = propuesta.Versiones.SingleOrDefault();
            if (versionActual is null)
                return false;

            var estudiantesNuevos = request.EstudiantesIds.ToHashSet();
            _context.ParticipacionesPropuestas.RemoveRange(propuesta.Participaciones
                .Where(p => !estudiantesNuevos.Contains(p.EstudianteId)));
            foreach (var estudianteId in estudiantesNuevos)
            {
                if (propuesta.Participaciones.All(p => p.EstudianteId != estudianteId))
                    _context.ParticipacionesPropuestas.Add(new ParticipacionPropuesta
                    {
                        PropuestaId = id,
                        CicloAcademicoId = propuesta.CicloAcademicoId,
                        EstudianteId = estudianteId
                    });
            }

            // El índice filtrado permite una sola versión actual: se libera antes de insertar.
            versionActual.EsActual = false;
            await _persistenceService.SaveChangesAsync();

            var version = new VersionPropuesta
            {
                PropuestaId = id,
                VersionAnteriorId = versionActual.Id,
                NumeroVersion = versionActual.NumeroVersion + 1,
                SublineaInvestigacionId = request.SublineaInvestigacionId,
                TieneDocenteAuspiciante = request.TieneDocenteAuspiciante,
                DocenteAuspicia = request.TieneDocenteAuspiciante ? request.DocenteAuspicia.Trim() : string.Empty,
                EsProyectoFci = request.EsProyectoFci,
                NombreFci = request.EsProyectoFci ? request.NombreFci?.Trim() : null,
                Titulo = request.Titulo.Trim(),
                ObjetivoGeneral = request.ObjetivoGeneral.Trim(),
                ObjetivosEspecificos = request.ObjetivosEspecificos.Trim(),
                Alcance = request.Alcance.Trim(),
                Documento = request.Documento,
                FechaCreacion = DateTime.UtcNow,
                EsActual = true
            };
            _context.VersionesPropuestas.Add(version);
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

    public async Task<bool> DeleteAsync(int id)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var propuesta = await _context.Propuestas
                .Include(p => p.Versiones)
                .Include(p => p.Participaciones)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (propuesta is null)
                return false;

            foreach (var version in propuesta.Versiones)
                version.Activo = false;
            foreach (var participacion in propuesta.Participaciones)
                participacion.Activo = false;
            propuesta.Activo = false;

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

    public async Task<bool> ExistsAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Propuestas
                .AnyAsync(p => p.Id == id);
        });
    }

    public Task<bool?> GetEsPilotoAsync(int id) =>
        _persistenceService.ExecuteAsync(() => _context.Propuestas
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => (bool?)p.EsPiloto)
            .SingleOrDefaultAsync());

    public Task<bool> HasDerivedProposalsAsync(int id) =>
        _context.Propuestas.IgnoreQueryFilters()
            .AnyAsync(p => p.PropuestaPilotoAntecedenteId == id);

    public Task<bool> HasOtherStudentParticipationAsync(int estudianteId, int cicloAcademicoId, int propuestaId) =>
        _context.ParticipacionesPropuestas.AsNoTracking()
            .AnyAsync(p => p.EstudianteId == estudianteId &&
                p.CicloAcademicoId == cicloAcademicoId && p.PropuestaId != propuestaId);
}
