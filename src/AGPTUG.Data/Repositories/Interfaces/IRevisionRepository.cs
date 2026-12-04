using AGPTUG.Models.DTOs.Revisiones.Request;
using AGPTUG.Models.Revisiones.Request;
using AGPTUG.Models.Revisiones.Response;

namespace AGPTUG.Data.Repositories.Interfaces;

public interface IRevisionRepository
{
    Task<List<RevisionResponseDto>> GetAllAsync(
        RevisionQueryDto query);

    Task<RevisionResponseDto?> GetByIdAsync(int id);

    Task<RevisionResponseDto?> CreateAsync(
        RevisionCreateRequestDto request);

    Task<bool> UpdateAsync(
        int id,
        RevisionUpdateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsByVersionAsync(int versionPropuestaId);

    Task<List<ObservacionResponseDto>> GetObservacionesAsync(
        int revisionId);

    Task<ObservacionResponseDto?> CreateObservacionAsync(
        ObservacionCreateRequestDto request);
}