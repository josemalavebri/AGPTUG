
namespace AGPTUG.Business.Validations.RevisionAcademica.Asignaciones;

public class AsignacionesBusinessValidator : IAsignacionesBusinessValidator
{
    public void ValidateExists(AsignacionDetailResponseDto? asignacion)
    {
        // Validar que la asignación exista.
    }

    public void ValidateCreate(AsignacionCreateRequestDto request)
    {
        // Validar los datos de creación.
        // Validar que la propuesta exista.
        // Validar que la propuesta no tenga otra asignación.
        // Validar que el usuario exista y esté activo.
        // Validar que el usuario tenga el rol de revisor.
    }

    public void ValidateCreateResult(
        AsignacionDetailResponseDto? asignacion)
    {
        // Validar el resultado de la creación.
    }

    public void ValidatePropuestaExists(
        AsignacionDetailResponseDto? asignacion)
    {
        // Validar que exista una asignación para la propuesta.
    }
}
