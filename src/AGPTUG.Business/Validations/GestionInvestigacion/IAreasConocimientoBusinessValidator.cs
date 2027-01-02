namespace AGPTUG.Business.Validations.GestionInvestigacion;

public interface IAreasConocimientoBusinessValidator
{
    void ValidateExists(AreaConocimientoResponseDto? area);
    void ValidateNameIsUnique(bool exists);
    void ValidateOperationResult(bool succeeded);
}
