
namespace AGPTUG.Business.Services.GestionUsuarios.Interfaces;

public interface IPerfilDocenteService
{
    Task<List<PerfilDocenteListResponseDto>> GetAllAsync();

    Task<PerfilDocenteDetailResponseDto?> GetByIdAsync(int id);

    Task<List<PersonaDisponibleResponseDto>> GetPersonasDisponiblesAsync();

    Task<List<TipoTrabajoTitulacionOptionDto>> GetTiposTrabajoTitulacionAsync();

    Task<PerfilDocenteResponseDto?> CreateAsync(PerfilDocenteCreateRequestDto request);

    Task<PerfilDocenteResponseDto?> UpdateAsync(int id,
        PerfilDocenteUpdateRequestDto request);

    Task<bool> DeleteAsync(int id);

    Task<bool> ExistsAsync(int id);
}
