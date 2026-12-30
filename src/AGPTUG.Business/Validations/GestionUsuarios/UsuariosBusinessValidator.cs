namespace AGPTUG.Business.Validations.GestionUsuarios;

public class UsuariosBusinessValidator : IUsuariosBusinessValidator
{
    public void ValidateExists(UsuarioDetailResponseDto? usuario)
    {
        // Validar que el usuario exista.
    }

    public void ValidateCreate(UsuarioCreateRequestDto request)
    {
        if (request.PerfilDocente is null)
            return;

        var perfil = request.PerfilDocente;
        var errores = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(perfil.TituloTercerNivel) ||
            perfil.TituloTercerNivel.Length > 200 ||
            string.Equals(perfil.TituloTercerNivel.Trim(), "Pendiente de completar", StringComparison.OrdinalIgnoreCase))
            errores["perfilDocente.tituloTercerNivel"] = ["Debe ingresar un título de tercer nivel válido."];
        if (perfil.TituloCuartoNivel?.Length > 200)
            errores["perfilDocente.tituloCuartoNivel"] = ["El título de cuarto nivel no puede superar 200 caracteres."];
        if (perfil.TipoTrabajoTitulacionId <= 0)
            errores["perfilDocente.tipoTrabajoTitulacionId"] = ["Debe seleccionar un tipo de trabajo de titulación."];
        if (perfil.AreasConocimientoIds is null || perfil.AreasConocimientoIds.Count == 0 ||
            perfil.AreasConocimientoIds.Any(id => id <= 0) ||
            perfil.AreasConocimientoIds.Distinct().Count() != perfil.AreasConocimientoIds.Count)
            errores["perfilDocente.areasConocimientoIds"] = ["Debe seleccionar áreas de conocimiento válidas y sin duplicados."];
        if (errores.Count > 0)
            throw new BusinessException(ErrorCode.Validation,
                "Los datos del perfil docente no son válidos.", errores);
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
