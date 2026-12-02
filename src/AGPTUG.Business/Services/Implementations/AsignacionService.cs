namespace AGPTUG.Business.Services.Implementations;

public class AsignacionService : IAsignacionService
{
    private readonly IAsignacionRepository _asignacionRepository;
    private readonly AsignacionBusinessValidator _asignacionBusinessValidator;

    public AsignacionService(
        IAsignacionRepository asignacionRepository,
        AsignacionBusinessValidator asignacionBusinessValidator)
    {
        _asignacionRepository = asignacionRepository;
        _asignacionBusinessValidator = asignacionBusinessValidator;
    }

    public async Task<List<AsignacionListResponseDto>> GetAllAsync()
    {
        return await _asignacionRepository.GetAllAsync();
    }

    public async Task<AsignacionDetailResponseDto?> GetByIdAsync(int id)
    {
        var asignacion = await _asignacionRepository.GetByIdAsync(id);

        _asignacionBusinessValidator.ValidateExists(asignacion);

        return asignacion;
    }

    public async Task<AsignacionResponseDto> CreateAsync(
        AsignacionCreateRequestDto request)
    {
        _asignacionBusinessValidator.ValidateCreate(request);

        return await _asignacionRepository.CreateAsync(request);
    }
}
