namespace AGPTUG.Data.Repositories.GestionUsuarios.Interfaces;

public interface IPerfilDocenteRepository
{
    Task<List<PerfilDocenteListResponseDto>> GetAllAsync(OrderQueryDto? query = null);

    Task<PerfilDocenteDetailResponseDto?> GetByIdAsync(int id);

    Task<List<PersonaDisponibleResponseDto>> GetPersonasDisponiblesAsync();

    Task<List<TipoTrabajoTitulacionOptionDto>> GetTiposTrabajoTitulacionAsync();

    Task<PerfilDocenteResponseDto?> CreateAsync(
        PerfilDocenteCreateRequestDto request);

    Task<PerfilDocenteResponseDto?> UpdateAsync(
        int id,
        PerfilDocenteUpdateRequestDto request);

    Task<bool> DeleteAsync(int id);

    Task<bool> ReactivarAsync(int personaId, CancellationToken cancellationToken);

    Task<bool> TieneAsignacionesVigentesAsync(int id);

    Task<bool> ExistsAsync(int id);
}
