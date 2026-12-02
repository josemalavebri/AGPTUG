namespace AGPTUG.Business.Services.Interfaces;

public interface IEstudianteService
{
    Task<List<EstudianteListResponseDto>> GetAllAsync();

    Task<EstudianteDetailResponseDto?> GetByIdAsync(int id);

    Task<EstudianteResponseDto> CreateAsync(
        EstudianteCreateRequestDto request);

    Task UpdateAsync(
        int id,
        EstudianteUpdateRequestDto request);

    Task DeleteAsync(int id);
}
