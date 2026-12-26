
namespace AGPTUG.Business.Services.RevisionAcademica.Implementations;

public class RevisionesService : IRevisionesService
{
    private readonly IRevisionesRepository _revisionRepository;
    private readonly IVersionesPropuestasRepository _versionRepository;
    private readonly IAsignacionesRepository _asignacionRepository;
    private readonly IRevisionesBusinessValidator _validator;
    private readonly IAutorizadorOperaciones _autorizador;

    public RevisionesService(
        IRevisionesRepository revisionRepository,
        IVersionesPropuestasRepository versionRepository,
        IAsignacionesRepository asignacionRepository,
        IRevisionesBusinessValidator validator,
        IAutorizadorOperaciones autorizador)
    {
        _revisionRepository = revisionRepository;
        _versionRepository = versionRepository;
        _asignacionRepository = asignacionRepository;
        _validator = validator;
        _autorizador = autorizador;
    }

    public async Task<List<RevisionResponseDto>> GetAllAsync(
        UsuarioActor actor,
        RevisionQueryDto query)
    {
        _autorizador.Require(actor, Modulo.Revisiones, Accion.Consultar);
        if (query.AsignacionId is null && !actor.Roles.Contains(Role.Dev))
            throw new BusinessException(
                ErrorCode.Forbidden,
                "Debe consultar una asignación propia.");

        if (query.AsignacionId.HasValue)
            await GetAuthorizedAsignacionAsync(
                actor, query.AsignacionId.Value, Accion.Consultar);
        return await _revisionRepository.GetAllAsync(query);
    }

    public async Task<List<RevisionListResponseDto>> GetAllByUsuarioAsync(
        UsuarioActor usuario)
    {
        _autorizador.Require(usuario, Modulo.Revisiones, Accion.Consultar);
        return await _revisionRepository.GetAllByUsuarioAsync(usuario.Id);
    }

    public async Task<RevisionDetailResponseDto?> GetDetailByAsignacionAsync(
        UsuarioActor actor,
        int asignacionId)
    {
        await GetAuthorizedAsignacionAsync(
            actor, asignacionId, Accion.Consultar);
        return await _revisionRepository.GetDetailByAsignacionAsync(
            asignacionId);
    }

    public async Task<RevisionResponseDto?> GetByIdAsync(UsuarioActor actor, int id)
    {
        var revision = await _revisionRepository.GetByIdAsync(id);
        await GetAuthorizedRevisionAsync(actor, revision, Accion.Consultar);

        return revision;
    }

    public async Task<RevisionResponseDto?> CreateAsync(
        UsuarioActor actor,
        int asignacionId,
        RevisionCreateRequestDto request)
    {
        var asignacion = await GetAuthorizedAsignacionAsync(
            actor, asignacionId, Accion.Crear);

        _validator.ValidateCreate(request);

        await RequireVersionDeAsignacionAsync(
            request.VersionPropuestaId, asignacion.PropuestaId);

        var revision = await _revisionRepository.CreateAsync(
            asignacionId,
            request);

        _validator.ValidateCreateResult(revision);

        return revision;
    }

    public async Task<RevisionResponseDto?> RequestReviewerChangeAsync(
        UsuarioActor actor,
        int asignacionId,
        RevisionCreateRequestDto request)
    {
        var asignacion = await GetAuthorizedAsignacionAsync(
            actor, asignacionId, Accion.SolicitarCambioRevisor);

        _validator.ValidateCreate(request);

        await RequireVersionDeAsignacionAsync(
            request.VersionPropuestaId, asignacion.PropuestaId);

        var revision = await _revisionRepository.RequestReviewerChangeAsync(
            asignacionId,
            request);

        _validator.ValidateCreateResult(revision);

        return revision;
    }


    public async Task<bool> UpdateAsync(
        UsuarioActor actor,
        int id,
        RevisionUpdateRequestDto request)
    {
        var revision = await _revisionRepository.GetByIdAsync(id);
        await GetAuthorizedRevisionAsync(actor, revision, Accion.Editar);
        _validator.ValidateUpdate(request);

        var updated = await _revisionRepository.UpdateAsync(id, request);

        _validator.ValidateUpdateResult(updated);

        return updated;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _revisionRepository.ExistsAsync(id);
    }

    public async Task<bool> ExistsByVersionAsync(int versionPropuestaId)
    {
        return await _revisionRepository.ExistsByVersionAsync(
            versionPropuestaId);
    }

    public async Task<List<ObservacionResponseDto>> GetObservacionesAsync(
        UsuarioActor actor,
        int revisionId)
    {
        var revision = await _revisionRepository.GetByIdAsync(revisionId);

        await GetAuthorizedRevisionAsync(actor, revision, Accion.Consultar);

        return await _revisionRepository.GetObservacionesAsync(revisionId);
    }

    public async Task<ObservacionResponseDto?> CreateObservacionAsync(
        UsuarioActor actor,
        ObservacionCreateRequestDto request)
    {
        var revision = await _revisionRepository.GetByIdAsync(request.RevisionId);
        await GetAuthorizedRevisionAsync(
            actor, revision, Accion.AgregarObservacion);
        _validator.ValidateObservacionCreate(request);

        var observacion =
            await _revisionRepository.CreateObservacionAsync(request);

        _validator.ValidateObservacionCreateResult(observacion);

        return observacion;
    }

    private async Task<AsignacionDetailResponseDto> GetAuthorizedAsignacionAsync(
        UsuarioActor actor,
        int asignacionId,
        Accion accion)
    {
        _autorizador.Require(actor, Modulo.Revisiones, accion);
        var asignacion = await _asignacionRepository.GetByIdAsync(asignacionId)
            ?? throw new BusinessException(
                ErrorCode.NotFound,
                "La asignación no existe.");

        _autorizador.RequireAsignacion(actor, asignacion, accion);
        return asignacion;
    }

    private async Task GetAuthorizedRevisionAsync(
        UsuarioActor actor,
        RevisionResponseDto? revision,
        Accion accion)
    {
        _autorizador.Require(actor, Modulo.Revisiones, accion);
        _validator.ValidateExists(revision);
        if (revision is null)
            throw new BusinessException(ErrorCode.NotFound, "La revisión no existe.");

        await GetAuthorizedAsignacionAsync(actor, revision.AsignacionId, accion);
    }

    private async Task RequireVersionDeAsignacionAsync(
        int versionId,
        int propuestaId)
    {
        if (!await _versionRepository.BelongsToPropuestaAsync(
            versionId, propuestaId))
        {
            throw new BusinessException(
                ErrorCode.BadRequest,
                "La versión no pertenece a la propuesta asignada.");
        }
    }
}
