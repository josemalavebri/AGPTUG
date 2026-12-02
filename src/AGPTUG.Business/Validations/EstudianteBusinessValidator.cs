namespace AGPTUG.Business.Validations;

public class EstudianteBusinessValidator
{
    public void ValidateExists(EstudianteDetailResponseDto? estudiante)
    {
        // Validar existencia del estudiante.
    }

    public void ValidateCreate(EstudianteCreateRequestDto request)
    {
        // Validaciones de datos de creación.
    }

    public void ValidateUpdate(EstudianteUpdateRequestDto request)
    {
        // Validaciones de datos de actualización.
    }

    public void ValidateUpdateResult(bool updated)
    {
        // Validar resultado de actualización.
    }

    public void ValidateDeleteResult(bool deleted)
    {
        // Validar resultado de eliminación.
    }
}
