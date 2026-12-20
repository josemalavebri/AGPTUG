namespace AGPTUG.Data.Repositories.GestionAcademica.PerfilDocente.Interfaces;

public interface IPerfilDocenteRepository
{
    Task<List<PerfilDocenteListResponseDto>> GetAllAsync();

    Task<PerfilDocenteDetailResponseDto?> GetByIdAsync(int id);

    Task<List<PersonaDisponibleResponseDto>> GetPersonasDisponiblesAsync();

    Task<PerfilDocenteResponseDto?> CreateAsync(
        PerfilDocenteCreateRequestDto request);

    Task<PerfilDocenteResponseDto?> UpdateAsync(
        int id,
        PerfilDocenteUpdateRequestDto request);

    Task<bool> DeleteAsync(int id);

    Task<bool> ExistsAsync(int id);
}