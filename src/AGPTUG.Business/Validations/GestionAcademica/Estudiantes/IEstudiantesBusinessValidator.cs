namespace AGPTUG.Business.Validations.GestionAcademica.Estudiantes;

public interface IEstudiantesBusinessValidator
{
    void ValidateExists(EstudianteDetailResponseDto? estudiante);
    void ValidateExistsByCedula(EstudianteResponseDto? estudiante);
    void ValidatePersonIsNotUser(bool exists);
    void ValidateCreateResult(EstudianteResponseDto? estudiante);
    void ValidateUpdateResult(EstudianteResponseDto? estudiante);
}
