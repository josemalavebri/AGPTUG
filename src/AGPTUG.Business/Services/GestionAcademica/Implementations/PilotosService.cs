namespace AGPTUG.Business.Services.GestionAcademica.Implementations;

public class PilotosService : IPilotosService
{
    private readonly IPilotosRepository _pilotoRepository;
    private readonly ICiclosAcademicosRepository _cicloRepository;
    private readonly IPilotosBusinessValidator _validator;

    public PilotosService(
        IPilotosRepository pilotoRepository,
        ICiclosAcademicosRepository cicloRepository,
        IPilotosBusinessValidator validator)
    {
        _pilotoRepository = pilotoRepository;
        _cicloRepository = cicloRepository;
        _validator = validator;
    }

    public async Task<List<PilotoListResponseDto>> GetAllAsync(
        PilotoQueryDto query)
    {
        return await _pilotoRepository.GetAllAsync(query);
    }

    public async Task<PilotoDetailResponseDto?> GetDetailAsync(
        int id)
    {
        var piloto = await _pilotoRepository.GetDetailAsync(id);

        _validator.ValidateExists(piloto);

        return piloto;
    }

    public async Task<PilotoDetailResponseDto?> CreateAsync(
        PilotoCreateRequestDto request)
    {
        _validator.ValidateCreate(request);

        var cicloVigente = await _cicloRepository.GetVigenteAsync();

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
        var piloto = await _pilotoRepository.GetDetailAsync(id);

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
