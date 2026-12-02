
namespace AGPTUG.Data.Repositories.Interfaces;

public interface IAsignacionRepository
{
    Task<List<AsignacionListResponseDto>> GetAllAsync();

    Task<AsignacionDetailResponseDto?> GetByIdAsync(int id);

    Task<AsignacionResponseDto> CreateAsync(
        AsignacionCreateRequestDto request
    );
}
