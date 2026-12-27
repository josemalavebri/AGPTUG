
namespace AGPTUG.Business.Validations.RevisionAcademica.Asignaciones;

public class AsignacionesBusinessValidator : IAsignacionesBusinessValidator
{
    public void ValidateExists(AsignacionDetailResponseDto? asignacion)
    {
        if (asignacion is null)
            throw new BusinessException(ErrorCode.NotFound, "No se encontró la asignación.");
    }

    public void ValidateCreate(AsignacionCreateRequestDto request)
    {
        if (request.PropuestaId <= 0 || request.UsuarioId <= 0)
            throw new BusinessException(ErrorCode.Validation, "La propuesta y el usuario son obligatorios.");
    }

    public void ValidatePropuestaExists(bool exists)
    {
        if (!exists)
            throw new BusinessException(ErrorCode.NotFound, "No se encontró la propuesta.");
    }

    public void ValidateNoAsignacion(bool exists)
    {
        if (exists)
            throw new BusinessException(ErrorCode.Conflict, "La propuesta ya tiene una asignación.");
    }

    public void ValidateUsuarioExists(bool exists)
    {
        if (!exists)
            throw new BusinessException(ErrorCode.NotFound, "No se encontró el usuario.");
    }

    public void ValidateRevisorActivo(bool exists)
    {
        if (!exists)
            throw new BusinessException(ErrorCode.Conflict, "El usuario debe estar activo y tener el rol de revisor.");
    }

    public void ValidateCreateResult(
        AsignacionDetailResponseDto? asignacion)
    {
        if (asignacion is null)
            throw new BusinessException(ErrorCode.Conflict, "No se pudo crear la asignación.");
    }

    public void ValidatePropuestaExists(
        AsignacionDetailResponseDto? asignacion)
    {
        ValidateExists(asignacion);
    }
}
