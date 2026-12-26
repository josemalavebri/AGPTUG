namespace AGPTUG.Business.Services.RevisionAcademica.Interfaces;

public interface IRevisionesService
{
    Task<List<RevisionResponseDto>> GetAllAsync(
        UsuarioActor actor,
        RevisionQueryDto query);

    Task<List<RevisionListResponseDto>> GetAllByUsuarioAsync(
        UsuarioActor usuario);

    Task<RevisionDetailResponseDto?> GetDetailByAsignacionAsync(
        UsuarioActor actor,
        int asignacionId);

    Task<RevisionResponseDto?> GetByIdAsync(UsuarioActor actor, int id);
    Task<RevisionResponseDto?> CreateAsync(
        UsuarioActor actor,
        int asignacionId,
        RevisionCreateRequestDto request);

    Task<RevisionResponseDto?> RequestReviewerChangeAsync(
        UsuarioActor actor,
        int asignacionId,
        RevisionCreateRequestDto request);

    Task<bool> UpdateAsync(
        UsuarioActor actor,
        int id,
        RevisionUpdateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsByVersionAsync(int versionPropuestaId);

    Task<List<ObservacionResponseDto>> GetObservacionesAsync(
        UsuarioActor actor,
        int revisionId);

    Task<ObservacionResponseDto?> CreateObservacionAsync(
        UsuarioActor actor,
        ObservacionCreateRequestDto request);
}
