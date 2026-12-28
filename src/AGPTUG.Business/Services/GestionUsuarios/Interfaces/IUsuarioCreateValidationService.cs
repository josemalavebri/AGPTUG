namespace AGPTUG.Business.Services.GestionUsuarios.Interfaces;

public interface IUsuarioCreateValidationService
{
    Task<IReadOnlyDictionary<string, string[]>> GetCreateErrorsAsync(
        UsuarioCreateRequestDto request);
}
