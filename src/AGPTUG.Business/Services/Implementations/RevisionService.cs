namespace AGPTUG.Business.Services.Implementations;

public class RevisionService : IRevisionService
{
    private readonly IRevisionRepository _revisionRepository;
    private readonly RevisionBusinessValidator _revisionBusinessValidator;

    public RevisionService(
        IRevisionRepository revisionRepository,
        RevisionBusinessValidator revisionBusinessValidator)
    {
        _revisionRepository = revisionRepository;
        _revisionBusinessValidator = revisionBusinessValidator;
    }

    public async Task<List<RevisionListResponseDto>> GetAllAsync()
    {
        return await _revisionRepository.GetAllAsync();
    }

    public async Task<RevisionDetailResponseDto?> GetByAsignacionIdAsync(
        int asignacionId)
    {
        var revision = await _revisionRepository
            .GetByAsignacionIdAsync(asignacionId);

        _revisionBusinessValidator.ValidateExists(revision);

        return revision;
    }

    public async Task UpdateAsync(
        int asignacionId,
        RevisionUpdateRequestDto request)
    {
        _revisionBusinessValidator.ValidateUpdate(request);

        var updated = await _revisionRepository
            .UpdateAsync(asignacionId, request);

        _revisionBusinessValidator.ValidateUpdateResult(updated);
    }
}
