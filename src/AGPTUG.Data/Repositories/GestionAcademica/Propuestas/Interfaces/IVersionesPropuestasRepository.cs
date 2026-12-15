namespace AGPTUG.Data.Repositories.GestionAcademica.Propuestas.Interfaces;

public interface IVersionesPropuestasRepository
{
    Task<List<VersionPropuestaResponseDto>> GetAllByPropuestaAsync(int propuestaId);

    Task<VersionPropuestaResponseDto?> GetByIdAsync(int id);

    Task<VersionPropuestaResponseDto?> CreateAsync(int propuestaId, VersionPropuestaCreateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> HasCurrentVersionAsync(int propuestaId);
}
