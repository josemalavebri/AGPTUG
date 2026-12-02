namespace AGPTUG.Data.Repositories.Interfaces;

public interface IEstudianteRepository
{
    Task<List<EstudianteListResponseDto>> GetAllAsync();

    Task<EstudianteDetailResponseDto?> GetByIdAsync(int id);

    Task<EstudianteResponseDto> CreateAsync(
        EstudianteCreateRequestDto request
    );

    Task<bool> UpdateAsync(
        int id,
        EstudianteUpdateRequestDto request
    );

    Task<bool> DeleteAsync(int id);
}
