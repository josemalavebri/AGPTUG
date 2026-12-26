namespace AGPTUG.Business.Services.GestionAcademica.Interfaces;

public interface IPropuestasService
{
    Task<List<PropuestaListResponseDto>> GetAllAsync(PropuestaQueryDto query);

    Task<PropuestaDetailResponseDto?> GetByIdAsync(int id);

    Task<PropuestaResponseDto?> CreateAsync(PropuestaCreateRequestDto request);

    Task<bool> UpdateAsync(int id, PropuestaUpdateRequestDto request);

    Task<bool> DeleteAsync(int id);

    Task<bool> ExistsAsync(int id);
}
