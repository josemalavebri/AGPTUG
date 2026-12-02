namespace AGPTUG.Business.Services.Interfaces;

public interface IAsignacionService
{
    Task<List<AsignacionListResponseDto>> GetAllAsync();

    Task<AsignacionDetailResponseDto?> GetByIdAsync(int id);

    Task<AsignacionResponseDto> CreateAsync(
        AsignacionCreateRequestDto request);
}
