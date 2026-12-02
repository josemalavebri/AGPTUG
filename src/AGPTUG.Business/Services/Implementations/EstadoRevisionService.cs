namespace AGPTUG.Business.Services.Implementations;

public class EstadoRevisionService : IEstadoRevisionService
{
    private readonly IEstadoRevisionRepository _estadoRevisionRepository;

    public EstadoRevisionService(
        IEstadoRevisionRepository estadoRevisionRepository)
    {
        _estadoRevisionRepository = estadoRevisionRepository;
    }

    public async Task<List<EstadoRevisionListResponseDto>> GetAllAsync()
    {
        return await _estadoRevisionRepository.GetAllAsync();
    }
}
