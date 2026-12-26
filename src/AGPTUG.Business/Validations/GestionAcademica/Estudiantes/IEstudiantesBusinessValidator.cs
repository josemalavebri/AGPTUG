namespace AGPTUG.Business.Validations.GestionAcademica.Estudiantes;

public interface IEstudiantesBusinessValidator
{
    void ValidateExists(EstudianteDetailResponseDto? estudiante);
    void ValidateExistsByCedula(EstudianteResponseDto? estudiante);
    void ValidateCreate(EstudianteCreateRequestDto request);
    void ValidateCreateResult(EstudianteResponseDto? estudiante);
    void ValidateUpdate(EstudianteUpdateRequestDto request);
    void ValidateUpdateResult(EstudianteResponseDto? estudiante);
}
