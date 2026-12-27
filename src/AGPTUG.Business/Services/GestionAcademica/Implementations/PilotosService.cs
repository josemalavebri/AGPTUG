namespace AGPTUG.Business.Services.GestionAcademica.Implementations;

public class PilotosService : IPilotosService
{
    private readonly IPilotosRepository _pilotoRepository;
    public PilotosService(IPilotosRepository pilotoRepository)
    {
        _pilotoRepository = pilotoRepository;
    }

    public async Task<List<PilotoListResponseDto>> GetAllAsync(
        PilotoQueryDto query)
    {
        return await _pilotoRepository.GetAllAsync(query);
    }

    public async Task<PilotoDetailResponseDto?> GetDetailAsync(
        int id)
    {
        return await _pilotoRepository.GetDetailAsync(id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _pilotoRepository.ExistsAsync(id);
    }

}
