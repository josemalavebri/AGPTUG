using AGPTUG.Models.GestionInvestigacion.AreasConocimiento.Request;
using AGPTUG.Models.GestionInvestigacion.AreasConocimiento.Response;

namespace AGPTUG.Data.Repositories.GestionInvestigacion.Interfaces;

public interface IAreasConocimientoRepository
{
    Task<List<AreaConocimientoResponseDto>> GetAllAsync();

    Task<AreaConocimientoResponseDto?> GetByIdAsync(int id);

    Task<AreaConocimientoResponseDto> CreateAsync(
        AreaConocimientoCreateRequestDto request);

    Task<bool> UpdateAsync(
        int id,
        AreaConocimientoUpdateRequestDto request);

    Task<bool> DeactivateAsync(int id);

    Task<bool> ExistsByNombreAsync(string nombre, int? excludedId = null);

    Task<bool> HasPerfilesDocentesAsync(int areaId);
}
