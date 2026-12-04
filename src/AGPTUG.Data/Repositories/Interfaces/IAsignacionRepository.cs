using AGPTUG.Models.Asignaciones.Request;
using AGPTUG.Models.Asignaciones.Response;

namespace AGPTUG.Data.Repositories.Interfaces;

public interface IAsignacionRepository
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