using AGPTUG.Models.Common.Api;

namespace AGPTUG.Business.Services.Herramientas.Interfaces;

public interface IPropuestasHistoricasService
{
    Task<PagedResult<PropuestaHistoricaDto>> GetAllAsync(
        int page,
        int pageSize,
        string? search);

    Task<PropuestaHistoricaDto?> GetByIdAsync(int id);
}