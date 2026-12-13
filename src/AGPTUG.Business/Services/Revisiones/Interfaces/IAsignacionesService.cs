namespace AGPTUG.Business.Services.Revisiones.Interfaces;

public interface IAsignacionesService
{
    Task<List<AsignacionListResponseDto>> GetAllAsync(
        AsignacionQueryDto query);

    Task<AsignacionDetailResponseDto?> GetByIdAsync(int id);

    Task<AsignacionDetailResponseDto?> GetByPropuestaAsync(
        int propuestaId);

    Task<AsignacionDetailResponseDto?> CreateAsync(
        AsignacionCreateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsByPropuestaAsync(int propuestaId);
}
