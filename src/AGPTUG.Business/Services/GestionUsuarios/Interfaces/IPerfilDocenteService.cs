
namespace AGPTUG.Business.Services.GestionUsuarios.Interfaces;

public interface IPerfilDocenteService
{
    Task<List<PerfilDocenteListResponseDto>> GetAllAsync(UsuarioActor actor);

    Task<PerfilDocenteDetailResponseDto?> GetByIdAsync(UsuarioActor actor,
        int id);

    Task<List<PersonaDisponibleResponseDto>> GetPersonasDisponiblesAsync(UsuarioActor actor);

    Task<PerfilDocenteResponseDto?> CreateAsync(UsuarioActor actor,
        PerfilDocenteCreateRequestDto request);

    Task<PerfilDocenteResponseDto?> UpdateAsync(UsuarioActor actor,
        int id,
        PerfilDocenteUpdateRequestDto request);

    Task<bool> DeleteAsync(UsuarioActor actor,
        int id);

    Task<bool> ExistsAsync(int id);
}