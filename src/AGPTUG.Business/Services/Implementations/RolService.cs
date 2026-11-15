namespace AGPTUG.Business.Services.Implementations;

public class RolService : IRolService
{
    private readonly IRolRepository _rolRepository;
    private readonly RolBusinessValidator _validator;

    public RolService(
        IRolRepository rolRepository,
        RolBusinessValidator validator)
    {
        _rolRepository = rolRepository;
        _validator = validator;
    }

    public async Task<List<RolListResponseDto>> GetAllAsync()
    {
        return await _rolRepository.GetAllAsync();
    }

    public async Task<RolByIdResponseDto?> GetByIdAsync(int id)
    {
        var rol = await _rolRepository.GetByIdAsync(id);

        _validator.ValidateExists(rol, id);

        return rol;
    }

    public async Task CreateAsync(RolCreateRequestDto request)
    {
        _validator.ValidateCreate(request);

        await _rolRepository.CreateAsync(request);
    }

    public async Task UpdateAsync(
        int id,
        RolUpdateRequestDto request)
    {
        _validator.ValidateUpdate(request);

        var resultado = await _rolRepository.UpdateAsync(id, request);

        _validator.ValidateUpdateResult(resultado, id);
    }

    public async Task DeleteAsync(int id)
    {
        var resultado = await _rolRepository.DeleteAsync(id);

        _validator.ValidateDeleteResult(resultado, id);
    }
}