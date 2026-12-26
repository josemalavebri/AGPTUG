
namespace AGPTUG.Business.Services.RevisionAcademica.Implementations;

public class RevisionesService : IRevisionesService
{
    private readonly IRevisionesRepository _revisionRepository;
    private readonly IVersionesPropuestasRepository _versionRepository;
    private readonly IAsignacionesRepository _asignacionRepository;
    private readonly IRevisionesBusinessValidator _validator;

    public RevisionesService(
        IRevisionesRepository revisionRepository,
        IVersionesPropuestasRepository versionRepository,
        IAsignacionesRepository asignacionRepository,
        IRevisionesBusinessValidator validator)
    {
        _revisionRepository = revisionRepository;
        _versionRepository = versionRepository;
        _asignacionRepository = asignacionRepository;
        _validator = validator;
    }

    public async Task<List<RevisionResponseDto>> GetAllAsync(
        RevisionQueryDto query,
        int? propietarioRequeridoId)
    {
        if (query.AsignacionId is null && propietarioRequeridoId.HasValue)
            throw new BusinessException(
                ErrorCode.Forbidden,
                "Debe consultar una asignación propia.");

        if (query.AsignacionId.HasValue)
            await GetAuthorizedAsignacionAsync(
                query.AsignacionId.Value, propietarioRequeridoId);
        return await _revisionRepository.GetAllAsync(query);
    }

    public async Task<List<RevisionListResponseDto>> GetAllByUsuarioAsync(
        int usuarioId)
    {
        return await _revisionRepository.GetAllByUsuarioAsync(usuarioId);
    }

    public async Task<RevisionDetailResponseDto?> GetDetailByAsignacionAsync(
        int asignacionId,
        int? propietarioRequeridoId)
    {
        await GetAuthorizedAsignacionAsync(
            asignacionId, propietarioRequeridoId);
        return await _revisionRepository.GetDetailByAsignacionAsync(
            asignacionId);
    }

    public async Task<RevisionResponseDto?> GetByIdAsync(int id, int? propietarioRequeridoId)
    {
        var revision = await _revisionRepository.GetByIdAsync(id);
        await GetAuthorizedRevisionAsync(revision, propietarioRequeridoId);

        return revision;
    }

    public async Task<RevisionResponseDto?> CreateAsync(
        int asignacionId,
        RevisionCreateRequestDto request,
        int? propietarioRequeridoId)
    {
        var asignacion = await GetAuthorizedAsignacionAsync(
            asignacionId, propietarioRequeridoId);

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
        int asignacionId,
        RevisionCreateRequestDto request,
        int? propietarioRequeridoId)
    {
        var asignacion = await GetAuthorizedAsignacionAsync(
            asignacionId, propietarioRequeridoId);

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
        int id,
        RevisionUpdateRequestDto request,
        int? propietarioRequeridoId)
    {
        var revision = await _revisionRepository.GetByIdAsync(id);
        await GetAuthorizedRevisionAsync(revision, propietarioRequeridoId);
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
        int revisionId,
        int? propietarioRequeridoId)
    {
        var revision = await _revisionRepository.GetByIdAsync(revisionId);

        await GetAuthorizedRevisionAsync(revision, propietarioRequeridoId);

        return await _revisionRepository.GetObservacionesAsync(revisionId);
    }

    public async Task<ObservacionResponseDto?> CreateObservacionAsync(
        ObservacionCreateRequestDto request,
        int? propietarioRequeridoId)
    {
        var revision = await _revisionRepository.GetByIdAsync(request.RevisionId);
        await GetAuthorizedRevisionAsync(revision, propietarioRequeridoId);
        _validator.ValidateObservacionCreate(request);

        var observacion =
            await _revisionRepository.CreateObservacionAsync(request);

        _validator.ValidateObservacionCreateResult(observacion);

        return observacion;
    }

    private async Task<AsignacionDetailResponseDto> GetAuthorizedAsignacionAsync(
        int asignacionId,
        int? propietarioRequeridoId)
    {
        var asignacion = await _asignacionRepository.GetByIdAsync(asignacionId)
            ?? throw new BusinessException(
                ErrorCode.NotFound,
                "La asignación no existe.");

        if (propietarioRequeridoId.HasValue &&
            asignacion.UsuarioId != propietarioRequeridoId.Value)
        {
            throw new BusinessException(
                ErrorCode.Forbidden,
                "No tiene permiso para esta asignación.");
        }
        return asignacion;
    }

    private async Task GetAuthorizedRevisionAsync(
        RevisionResponseDto? revision,
        int? propietarioRequeridoId)
    {
        _validator.ValidateExists(revision);
        if (revision is null)
            throw new BusinessException(ErrorCode.NotFound, "La revisión no existe.");

        await GetAuthorizedAsignacionAsync(revision.AsignacionId, propietarioRequeridoId);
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
