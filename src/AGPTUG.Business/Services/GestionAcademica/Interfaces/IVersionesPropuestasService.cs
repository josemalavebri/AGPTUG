namespace AGPTUG.Business.Services.GestionAcademica.Interfaces;

public interface IVersionesPropuestasService
{
    Task<List<VersionPropuestaResponseDto>> GetAllByPropuestaAsync(UsuarioActor actor,
        int propuestaId);

    Task<VersionPropuestaResponseDto?> GetByIdAsync(UsuarioActor actor,
        int id);

    Task<VersionPropuestaResponseDto?> CreateAsync(UsuarioActor actor,
        int propuestaId,
        VersionPropuestaCreateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> HasCurrentVersionAsync(int propuestaId);
}
