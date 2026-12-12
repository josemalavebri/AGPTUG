
namespace AGPTUG.Business.Services.Revisiones.Implementations;

public class RevisorService : IRevisorService
{
    private readonly IRevisorRepository _revisorRepository;

    public RevisorService(IRevisorRepository revisorRepository)
    {
        _revisorRepository = revisorRepository;
    }

    public async Task<List<RevisorListResponseDto>> GetAllAsync()
    {
        return await _revisorRepository.GetAllAsync();
    }

    public async Task<RevisorDetailResponseDto?> GetByIdAsync(int id)
    {
        return await _revisorRepository.GetByIdAsync(id);
    }
}
