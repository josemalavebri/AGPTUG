
namespace AGPTUG.Business.Services.GestionInvestigacion.Interfaces;

public interface IAreasConocimientoService
{
    Task<List<AreaConocimientoResponseDto>> GetAllAsync(UsuarioActor actor);

    Task<AreaConocimientoResponseDto?> GetByIdAsync(UsuarioActor actor,
        int id);

    Task<AreaConocimientoResponseDto> CreateAsync(UsuarioActor actor,
        AreaConocimientoCreateRequestDto request);

    Task<bool> UpdateAsync(UsuarioActor actor,
        int id,
        AreaConocimientoUpdateRequestDto request);

    Task<bool> DeleteAsync(UsuarioActor actor,
        int id);
}
