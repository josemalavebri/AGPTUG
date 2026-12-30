
namespace AGPTUG.Data.Repositories.GestionUsuarios.Interfaces;

public interface IUsuariosRepository
{
    Task<PagedResult<UsuarioListResponseDto>> GetAllAsync(UsuarioQueryDto query);

    Task<UsuarioDetailResponseDto?> GetByIdAsync(int id);

    Task<UsuarioResponseDto?> CreateAsync(
        UsuarioCreateRequestDto request);

    Task<IReadOnlyDictionary<string, string[]>> GetCreateProfileErrorsAsync(
        string cedula, UsuarioPerfilDocenteCreateRequestDto perfil);

    Task<UsuarioResponseDto?> UpdateAsync(
        int id,
        UsuarioUpdateRequestDto request);

    Task<bool> DeleteAsync(int id);

    Task<bool> TienePerfilDocenteActivoAsync(int id);

    Task<bool> TieneAsignacionesActivasAsync(int id);

    Task<bool> TieneRevisionesPendientesAsync(int id);

    Task<bool> ExistsAsync(int id);
    Task<bool> ExistsByCedulaAsync(string cedula);
    Task<bool> ExistsByCorreoPersonalEnOtraPersonaAsync(string correoPersonal, string cedula);
    Task<bool> ExistsByCorreoInstitucionalEnOtraPersonaAsync(string correoInstitucional, string cedula);
    Task<bool> ExistsActiveReviewerAsync(int id);
}
