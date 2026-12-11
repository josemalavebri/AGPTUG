
namespace AGPTUG.Business.Services.Implementations;

public class PropuestasHistoricasService : IPropuestasHistoricasService
{
    private readonly PropuestasHistoricasRepository _propuestasHistoricasRepository;

    public PropuestasHistoricasService(
        PropuestasHistoricasRepository propuestasHistoricasRepository)
    {
        _propuestasHistoricasRepository = propuestasHistoricasRepository;
    }

    public async Task<PagedResult<PropuestaHistoricaDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search)
    {
        return await _propuestasHistoricasRepository.GetAllAsync(
            page,
            pageSize,
            search);
    }

    public async Task<PropuestaHistoricaDto?> GetByIdAsync(int id)
    {
        return await _propuestasHistoricasRepository.GetByIdAsync(id);
    }
}