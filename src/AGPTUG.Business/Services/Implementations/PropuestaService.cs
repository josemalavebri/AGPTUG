namespace AGPTUG.Business.Services.Implementations;

public class PropuestaService : IPropuestaService
{
    private readonly IPropuestaRepository _propuestaRepository;
    private readonly PropuestaBusinessValidator _propuestaBusinessValidator;

    public PropuestaService(
        IPropuestaRepository propuestaRepository,
        PropuestaBusinessValidator propuestaBusinessValidator)
    {
        _propuestaRepository = propuestaRepository;
        _propuestaBusinessValidator = propuestaBusinessValidator;
    }

    public async Task<List<PropuestaListResponseDto>> GetAllAsync()
    {
        return await _propuestaRepository.GetAllAsync();
    }

    public async Task<PropuestaDetailResponseDto?> GetByIdAsync(int id)
    {
        var propuesta = await _propuestaRepository.GetByIdAsync(id);

        _propuestaBusinessValidator.ValidateExists(propuesta);

        return propuesta;
    }

    public async Task<PropuestaResponseDto> CreateAsync(
        PropuestaCreateRequestDto request)
    {
        _propuestaBusinessValidator.ValidateCreate(request);

        return await _propuestaRepository.CreateAsync(request);
    }

    public async Task UpdateAsync(
        int id,
        PropuestaUpdateRequestDto request)
    {
        _propuestaBusinessValidator.ValidateUpdate(request);

        var updated = await _propuestaRepository.UpdateAsync(id, request);

        _propuestaBusinessValidator.ValidateUpdateResult(updated);
    }
}
