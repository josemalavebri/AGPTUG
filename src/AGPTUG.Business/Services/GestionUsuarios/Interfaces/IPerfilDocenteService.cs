
namespace AGPTUG.Business.Services.GestionUsuarios.Interfaces;

public interface IPerfilDocenteService
{
    Task<List<PerfilDocenteListResponseDto>> GetAllAsync(OrderQueryDto? query = null);

    Task<PerfilDocenteDetailResponseDto?> GetByIdAsync(int id);

    Task<List<PersonaDisponibleResponseDto>> GetPersonasDisponiblesAsync();

    Task<List<TipoTrabajoTitulacionOptionDto>> GetTiposTrabajoTitulacionAsync();

    Task<PerfilDocenteResponseDto?> CreateAsync(PerfilDocenteCreateRequestDto request);

    Task<PerfilDocenteResponseDto?> UpdateAsync(int id,
        PerfilDocenteUpdateRequestDto request);

    Task<bool> DeleteAsync(int id);

    Task ReactivarAsync(int personaId, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(int id);
}
