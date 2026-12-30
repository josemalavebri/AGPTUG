namespace AGPTUG.Web.Infrastructure.Validations.GestionUsuarios.Usuarios;

public sealed class UsuarioQueryValidator : AbstractValidator<UsuarioQueryDto>
{
    public UsuarioQueryValidator()
    {
        RuleFor(x => x.RolId).OptionalPositiveId("El rol");
        RuleFor(x => x.Page).InclusiveBetween(1, 1000000);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.OrdenFechaCreacion).IsInEnum();
        RuleFor(x => x.Buscar).MaximumLength(200);
    }
}
