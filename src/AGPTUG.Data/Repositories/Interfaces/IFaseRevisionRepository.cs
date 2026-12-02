

namespace AGPTUG.Data.Repositories.Interfaces;

public interface IFaseRevisionRepository
{
    Task<List<FaseRevisionListResponseDto>> GetByRevisionIdAsync(
        int revisionId
    );

    Task<FaseRevisionResponseDto> CreateAsync(
        FaseRevisionCreateRequestDto request
    );
}
