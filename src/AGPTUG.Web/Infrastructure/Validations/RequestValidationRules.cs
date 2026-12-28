namespace AGPTUG.Web.Infrastructure.Validations;

internal static class RequestValidationRules
{
    public static IRuleBuilderOptions<T, string> RequiredText<T>(
        this IRuleBuilder<T, string> rule, string field, int maxLength)
    {
        return rule.NotEmpty().WithMessage($"El valor de «{field}» es obligatorio.")
            .MaximumLength(maxLength)
            .WithMessage($"El valor de «{field}» no puede superar los {maxLength} caracteres.");
    }

    public static IRuleBuilderOptions<T, string?> OptionalText<T>(
        this IRuleBuilder<T, string?> rule, string field, int maxLength)
    {
        return rule.MaximumLength(maxLength)
            .WithMessage($"El valor de «{field}» no puede superar los {maxLength} caracteres.");
    }

    public static IRuleBuilderOptions<T, string> RequiredEmail<T>(
        this IRuleBuilder<T, string> rule, int maxLength)
    {
        return rule.RequiredText("El correo", maxLength)
            .Matches(@"\A[^\r\n]*\z").WithMessage("El correo no puede contener saltos de línea.")
            .EmailAddress().WithMessage("El correo no tiene un formato válido.");
    }

    public static IRuleBuilderOptions<T, string> RequiredCedula<T>(
        this IRuleBuilder<T, string> rule)
    {
        return rule.NotEmpty().WithMessage("La cédula es obligatoria.")
            .Matches("^[0-9]{10}$")
            .WithMessage("La cédula debe contener exactamente 10 dígitos.");
    }

    public static IRuleBuilderOptions<T, string> RequiredPhone<T>(
        this IRuleBuilder<T, string> rule)
    {
        return rule.NotEmpty().WithMessage("El teléfono es obligatorio.")
            .Matches("^[0-9]{10}$")
            .WithMessage("El teléfono debe contener exactamente 10 dígitos.");
    }

    public static IRuleBuilderOptions<T, string> RequiredPersonName<T>(
        this IRuleBuilderInitial<T, string> rule, string field)
    {
        return rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage($"El valor de «{field}» es obligatorio.")
            .MaximumLength(100)
            .WithMessage($"El valor de «{field}» no puede superar los 100 caracteres.")
            .Matches(@"^[\p{L}\p{M}]+(?:[ '-][\p{L}\p{M}]+)*$")
            .WithMessage($"El valor de «{field}» contiene caracteres no válidos.");
    }

    public static IRuleBuilderOptions<T, string> StrongPassword<T>(
        this IRuleBuilder<T, string> rule)
    {
        return rule.NotEmpty().WithMessage("La contraseña es obligatoria.")
            .MinimumLength(8)
            .WithMessage("La contraseña debe tener al menos 8 caracteres.")
            .Matches(@"\p{Lu}")
            .WithMessage("La contraseña debe incluir una mayúscula.")
            .Matches(@"\p{Ll}")
            .WithMessage("La contraseña debe incluir una minúscula.")
            .Matches("[0-9]")
            .WithMessage("La contraseña debe incluir un número.");
    }

    public static IRuleBuilderOptions<T, int> PositiveId<T>(
        this IRuleBuilder<T, int> rule, string field)
    {
        return rule.GreaterThan(0)
            .WithMessage($"{field} debe ser mayor que cero.");
    }

    public static IRuleBuilderOptions<T, int?> OptionalPositiveId<T>(
        this IRuleBuilder<T, int?> rule, string field)
    {
        return rule.Must(id => id is null or > 0)
            .WithMessage($"{field} debe ser mayor que cero.");
    }
}
