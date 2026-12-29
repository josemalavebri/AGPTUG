namespace AGPTUG.Business.Validations.GestionInvestigacion;

public interface IAreasConocimientoBusinessValidator
{
    void ValidateExists(AreaConocimientoResponseDto? area);
    void ValidateCreate(AreaConocimientoCreateRequestDto request);
    void ValidateUpdate(AreaConocimientoUpdateRequestDto request);
    void ValidateNameIsUnique(bool exists);
    void ValidateOperationResult(bool succeeded);
}
