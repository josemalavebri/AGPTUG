namespace AGPTUG.Business.Services.Interfaces;

public interface IRolService
{
    Task<List<RolListResponseDto>> GetAllAsync();

    Task<RolByIdResponseDto?> GetByIdAsync(int id);

    Task CreateAsync(RolCreateRequestDto request);

    Task UpdateAsync(int id, RolUpdateRequestDto request);

    Task DeleteAsync(int id);
}