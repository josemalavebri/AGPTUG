namespace AGPTUG.Business.Services.Herramientas.Interfaces;

public interface IPropuestasHistoricasService
{
    Task<PagedResult<PropuestaHistoricaDto>> GetAllAsync(int page,
        int pageSize,
        string? search,
        EOrderDirection orden = EOrderDirection.Desc);

    Task<PropuestaHistoricaDto?> GetByIdAsync(int id);
}
