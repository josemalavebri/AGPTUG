namespace AGPTUG.Web.Infrastructure.Validations.GestionUsuarios.Usuarios;

public sealed class UsuarioPerfilDocenteCreateRequestValidator : AbstractValidator<UsuarioPerfilDocenteCreateRequestDto>
{
    public UsuarioPerfilDocenteCreateRequestValidator()
    {
        RuleFor(x => x.TituloTercerNivel).RequiredText("El título de tercer nivel", 200);
        RuleFor(x => x.TituloTercerNivel)
            .Must(value => !string.Equals(value?.Trim(), "Pendiente de completar", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Debe ingresar el título de tercer nivel.");
        RuleFor(x => x.TituloCuartoNivel).OptionalText("El título de cuarto nivel", 200);
        RuleFor(x => x.TipoTrabajoTitulacionId).PositiveId("El tipo de trabajo de titulación");
        RuleFor(x => x.AreasConocimientoIds).NotEmpty()
            .WithMessage("Debe seleccionar al menos un área de conocimiento.")
            .Must(ids => ids is not null && ids.Distinct().Count() == ids.Count)
            .WithMessage("No se permiten áreas de conocimiento duplicadas.");
        RuleForEach(x => x.AreasConocimientoIds).GreaterThan(0)
            .WithMessage("El identificador del área debe ser mayor que cero.");
    }
}
