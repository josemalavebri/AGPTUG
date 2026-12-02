namespace AGPTUG.Business.Services.Implementations;

public class EstudianteService : IEstudianteService
{
    private readonly IEstudianteRepository _estudianteRepository;
    private readonly EstudianteBusinessValidator _estudianteBusinessValidator;

    public EstudianteService(
        IEstudianteRepository estudianteRepository,
        EstudianteBusinessValidator estudianteBusinessValidator)
    {
        _estudianteRepository = estudianteRepository;
        _estudianteBusinessValidator = estudianteBusinessValidator;
    }

    public async Task<List<EstudianteListResponseDto>> GetAllAsync()
    {
        return await _estudianteRepository.GetAllAsync();
    }

    public async Task<EstudianteDetailResponseDto?> GetByIdAsync(int id)
    {
        var estudiante = await _estudianteRepository.GetByIdAsync(id);

        _estudianteBusinessValidator.ValidateExists(estudiante);

        return estudiante;
    }

    public async Task<EstudianteResponseDto> CreateAsync(
        EstudianteCreateRequestDto request)
    {
        _estudianteBusinessValidator.ValidateCreate(request);

        return await _estudianteRepository.CreateAsync(request);
    }

    public async Task UpdateAsync(
        int id,
        EstudianteUpdateRequestDto request)
    {
        _estudianteBusinessValidator.ValidateUpdate(request);

        var updated = await _estudianteRepository.UpdateAsync(id, request);

        _estudianteBusinessValidator.ValidateUpdateResult(updated);
    }

    public async Task DeleteAsync(int id)
    {
        var deleted = await _estudianteRepository.DeleteAsync(id);

        _estudianteBusinessValidator.ValidateDeleteResult(deleted);
    }
}
