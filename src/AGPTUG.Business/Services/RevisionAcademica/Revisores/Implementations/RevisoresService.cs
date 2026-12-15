
namespace AGPTUG.Business.Services.RevisionAcademica.Revisores.Implementations;

public class RevisoresService : IRevisoresService
{
    private readonly IRevisoresRepository _revisorRepository;

    public RevisoresService(IRevisoresRepository revisorRepository)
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
