using AGPTUG.Models.DTOs.Revisiones.Request;
using AGPTUG.Models.Revisiones.Request;
using AGPTUG.Models.Revisiones.Response;

namespace AGPTUG.Business.Validations;

public class RevisionBusinessValidator
{
    public void ValidateExists(RevisionResponseDto? revision)
    {
        // Validar que la revisión exista.
    }

    public void ValidateCreate(RevisionCreateRequestDto request)
    {
        // Validar que la versión de propuesta exista.
        // Validar que la asignación exista.
        // Validar que la versión pertenezca a la propuesta asignada.
        // Validar que no exista otra revisión para esa versión.
    }

    public void ValidateCreateResult(RevisionResponseDto? revision)
    {
        // Validar el resultado de la creación.
    }

    public void ValidateUpdate(RevisionUpdateRequestDto request)
    {
        // Validar los datos de actualización.
        // Validar las transiciones de estado permitidas.
    }

    public void ValidateUpdateResult(bool updated)
    {
        // Validar el resultado de la actualización.
    }

    public void ValidateObservacionCreate(
        ObservacionCreateRequestDto request)
    {
        // Validar el contenido de la observación.
        // Validar que corresponda a una revisión existente.
    }

    public void ValidateObservacionCreateResult(
        ObservacionResponseDto? observacion)
    {
        // Validar el resultado de la creación de la observación.
    }
}
