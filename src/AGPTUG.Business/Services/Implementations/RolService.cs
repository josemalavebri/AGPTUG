namespace AGPTUG.Business.Services.Implementations;

public class RolService : IRolService
{
    private readonly IRolRepository _rolRepository;

    public RolService(IRolRepository rolRepository)
    {
        _rolRepository = rolRepository;
    }

    public async Task<List<RolListResponseDto>> GetAllAsync()
    {
        return await _rolRepository.GetAllAsync();
    }
}
