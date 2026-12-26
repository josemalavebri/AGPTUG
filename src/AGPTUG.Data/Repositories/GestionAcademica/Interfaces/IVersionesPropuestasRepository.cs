namespace AGPTUG.Data.Repositories.GestionAcademica.Interfaces;

public interface IVersionesPropuestasRepository
{
    Task<List<VersionPropuestaResponseDto>> GetAllByPropuestaAsync(int propuestaId);

    Task<VersionPropuestaResponseDto?> GetByIdAsync(int id);

    Task<VersionPropuestaResponseDto?> CreateAsync(int propuestaId, VersionPropuestaCreateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> BelongsToPropuestaAsync(int versionId, int propuestaId);

    Task<bool> HasCurrentVersionAsync(int propuestaId);
}
