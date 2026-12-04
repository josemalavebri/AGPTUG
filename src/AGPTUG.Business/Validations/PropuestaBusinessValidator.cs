using AGPTUG.Models.Propuestas.Request;
using AGPTUG.Models.Propuestas.Response;

namespace AGPTUG.Business.Validations;

public class PropuestaBusinessValidator
{
    public void ValidateExists(PropuestaDetailResponseDto? propuesta)
    {
        // Validar que la propuesta exista.
    }

    public void ValidateCreate(PropuestaCreateRequestDto request)
    {
        // Validar los datos de creación.
        // Validar que exista uno o dos estudiantes.
        // Validar que los estudiantes no tengan otra participación
        // en el ciclo académico vigente.
        // Validar la sublínea de investigación.
        // Validar el piloto, cuando corresponda.
        // Validar que exista un ciclo académico vigente.
    }

    public void ValidateCreateResult(PropuestaResponseDto? propuesta)
    {
        // Validar el resultado de la creación.
    }

    public void ValidateUpdate(PropuestaUpdateRequestDto request)
    {
        // Validar los datos de actualización.
        // La modificación académica debe generar una nueva versión.
    }

    public void ValidateUpdateResult(bool updated)
    {
        // Validar el resultado de la actualización.
    }
}
