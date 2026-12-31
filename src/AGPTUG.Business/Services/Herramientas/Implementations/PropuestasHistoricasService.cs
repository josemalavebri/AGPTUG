namespace AGPTUG.Business.Services.Herramientas.Implementations;

public class PropuestasHistoricasService : IPropuestasHistoricasService
{
    private readonly IPropuestasHistoricasRepository _propuestasHistoricasRepository;

    public PropuestasHistoricasService(
        IPropuestasHistoricasRepository propuestasHistoricasRepository)
    {
        _propuestasHistoricasRepository = propuestasHistoricasRepository;
    }

    public async Task<PagedResult<PropuestaHistoricaDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search,
        EOrderDirection orden = EOrderDirection.Desc)
    {
        return await _propuestasHistoricasRepository.GetAllAsync(
            page,
            pageSize,
            search, orden);
    }

    public async Task<PropuestaHistoricaDto?> GetByIdAsync(
        int id)
    {
        return await _propuestasHistoricasRepository.GetByIdAsync(id);
    }
}
