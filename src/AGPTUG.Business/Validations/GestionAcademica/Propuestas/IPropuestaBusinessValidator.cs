namespace AGPTUG.Business.Validations.GestionAcademica.Propuestas;

public interface IPropuestaBusinessValidator
{
    void ValidateExists(PropuestaDetailResponseDto? propuesta);
    void ValidateCreate(PropuestaCreateRequestDto request);
    void ValidateCicloVigente(bool exists);
    void ValidateEstudianteExists(bool exists);
    void ValidateEstudianteDisponible(bool hasParticipation);
    void ValidateSublineaExists(bool exists);
    void ValidatePilotoExists(bool exists);
    void ValidateCreateResult(PropuestaResponseDto? propuesta);
    void ValidateUpdate(PropuestaUpdateRequestDto request);
    void ValidateUpdateResult(bool updated);
}
