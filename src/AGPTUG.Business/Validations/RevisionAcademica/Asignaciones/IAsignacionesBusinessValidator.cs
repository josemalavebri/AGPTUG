namespace AGPTUG.Business.Validations.RevisionAcademica.Asignaciones;

public interface IAsignacionesBusinessValidator
{
    void ValidateExists(AsignacionDetailResponseDto? asignacion);
    void ValidateCreate(AsignacionCreateRequestDto request);
    void ValidateCreateResult( AsignacionDetailResponseDto? asignacion);
    void ValidatePropuestaExists( AsignacionDetailResponseDto? asignacion);
}
