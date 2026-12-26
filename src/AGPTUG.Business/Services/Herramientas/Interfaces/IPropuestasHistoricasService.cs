namespace AGPTUG.Business.Services.Herramientas.Interfaces;

public interface IPropuestasHistoricasService
{
    Task<PagedResult<PropuestaHistoricaDto>> GetAllAsync(UsuarioActor actor,
        int page,
        int pageSize,
        string? search);

    Task<PropuestaHistoricaDto?> GetByIdAsync(UsuarioActor actor,
        int id);
}