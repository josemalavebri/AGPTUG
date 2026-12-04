using AGPTUG.Models.Propuestas.Request;
using AGPTUG.Models.Propuestas.Response;

namespace AGPTUG.Data.Repositories.Interfaces;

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