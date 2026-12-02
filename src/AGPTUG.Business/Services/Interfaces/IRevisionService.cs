namespace AGPTUG.Business.Services.Interfaces;

public interface IRevisionService
{
    Task<List<RevisionListResponseDto>> GetAllAsync();

    Task<RevisionDetailResponseDto?> GetByAsignacionIdAsync(int asignacionId);

    Task UpdateAsync(int asignacionId, RevisionUpdateRequestDto request);
}
