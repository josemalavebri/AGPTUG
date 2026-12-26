namespace AGPTUG.Business.Validations.GestionInvestigacion.TiposTrabajosTitulacion;

public interface ITiposTrabajosTitulacionBusinessValidator
{
    void ValidateExists(TipoTrabajoTitulacionDetailResponseDto? tipoTrabajo);
    void ValidateCreate(TipoTrabajoTitulacionCreateRequestDto request);
    void ValidateUpdate(TipoTrabajoTitulacionUpdateRequestDto request);
    void ValidateUpdateResult(bool updated);
}
