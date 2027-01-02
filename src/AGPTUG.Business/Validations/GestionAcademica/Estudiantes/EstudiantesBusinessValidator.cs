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

    public void ValidateUpdateResult(EstudianteResponseDto? estudiante)
    {
        // Validar el resultado de la actualización.
    }
}
