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

        if (request.EsPiloto && request.PilotoId.HasValue)
            throw new BusinessException(ErrorCode.Validation, "Una propuesta piloto no puede tener un piloto antecedente.");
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

    public void ValidatePilotoDisponible(bool available)
    {
        if (!available)
            throw new BusinessException(ErrorCode.Conflict, "El piloto antecedente no está activo o vigente.");
    }

    public void ValidateCreateResult(PropuestaResponseDto? propuesta)
    {
        if (propuesta is null)
            throw new BusinessException(ErrorCode.Conflict, "No se pudo crear la propuesta.");
    }

    public void ValidateUpdate(PropuestaUpdateRequestDto request)
    {
        if (request.EstudiantesIds is null || request.EstudiantesIds.Count is < 1 or > 2 ||
            request.EstudiantesIds.Any(id => id <= 0) ||
            request.EstudiantesIds.Distinct().Count() != request.EstudiantesIds.Count)
            throw new BusinessException(ErrorCode.Validation, "La propuesta debe tener uno o dos estudiantes distintos.");
        if (request.SublineaInvestigacionId <= 0 || request.PilotoId is <= 0 ||
            string.IsNullOrWhiteSpace(request.Titulo) ||
            string.IsNullOrWhiteSpace(request.ObjetivoGeneral) ||
            string.IsNullOrWhiteSpace(request.ObjetivosEspecificos) ||
            string.IsNullOrWhiteSpace(request.Alcance) ||
            (request.TieneDocenteAuspiciante && string.IsNullOrWhiteSpace(request.DocenteAuspicia)) ||
            (request.EsProyectoFci && string.IsNullOrWhiteSpace(request.NombreFci)))
            throw new BusinessException(ErrorCode.Validation, "Los datos de la propuesta no son válidos.");
    }

    public void ValidatePilotIdentityUnchanged(PropuestaDetailResponseDto propuesta, PropuestaUpdateRequestDto request)
    {
        if (propuesta.EsPiloto != request.EsPiloto || propuesta.PilotoId != request.PilotoId)
            throw new BusinessException(ErrorCode.Conflict, "El tipo de piloto y su antecedente no se pueden cambiar al editar.");
    }

    public void ValidateNoDerivedProposals(bool hasDerivedProposals)
    {
        if (hasDerivedProposals)
            throw new BusinessException(ErrorCode.Conflict, "No se puede desactivar un piloto con propuestas derivadas.");
    }

    public void ValidateUpdateResult(bool updated)
    {
        if (!updated)
            throw new BusinessException(ErrorCode.NotFound, "No se encontró la propuesta.");
    }
}
