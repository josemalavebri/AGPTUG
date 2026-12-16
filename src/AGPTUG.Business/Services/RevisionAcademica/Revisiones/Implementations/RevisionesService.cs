
namespace AGPTUG.Business.Services.RevisionAcademica.Revisiones.Implementations;

public class RevisionesService : IRevisionesService
{
    private readonly IRevisionesRepository _revisionRepository;
    private readonly IVersionesPropuestasRepository _versionRepository;
    private readonly IAsignacionesRepository _asignacionRepository;
    private readonly RevisionesBusinessValidator _validator;

    public RevisionesService(
        IRevisionesRepository revisionRepository,
        IVersionesPropuestasRepository versionRepository,
        IAsignacionesRepository asignacionRepository,
        RevisionesBusinessValidator validator)
    {
        _revisionRepository = revisionRepository;
        _versionRepository = versionRepository;
        _asignacionRepository = asignacionRepository;
        _validator = validator;
    }

    public async Task<List<RevisionResponseDto>> GetAllAsync(
        RevisionQueryDto query)
    {
        return await _revisionRepository.GetAllAsync(query);
    }

    public async Task<List<RevisionListResponseDto>> GetAllByUsuarioAsync(
        int usuarioId)
    {
        return await _revisionRepository.GetAllByUsuarioAsync(usuarioId);
    }

    public async Task<RevisionDetailResponseDto?> GetDetailByAsignacionAsync(
        int asignacionId)
    {
        return await _revisionRepository.GetDetailByAsignacionAsync(
            asignacionId);
    }

    public async Task<RevisionResponseDto?> GetByIdAsync(int id)
    {
        var revision = await _revisionRepository.GetByIdAsync(id);

        _validator.ValidateExists(revision);

        return revision;
    }

    public async Task<RevisionResponseDto?> CreateAsync(
        int asignacionId,
        RevisionCreateRequestDto request)
    {
        var asignacion = await _asignacionRepository.GetByIdAsync(asignacionId);
        var version = await _versionRepository.GetByIdAsync(
            request.VersionPropuestaId);

        _validator.ValidateCreate(request);

        if (asignacion is null || version is null)
            throw new InvalidOperationException(
                "La asignación o la versión de propuesta no existen.");

        var revision = await _revisionRepository.CreateAsync(
            asignacionId,
            request);

        _validator.ValidateCreateResult(revision);

        return revision;
    }

    public async Task<RevisionResponseDto?> RequestReviewerChangeAsync(
        int asignacionId,
        RevisionCreateRequestDto request)
    {
        var asignacion = await _asignacionRepository.GetByIdAsync(asignacionId);
        var version = await _versionRepository.GetByIdAsync(
            request.VersionPropuestaId);

        _validator.ValidateCreate(request);

        if (asignacion is null || version is null)
            throw new InvalidOperationException(
                "La asignación o la versión de propuesta no existen.");

        var revision = await _revisionRepository.RequestReviewerChangeAsync(
            asignacionId,
            request);

        _validator.ValidateCreateResult(revision);

        return revision;
    }


    public async Task<bool> UpdateAsync(
        int id,
        RevisionUpdateRequestDto request)
    {
        var revision = await _revisionRepository.GetByIdAsync(id);

        _validator.ValidateExists(revision);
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
        int revisionId)
    {
        var revision = await _revisionRepository.GetByIdAsync(revisionId);

        _validator.ValidateExists(revision);

        return await _revisionRepository.GetObservacionesAsync(revisionId);
    }

    public async Task<ObservacionResponseDto?> CreateObservacionAsync(
        ObservacionCreateRequestDto request)
    {
        _validator.ValidateObservacionCreate(request);

        var observacion =
            await _revisionRepository.CreateObservacionAsync(request);

        _validator.ValidateObservacionCreateResult(observacion);

        return observacion;
    }
}
