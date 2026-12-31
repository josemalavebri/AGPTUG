namespace AGPTUG.Business.Services.RevisionAcademica.Interfaces;

public interface IRevisionesService
{
    Task<List<RevisionResponseDto>> GetAllAsync(
        RevisionQueryDto query,
        int? propietarioRequeridoId);

    Task<List<RevisionListResponseDto>> GetAllByUsuarioAsync(
        int usuarioId, OrderQueryDto? query = null);

    Task<RevisionDetailResponseDto?> GetDetailByAsignacionAsync(
        int asignacionId,
        int? propietarioRequeridoId);

    Task<RevisionResponseDto?> GetByIdAsync(int id, int? propietarioRequeridoId);
    Task<RevisionResponseDto?> CreateAsync(
        int asignacionId,
        RevisionCreateRequestDto request,
        int? propietarioRequeridoId);

    Task<RevisionResponseDto?> RequestReviewerChangeAsync(
        int asignacionId,
        RevisionCreateRequestDto request,
        int? propietarioRequeridoId);

    Task<bool> UpdateAsync(
        int id,
        RevisionUpdateRequestDto request,
        int? propietarioRequeridoId);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsByVersionAsync(int versionPropuestaId);

    Task<List<ObservacionResponseDto>> GetObservacionesAsync(
        int revisionId,
        int? propietarioRequeridoId);

    Task<ObservacionResponseDto?> CreateObservacionAsync(
        ObservacionCreateRequestDto request,
        int? propietarioRequeridoId);
}
