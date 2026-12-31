
namespace AGPTUG.Business.Services.RevisionAcademica.Implementations;

public class RevisoresService : IRevisoresService
{
    private readonly IRevisoresRepository _revisorRepository;

    public RevisoresService(IRevisoresRepository revisorRepository)
    {
        _revisorRepository = revisorRepository;
    }

    public async Task<List<RevisorListResponseDto>> GetAllAsync(OrderQueryDto? query = null)
    {
        return await _revisorRepository.GetAllAsync(query);
    }

    public async Task<RevisorDetailResponseDto?> GetByIdAsync(
        int id)
    {
        return await _revisorRepository.GetByIdAsync(id);
    }
}
