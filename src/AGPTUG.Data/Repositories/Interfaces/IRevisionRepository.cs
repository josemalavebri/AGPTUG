
namespace AGPTUG.Data.Repositories.Interfaces;

public interface IRevisionRepository
{
    Task<List<RevisionListResponseDto>> GetAllAsync();

    Task<RevisionDetailResponseDto?> GetByAsignacionIdAsync(
        int asignacionId
    );

    Task<bool> UpdateAsync(
        int asignacionId,
        RevisionUpdateRequestDto request
    );
}
