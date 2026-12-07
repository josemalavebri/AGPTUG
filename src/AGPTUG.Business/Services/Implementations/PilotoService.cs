namespace AGPTUG.Business.Services.Implementations;

public class PilotoService : IPilotoService
{
    private readonly IPilotoRepository _pilotoRepository;
    private readonly ICicloAcademicoRepository _cicloRepository;
    private readonly IVersionPropuestaRepository _versionRepository;
    private readonly PilotoBusinessValidator _validator;

    public PilotoService(
        IPilotoRepository pilotoRepository,
        ICicloAcademicoRepository cicloRepository,
        IVersionPropuestaRepository versionRepository,
        PilotoBusinessValidator validator)
    {
        _pilotoRepository = pilotoRepository;
        _cicloRepository = cicloRepository;
        _versionRepository = versionRepository;
        _validator = validator;
    }

    public async Task<List<PilotoListResponseDto>> GetAllAsync(
        PilotoQueryDto query)
    {
        return await _pilotoRepository.GetAllAsync(query);
    }

    public async Task<List<PilotoListResponseDto>> GetAllCoordinacionAsync()
    {
        return await _pilotoRepository.GetAllCoordinacionAsync();
    }

    public async Task<PilotoDetailResponseDto?> GetDetailCoordinacionAsync(
        int id)
    {
        var piloto = await _pilotoRepository.GetDetailCoordinacionAsync(id);

        _validator.ValidateExists(piloto);

        return piloto;
    }

    public async Task<PilotoDetailResponseDto?> GetByIdAsync(int id)
    {
        var piloto = await _pilotoRepository.GetByIdAsync(id);

        _validator.ValidateExists(piloto);

        return piloto;
    }

    public async Task<PilotoDetailResponseDto?> CreateAsync(
        PilotoCreateRequestDto request)
    {
        _validator.ValidateCreate(request);

        var cicloVigente = await _cicloRepository.GetVigenteAsync();

        // El validator verificará que exista un ciclo vigente.
        var piloto = await _pilotoRepository.CreateAsync(
            cicloVigente!.Id,
            request);

        _validator.ValidateCreateResult(piloto);

        return piloto;
    }

    public async Task<bool> UpdateAsync(
        int id,
        PilotoUpdateRequestDto request)
    {
        var piloto = await _pilotoRepository.GetByIdAsync(id);

        _validator.ValidateExists(piloto);
        _validator.ValidateUpdate(request);

        var updated = await _pilotoRepository.UpdateAsync(id, request);

        _validator.ValidateUpdateResult(updated);

        return updated;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _pilotoRepository.ExistsAsync(id);
    }

    public async Task<bool> ExistsByVersionPropuestaAsync(
        int versionPropuestaId)
    {
        return await _pilotoRepository.ExistsByVersionPropuestaAsync(
            versionPropuestaId);
    }
}
