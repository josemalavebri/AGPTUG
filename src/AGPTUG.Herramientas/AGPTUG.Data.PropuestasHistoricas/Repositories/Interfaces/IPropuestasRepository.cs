
namespace AGPTUG.Data.PropuestasHistoricas.Repositories.Interfaces;

public interface IPropuestasHistoricasRepository
{
    Task<PagedResult<PropuestaHistoricaDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search);

    Task<PropuestaHistoricaDto?> GetByIdAsync(int id);

}
