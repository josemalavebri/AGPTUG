
namespace AGPTUG.Data.PropuestasHistoricas.Interfaces;

public interface IPropuestasHistoricasRepository
{
    Task<PagedResult<PropuestaHistoricaDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search,
        EOrderDirection orden = EOrderDirection.Desc);

    Task<PropuestaHistoricaDto?> GetByIdAsync(int id);

}
