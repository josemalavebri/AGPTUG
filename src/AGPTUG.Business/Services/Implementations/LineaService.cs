namespace AGPTUG.Business.Services.Implementations;

public class LineaService : ILineaService
{
    private readonly ILineaRepository _lineaRepository;

    public LineaService(ILineaRepository lineaRepository)
    {
        _lineaRepository = lineaRepository;
    }

    public async Task<List<LineaListResponseDto>> GetAllAsync()
    {
        return await _lineaRepository.GetAllAsync();
    }
}
