namespace AGPTUG.Business.Validations;

public class PropuestaBusinessValidator
{
    public void ValidateExists(PropuestaDetailResponseDto? propuesta)
    {
        // Validar existencia de la propuesta.
    }

    public void ValidateCreate(PropuestaCreateRequestDto request)
    {
        // Validaciones de datos de creación.
    }

    public void ValidateUpdate(PropuestaUpdateRequestDto request)
    {
        // Validaciones de datos de actualización.
    }

    public void ValidateUpdateResult(bool updated)
    {
        // Validar resultado de actualización.
    }
}
