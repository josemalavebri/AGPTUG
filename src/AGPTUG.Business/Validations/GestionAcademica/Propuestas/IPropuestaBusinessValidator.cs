namespace AGPTUG.Business.Validations.GestionAcademica.Propuestas;

public interface IPropuestaBusinessValidator
{
    void ValidateExists(PropuestaDetailResponseDto? propuesta);
    void ValidatePilotoSinAntecedente(bool esPiloto, int? antecedenteId);
    void ValidateCicloVigente(bool exists);
    void ValidateEstudianteExists(bool exists);
    void ValidateEstudianteDisponible(bool hasParticipation);
    void ValidateSublineaExists(bool exists);
    void ValidatePilotoAntecedente(bool? esPiloto);
    void ValidatePilotoDisponible(bool available);
    void ValidateCreateResult(PropuestaResponseDto? propuesta);
    void ValidatePilotIdentityUnchanged(PropuestaDetailResponseDto propuesta, PropuestaUpdateRequestDto request);
    void ValidateNoDerivedProposals(bool hasDerivedProposals);
    void ValidateNoReviewerAssignment(bool hasAssignment);
    void ValidateUpdateResult(bool updated);
}
