namespace AGPTUG.Business.Services.Interfaces;

public interface IPropuestaService
{
    Task<List<PropuestaListResponseDto>> GetAllAsync();

    Task<PropuestaDetailResponseDto?> GetByIdAsync(int id);

    Task<PropuestaResponseDto> CreateAsync(PropuestaCreateRequestDto request);

    Task UpdateAsync(int id, PropuestaUpdateRequestDto request);
}
