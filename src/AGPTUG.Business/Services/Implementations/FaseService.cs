namespace AGPTUG.Business.Services.Implementations;

public class FaseService : IFaseService
{
    private readonly IFaseRepository _faseRepository;

    public FaseService(IFaseRepository faseRepository)
    {
        _faseRepository = faseRepository;
    }

    public async Task<List<FaseListResponseDto>> GetAllAsync()
    {
        return await _faseRepository.GetAllAsync();
    }
}
