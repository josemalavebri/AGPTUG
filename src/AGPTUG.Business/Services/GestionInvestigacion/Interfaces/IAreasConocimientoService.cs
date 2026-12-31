
namespace AGPTUG.Business.Services.GestionInvestigacion.Interfaces;

public interface IAreasConocimientoService
{
    Task<List<AreaConocimientoResponseDto>> GetAllAsync(OrderQueryDto? query = null);

    Task<AreaConocimientoResponseDto?> GetByIdAsync(int id);

    Task<AreaConocimientoResponseDto> CreateAsync(AreaConocimientoCreateRequestDto request);

    Task<bool> UpdateAsync(int id,
        AreaConocimientoUpdateRequestDto request);

    Task<bool> DeleteAsync(int id);
}
