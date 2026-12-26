namespace AGPTUG.Business.Validations.GestionAcademica.Propuestas;

public interface IVersionesPropuestasBusinessValidator
{
    void ValidateExists(VersionPropuestaResponseDto? version);
    void ValidateCreate(VersionPropuestaCreateRequestDto request);
    void ValidateProposalExists(bool exists);
    void ValidateHasCurrentVersion(bool hasCurrentVersion);
    void ValidateCreateResult(VersionPropuestaResponseDto? version);
}
