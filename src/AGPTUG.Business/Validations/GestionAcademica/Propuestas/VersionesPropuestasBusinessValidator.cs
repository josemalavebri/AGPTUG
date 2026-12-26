namespace AGPTUG.Business.Validations.GestionAcademica.Propuestas;

public class VersionesPropuestasBusinessValidator : IVersionesPropuestasBusinessValidator
{
    public void ValidateExists(VersionPropuestaResponseDto? version)
    {
        // Validar que la versión exista.
    }

    public void ValidateCreate(VersionPropuestaCreateRequestDto request)
    {
        // Validar los datos de creación.
        // Validar que la versión contenga la información académica completa.
    }

    public void ValidateProposalExists(bool exists)
    {
        // Validar que la propuesta asociada exista.
    }

    public void ValidateHasCurrentVersion(bool hasCurrentVersion)
    {
        // Validar que la propuesta tenga una versión actual.
    }

    public void ValidateCreateResult(VersionPropuestaResponseDto? version)
    {
        // Validar el resultado de la creación.
    }
}
