using AGPTUG.Models.Propuestas.Request;
using AGPTUG.Models.Propuestas.Response;

namespace AGPTUG.Data.Repositories.Interfaces;

public interface IVersionPropuestaRepository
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