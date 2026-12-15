namespace AGPTUG.Business.Services.GestionAcademica.Propuestas.Interfaces;

public interface IVersionesPropuestasService
{
    Task<List<VersionPropuestaResponseDto>> GetAllByPropuestaAsync(
        int propuestaId);

    Task<VersionPropuestaResponseDto?> GetByIdAsync(int id);

    Task<VersionPropuestaResponseDto?> CreateAsync(
        int propuestaId,
        VersionPropuestaCreateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> HasCurrentVersionAsync(int propuestaId);
}
