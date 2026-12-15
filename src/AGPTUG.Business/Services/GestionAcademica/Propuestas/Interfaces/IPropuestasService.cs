namespace AGPTUG.Business.Services.Propuestas.Interfaces;

public interface IPropuestasService
{
    Task<List<PropuestaListResponseDto>> GetAllAsync(PropuestaQueryDto query);

    Task<PropuestaDetailResponseDto?> GetByIdAsync(int id);

    Task<PropuestaResponseDto?> CreateAsync(PropuestaCreateRequestDto request);

    Task<bool> UpdateAsync(int id, PropuestaUpdateRequestDto request);

    Task<bool> ExistsAsync(int id);
}
