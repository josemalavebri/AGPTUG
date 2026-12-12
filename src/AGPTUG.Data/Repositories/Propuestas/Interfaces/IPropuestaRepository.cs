namespace AGPTUG.Data.Repositories.Propuestas.Interfaces;

public interface IPropuestaRepository
{
    Task<List<PropuestaListResponseDto>> GetAllAsync(
        PropuestaQueryDto query);

    Task<PropuestaDetailResponseDto?> GetByIdAsync(int id);

    Task<PropuestaResponseDto?> CreateAsync(
        int cicloAcademicoId,
        PropuestaCreateRequestDto request);

    Task<bool> UpdateAsync(
        int id,
        PropuestaUpdateRequestDto request); 

    Task<bool> ExistsAsync(int id);
}