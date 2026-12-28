namespace AGPTUG.Business.Validations.GestionUsuarios;

public class UsuariosBusinessValidator : IUsuariosBusinessValidator
{
    public void ValidateExists(UsuarioDetailResponseDto? usuario)
    {
        // Validar que el usuario exista.
    }

    public void ValidateCreate(UsuarioCreateRequestDto request)
    {
        // Validar los datos de creación.
        // Validar cédula, correo personal, contraseña y roles.
    }

    public void ValidateCreateUniqueness(bool cedulaUsuario, bool cedulaEstudiante,
        bool correoPersonal, bool correoInstitucional)
    {
        var errores = GetCreateUniquenessErrors(cedulaUsuario, cedulaEstudiante,
            correoPersonal, correoInstitucional);
        if (errores.Count > 0)
            throw new BusinessException(ErrorCode.Validation,
                "La solicitud contiene datos ya registrados.", errores);
    }

    public IReadOnlyDictionary<string, string[]> GetCreateUniquenessErrors(bool cedulaUsuario,
        bool cedulaEstudiante, bool correoPersonal, bool correoInstitucional)
    {
        var errores = new Dictionary<string, string[]>();
        if (cedulaUsuario)
            errores["cedula"] = ["La cédula ya está registrada para un usuario."];
        else if (cedulaEstudiante)
            errores["cedula"] = ["Una persona registrada como estudiante no puede tener una cuenta de usuario."];
        if (correoPersonal)
            errores["correoPersonal"] = ["El correo personal ya está registrado."];
        if (correoInstitucional)
            errores["correoInstitucional"] = ["El correo institucional ya está registrado."];
        return errores;
    }

    public void ValidateCreateResult(UsuarioResponseDto? usuario)
    {
        // Validar el resultado de la creación.
    }

    public void ValidateUpdate(UsuarioUpdateRequestDto request)
    {
        // Validar los datos de actualización.
    }

    public void ValidateUpdateResult(UsuarioResponseDto? usuario)
    {
        // Validar el resultado de la actualización.
    }
}
