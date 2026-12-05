/* namespace AGPTUG.Web.Infrastructure.Validations;

public sealed class ValidatorUsuarioCreateRequest : AbstractValidator<UsuarioCreateRequestDto>
{
    public ValidatorUsuarioCreateRequest()
    {
        RuleFor(x => x.Nombres)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
                .WithMessage("Los nombres son obligatorios.")
            .MaximumLength(100)
                .WithMessage("Los nombres no pueden superar los 100 caracteres.")
            .Matches(@"^[\p{L}\p{M}]+(?:[ '-][\p{L}\p{M}]+)*$")
                .WithMessage("Los nombres contienen caracteres no válidos.");

        RuleFor(x => x.Apellidos)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
                .WithMessage("Los apellidos son obligatorios.")
            .MaximumLength(100)
                .WithMessage("Los apellidos no pueden superar los 100 caracteres.")
            .Matches(@"^[\p{L}\p{M}]+(?:[ '-][\p{L}\p{M}]+)*$")
                .WithMessage("Los apellidos contienen caracteres no válidos.");

        RuleFor(x => x.Cedula)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
                .WithMessage("La cédula es obligatoria.")
            .Length(10)
                .WithMessage("La cédula debe contener exactamente 10 dígitos.")
            .Matches(@"^[0-9]{10}$")
                .WithMessage("La cédula debe contener únicamente números.");
                
        RuleFor(x => x.Telefono)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
                .WithMessage("El teléfono es obligatorio.")
            .Length(10)
                .WithMessage("El teléfono debe contener exactamente 10 dígitos.")
            .Matches(@"^[0-9]{10}$")
                .WithMessage("El teléfono debe contener únicamente números.");

        RuleFor(x => x.Correo)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
                .WithMessage("El correo electrónico es obligatorio.")
            .MaximumLength(150)
                .WithMessage("El correo no puede superar los 150 caracteres.")
            .EmailAddress()
                .WithMessage("El correo electrónico no tiene un formato válido.");

        RuleFor(x => x.Contrasena)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
                .WithMessage("La contraseña es obligatoria.")
            .MinimumLength(8)
                .WithMessage("La contraseña debe contener al menos 8 caracteres.");

        RuleFor(x => x.IdsRoles)
            .NotNull()
                .WithMessage("La lista de roles es obligatoria.")
            .NotEmpty()
                .WithMessage("Debe asignar al menos un rol.")
            .Must(roles => roles.Distinct().Count() == roles.Count)
                .WithMessage("No se permiten roles duplicados.");

        RuleForEach(x => x.IdsRoles)
            .GreaterThan(0)
                .WithMessage("Los identificadores de roles deben ser mayores que cero.");
    }
}
 */