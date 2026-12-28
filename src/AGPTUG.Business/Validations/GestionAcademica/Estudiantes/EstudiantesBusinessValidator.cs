namespace AGPTUG.Business.Validations.GestionAcademica.Estudiantes;

public class EstudiantesBusinessValidator : IEstudiantesBusinessValidator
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
        ValidateEmails(request.CorreoPersonal, request.CorreoInstitucional);
    }

    public void ValidatePersonIsNotUser(bool exists)
    {
        if (exists)
            throw new BusinessException(ErrorCode.Conflict,
                "Una persona con cuenta de usuario no puede registrarse como estudiante.");
    }

    public void ValidateCreateResult(EstudianteResponseDto? estudiante)
    {
        // Validar el resultado de la creación.
    }

    public void ValidateUpdate(EstudianteUpdateRequestDto request)
    {
        ValidateEmails(request.CorreoPersonal, request.CorreoInstitucional);
    }

    private static void ValidateEmails(string? personal, string? estudiantil)
    {
        if (string.IsNullOrWhiteSpace(personal) || string.IsNullOrWhiteSpace(estudiantil))
            throw new BusinessException(ErrorCode.Validation,
                "El correo personal y el correo estudiantil son obligatorios.");
    }

    public void ValidateUpdateResult(EstudianteResponseDto? estudiante)
    {
        // Validar el resultado de la actualización.
    }
}
