namespace AGPTUG.Business.Validations.GestionAcademica.Propuestas;

public class PropuestaBusinessValidator : IPropuestaBusinessValidator
{
    public void ValidateExists(PropuestaDetailResponseDto? propuesta)
    {
        if (propuesta is null)
            throw new BusinessException(ErrorCode.NotFound, "No se encontró la propuesta.");
    }

    public void ValidateCreate(PropuestaCreateRequestDto request)
    {
        if (request.EstudiantesIds is null || request.EstudiantesIds.Count is < 1 or > 2 ||
            request.EstudiantesIds.Any(id => id <= 0) ||
            request.EstudiantesIds.Distinct().Count() != request.EstudiantesIds.Count)
            throw new BusinessException(ErrorCode.Validation, "La propuesta debe tener uno o dos estudiantes distintos.");

        if (request.SublineaInvestigacionId <= 0)
            throw new BusinessException(ErrorCode.Validation, "La sublínea de investigación es obligatoria.");

        if (request.PilotoId is <= 0)
            throw new BusinessException(ErrorCode.Validation, "El identificador del piloto no es válido.");
    }

    public void ValidateCicloVigente(bool exists)
    {
        if (!exists)
            throw new BusinessException(ErrorCode.Conflict, "No existe un ciclo académico vigente.");
    }

    public void ValidateEstudianteExists(bool exists)
    {
        if (!exists)
            throw new BusinessException(ErrorCode.NotFound, "No se encontró uno de los estudiantes.");
    }

    public void ValidateEstudianteDisponible(bool hasParticipation)
    {
        if (hasParticipation)
            throw new BusinessException(ErrorCode.Conflict, "Uno de los estudiantes ya participa en una propuesta del ciclo vigente.");
    }

    public void ValidateSublineaExists(bool exists)
    {
        if (!exists)
            throw new BusinessException(ErrorCode.NotFound, "No se encontró la sublínea de investigación.");
    }

    public void ValidatePilotoExists(bool exists)
    {
        if (!exists)
            throw new BusinessException(ErrorCode.NotFound, "No se encontró el piloto antecedente.");
    }

    public void ValidateCreateResult(PropuestaResponseDto? propuesta)
    {
        if (propuesta is null)
            throw new BusinessException(ErrorCode.Conflict, "No se pudo crear la propuesta.");
    }

    public void ValidateUpdate(PropuestaUpdateRequestDto request)
    {
        // Validar los datos de actualización.
        // La modificación académica debe generar una nueva versión.
    }

    public void ValidateUpdateResult(bool updated)
    {
        if (!updated)
            throw new BusinessException(ErrorCode.NotFound, "No se encontró la propuesta.");
    }
}
