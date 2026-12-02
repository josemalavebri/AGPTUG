
namespace AGPTUG.Data.Repositories.Interfaces;

public interface IPropuestaRepository
{
    Task<List<PropuestaListResponseDto>> GetAllAsync();

    Task<PropuestaDetailResponseDto?> GetByIdAsync(int id);

    Task<PropuestaResponseDto> CreateAsync(
        PropuestaCreateRequestDto request
    );

    Task<bool> UpdateAsync(
        int id,
        PropuestaUpdateRequestDto request
    );
}
