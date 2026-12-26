namespace AGPTUG.Business.Services.GestionInvestigacion.Interfaces;

public interface ITiposTrabajosTitulacionService
{
    Task<List<TipoTrabajoTitulacionListResponseDto>> GetAllAsync(UsuarioActor actor);

    Task<TipoTrabajoTitulacionDetailResponseDto?> GetByIdAsync(UsuarioActor actor,
        int id);

    Task CreateAsync(UsuarioActor actor,
        TipoTrabajoTitulacionCreateRequestDto request);

    Task<bool> UpdateAsync(UsuarioActor actor,
        int id,
        TipoTrabajoTitulacionUpdateRequestDto request);
}
