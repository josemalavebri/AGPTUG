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
    void ValidatePilotoDisponible(bool available);
    void ValidateCreateResult(PropuestaResponseDto? propuesta);
    void ValidateUpdate(PropuestaUpdateRequestDto request);
    void ValidatePilotIdentityUnchanged(PropuestaDetailResponseDto propuesta, PropuestaUpdateRequestDto request);
    void ValidateNoDerivedProposals(bool hasDerivedProposals);
    void ValidateUpdateResult(bool updated);
}
