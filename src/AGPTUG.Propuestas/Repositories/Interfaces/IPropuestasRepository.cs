
namespace AGPTUG.Propuestas.Repositories.Interfaces;

public interface IPropuestasRepository
{
    Task<PagedResult<PropuestaHistoricaDto>> GetAllAsync(
        int page,
        int pageSize);

    Task<PropuestaHistoricaDto?> GetByIdAsync(int id);
}
