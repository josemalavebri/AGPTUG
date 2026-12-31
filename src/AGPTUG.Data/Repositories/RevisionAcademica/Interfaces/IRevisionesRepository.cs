namespace AGPTUG.Data.Repositories.RevisionAcademica.Interfaces;

public interface IRevisionesRepository
{
    Task<List<RevisionResponseDto>> GetAllAsync(
        RevisionQueryDto query);


    Task<List<RevisionListResponseDto>> GetAllByUsuarioAsync(
    int usuarioId, OrderQueryDto? query = null);

    Task<RevisionDetailResponseDto?> GetDetailByAsignacionAsync(int asignacionId);

    Task<RevisionResponseDto?> GetByIdAsync(int id);

    Task<RevisionResponseDto?> CreateAsync(
        int asignacionId,
        RevisionCreateRequestDto request);

    Task<RevisionResponseDto?> RequestReviewerChangeAsync(
        int asignacionId,
        RevisionCreateRequestDto request);

    Task<bool> UpdateAsync(
        int id,
        RevisionUpdateRequestDto request);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsByVersionAsync(int versionPropuestaId);

    Task<List<ObservacionResponseDto>> GetObservacionesAsync(
        int revisionId);

    Task<ObservacionResponseDto?> CreateObservacionAsync(
        ObservacionCreateRequestDto request);


}
