using AGPTUG.Models.Pilotos.Request;
using AGPTUG.Models.Pilotos.Response;

namespace AGPTUG.Business.Validations;

public class PilotoBusinessValidator
{
    public void ValidateExists(PilotoDetailResponseDto? piloto)
    {
        // Validar que el piloto exista.
    }

    public void ValidateCreate(PilotoCreateRequestDto request)
    {
        // Validar los datos de creación.
        // Validar que la versión de propuesta esté aprobada.
        // Validar que la versión no tenga ya un piloto asociado.
        // Validar que exista un ciclo académico vigente.
    }

    public void ValidateCreateResult(PilotoDetailResponseDto? piloto)
    {
        // Validar el resultado de la creación.
    }

    public void ValidateUpdate(PilotoUpdateRequestDto request)
    {
        // Validar los datos de actualización.
        // Validar las restricciones de modificación del piloto.
    }

    public void ValidateUpdateResult(bool updated)
    {
        // Validar el resultado de la actualización.
    }
}
