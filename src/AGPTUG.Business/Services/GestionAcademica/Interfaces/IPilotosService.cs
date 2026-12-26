namespace AGPTUG.Business.Services.GestionAcademica.Interfaces;

public interface IPilotosService
{
    Task<List<PilotoListResponseDto>> GetAllAsync(UsuarioActor actor,
        PilotoQueryDto query);

    Task<PilotoDetailResponseDto?> GetDetailAsync(UsuarioActor actor,
        int id);

    Task<PilotoDetailResponseDto?> CreateAsync(UsuarioActor actor,
        PilotoCreateRequestDto request);

    Task<bool> UpdateAsync(UsuarioActor actor,
        int id,
        PilotoUpdateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsByVersionPropuestaAsync(int versionPropuestaId);
}