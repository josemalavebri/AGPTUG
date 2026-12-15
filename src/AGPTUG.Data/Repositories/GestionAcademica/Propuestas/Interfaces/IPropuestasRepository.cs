namespace AGPTUG.Data.Repositories.GestionAcademica.Propuestas.Interfaces;

public interface IPropuestasRepository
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