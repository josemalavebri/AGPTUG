namespace AGPTUG.Data.Repositories.Interfaces;

public interface IRolRepository
{
    Task<List<RolListResponseDto>> GetAllAsync();

    Task<RolByIdResponseDto?> GetByIdAsync(int id);

    Task<RolResponseDto> CreateAsync(
        RolCreateRequestDto request
    );

    Task<bool> UpdateAsync(
        int id,
        RolUpdateRequestDto request
    );

    Task<bool> DeleteAsync(int id);
}