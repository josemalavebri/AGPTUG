using AGPTUG.Models.Estudiantes.Request;
using AGPTUG.Models.Estudiantes.Response;

namespace AGPTUG.Business.Validations;

public class EstudianteBusinessValidator
{
    public void ValidateExists(EstudianteDetailResponseDto? estudiante)
    {
        // Validar que el estudiante exista.
    }

    public void ValidateExistsByCedula(EstudianteResponseDto? estudiante)
    {
        // Validar que el estudiante exista mediante su cédula.
    }

    public void ValidateCreate(EstudianteCreateRequestDto request)
    {
        // Validar los datos de creación.
        // Validar formato de cédula y correo.
    }

    public void ValidateCreateResult(EstudianteResponseDto? estudiante)
    {
        // Validar el resultado de la creación.
    }

    public void ValidateUpdate(EstudianteUpdateRequestDto request)
    {
        // Validar los datos de actualización.
    }

    public void ValidateUpdateResult(EstudianteResponseDto? estudiante)
    {
        // Validar el resultado de la actualización.
    }
}
