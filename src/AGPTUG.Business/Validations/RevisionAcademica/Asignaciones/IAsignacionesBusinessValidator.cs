namespace AGPTUG.Business.Validations.RevisionAcademica.Asignaciones;

public interface IAsignacionesBusinessValidator
{
    void ValidateExists(AsignacionDetailResponseDto? asignacion);
    void ValidateCreate(AsignacionCreateRequestDto request);
    void ValidatePropuestaExists(bool exists);
    void ValidateNoAsignacion(bool exists);
    void ValidateUsuarioExists(bool exists);
    void ValidateRevisorActivo(bool exists);
    void ValidateCreateResult( AsignacionDetailResponseDto? asignacion);
    void ValidatePropuestaExists( AsignacionDetailResponseDto? asignacion);
}
