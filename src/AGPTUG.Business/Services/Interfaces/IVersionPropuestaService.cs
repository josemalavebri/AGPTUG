using AGPTUG.Models.Propuestas.Request;
using AGPTUG.Models.Propuestas.Response;

namespace AGPTUG.Business.Services.Interfaces;

public interface IVersionPropuestaService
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
