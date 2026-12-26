namespace AGPTUG.Business.Services.RevisionAcademica.Interfaces;

public interface IAsignacionesService
{
    Task<List<AsignacionListResponseDto>> GetAllAsync(UsuarioActor actor,
        AsignacionQueryDto query);

    Task<AsignacionDetailResponseDto?> GetByIdAsync(UsuarioActor actor,
        int id);

    Task<AsignacionDetailResponseDto?> GetByPropuestaAsync(UsuarioActor actor,
        int propuestaId);

    Task<AsignacionDetailResponseDto?> CreateAsync(UsuarioActor actor,
        AsignacionCreateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsByPropuestaAsync(int propuestaId);
}
