using AGPTUG.Models.CiclosAcademicos.Request;
using AGPTUG.Models.CiclosAcademicos.Response;

namespace AGPTUG.Business.Validations;

public class CicloAcademicoBusinessValidator
{
    public void ValidateExists(CicloAcademicoDetailResponseDto? ciclo)
    {
        // Validar que el ciclo exista.
    }

    public void ValidateVigente(CicloAcademicoDetailResponseDto? ciclo)
    {
        // Validar que exista un ciclo académico vigente.
    }

    public void ValidateCreate(CicloAcademicoCreateRequestDto request)
    {
        // Validar los datos de creación.
        // Validar fechas, orden y estado.
        // Validar que no exista otro ciclo vigente si corresponde.
    }

    public void ValidateUpdate(CicloAcademicoUpdateRequestDto request)
    {
        // Validar los datos de actualización.
        // Validar las restricciones de modificación según el estado.
    }

    public void ValidateUpdateResult(bool updated)
    {
        // Validar que la actualización se haya realizado.
    }
}
