using AGPTUG.Models.Asignaciones.Request;
using AGPTUG.Models.Asignaciones.Response;

namespace AGPTUG.Business.Validations;

public class AsignacionBusinessValidator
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
