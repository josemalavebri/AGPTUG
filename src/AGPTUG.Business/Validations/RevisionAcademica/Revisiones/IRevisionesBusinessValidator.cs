namespace AGPTUG.Business.Validations.RevisionAcademica.Revisiones;

public interface IRevisionesBusinessValidator
{
    void ValidateExists(RevisionResponseDto? revision);
    void ValidateCreate(RevisionCreateRequestDto request);
    void ValidateCreateResult(RevisionResponseDto? revision);
    void ValidateUpdate(RevisionUpdateRequestDto request);
    void ValidateUpdateResult(bool updated);
    void ValidateObservacionCreate( ObservacionCreateRequestDto request);
    void ValidateObservacionCreateResult( ObservacionResponseDto? observacion);
}
