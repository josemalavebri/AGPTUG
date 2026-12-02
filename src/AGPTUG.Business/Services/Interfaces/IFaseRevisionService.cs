namespace AGPTUG.Business.Services.Interfaces;

public interface IFaseRevisionService
{
    Task<List<FaseRevisionListResponseDto>> GetByRevisionIdAsync(
        int revisionId);

    Task<FaseRevisionResponseDto> CreateAsync(
        FaseRevisionCreateRequestDto request);
}
