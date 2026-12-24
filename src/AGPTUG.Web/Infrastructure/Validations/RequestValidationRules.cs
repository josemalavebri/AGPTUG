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

    public static IRuleBuilderOptions<T, string?> RequiredNullableText<T>(
        this IRuleBuilder<T, string?> rule, string field, int maxLength)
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
            .EmailAddress().WithMessage("El correo no tiene un formato válido.");
    }

    public static IRuleBuilderOptions<T, string> RequiredCedula<T>(
        this IRuleBuilder<T, string> rule)
    {
        return rule.NotEmpty().WithMessage("La cédula es obligatoria.")
            .Matches("^[0-9]{10}$")
            .WithMessage("La cédula debe contener exactamente 10 dígitos.");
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
