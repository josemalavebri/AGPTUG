using AGPTUG.Models.Common;

namespace AGPTUG.Business.Services.Propuestas.Interfaces;

public interface IPropuestasHistoricasService
{
    Task<PagedResult<PropuestaHistoricaDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search);

    Task<PropuestaHistoricaDto?> GetByIdAsync(int id);
}