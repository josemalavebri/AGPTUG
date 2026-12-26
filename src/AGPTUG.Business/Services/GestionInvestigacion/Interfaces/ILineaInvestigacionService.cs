namespace AGPTUG.Business.Services.GestionInvestigacion.Interfaces;

public interface ILineaInvestigacionService
{
    Task<List<LineaInvestigacionListResponseDto>> GetAllAsync(UsuarioActor actor);

    Task<List<SublineaInvestigacionResponseDto>> GetAllSublineasAsync(UsuarioActor actor,
        CancellationToken cancellationToken);

    Task<LineaInvestigacionDetailResponseDto?> GetByIdAsync(UsuarioActor actor,
        int id);

    Task<SublineaInvestigacionResponseDto?> GetSublineaByIdAsync(UsuarioActor actor,
        int id);

    Task<LineaInvestigacionDetailResponseDto?> CreateAsync(UsuarioActor actor,
        LineaInvestigacionCreateRequestDto request);

    Task<bool> UpdateAsync(UsuarioActor actor,
        int id,
        LineaInvestigacionUpdateRequestDto request);

    Task<SublineaInvestigacionResponseDto?> CreateSublineaAsync(UsuarioActor actor,
        SublineaInvestigacionCreateRequestDto request);

    Task<bool> UpdateSublineaAsync(UsuarioActor actor,
        int id,
        SublineaInvestigacionUpdateRequestDto request);

    Task<bool> DeleteAsync(UsuarioActor actor,
        int id);

    Task<bool> DeleteSublineaAsync(UsuarioActor actor,
        int id);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsSublineaAsync(int id);
}
