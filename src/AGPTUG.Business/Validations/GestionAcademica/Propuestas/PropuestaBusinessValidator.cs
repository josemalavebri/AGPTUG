namespace AGPTUG.Business.Validations.GestionAcademica.Propuestas;

public class PropuestaBusinessValidator : IPropuestaBusinessValidator
{
    public void ValidateExists(PropuestaDetailResponseDto? propuesta)
    {
        if (propuesta is null)
            throw new BusinessException(ErrorCode.NotFound, "No se encontró la propuesta.");
    }

    public void ValidatePilotoSinAntecedente(bool esPiloto, int? antecedenteId)
    {
        if (esPiloto && antecedenteId.HasValue)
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

    public void ValidatePilotoAntecedente(bool? esPiloto)
    {
        if (esPiloto is null)
            throw new BusinessException(ErrorCode.NotFound, "No se encontró el piloto antecedente.");

        if (esPiloto is false)
            throw new BusinessException(ErrorCode.BusinessRule,
                "Una propuesta no puede tener de antecedente otra propuesta, solo una propuesta piloto");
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

    public void ValidatePilotIdentityUnchanged(PropuestaDetailResponseDto propuesta, PropuestaUpdateRequestDto request)
    {
        if (propuesta.EsPiloto != request.EsPiloto || propuesta.PropuestaPilotoAntecedenteId != request.PropuestaPilotoAntecedenteId)
            throw new BusinessException(ErrorCode.Conflict, "El tipo de piloto y su antecedente no se pueden cambiar al editar.");
    }

    public void ValidateNoDerivedProposals(bool hasDerivedProposals)
    {
        if (hasDerivedProposals)
            throw new BusinessException(ErrorCode.Conflict, "El piloto ya está asignado a una propuesta o tiene propuestas derivadas.");
    }

    public void ValidateNoReviewerAssignment(bool hasAssignment)
    {
        if (hasAssignment)
            throw new BusinessException(ErrorCode.Conflict, "No se puede desactivar una propuesta que ya fue asignada a un revisor.");
    }

    public void ValidateUpdateResult(bool updated)
    {
        if (!updated)
            throw new BusinessException(ErrorCode.NotFound, "No se encontró la propuesta.");
    }
}
