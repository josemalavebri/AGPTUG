namespace AGPTUG.Web.Infrastructure.Filters;

public sealed class ValidationModelFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var errors = new Dictionary<string, string[]>();

        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null)
                continue;

            var validatorType = argument is IFormFile
                ? typeof(IValidator<IFormFile>)
                : typeof(IValidator<>).MakeGenericType(argument.GetType());

            var validator =
                context.HttpContext.RequestServices
                    .GetService(validatorType) as IValidator;

            if (validator is null)
                continue;

            var validationContext =
                new ValidationContext<object>(argument);

            var validationResult =
                await validator.ValidateAsync(
                    validationContext,
                    context.HttpContext.RequestAborted);

            if (!validationResult.IsValid)
            {
                var validatorErrors = validationResult.Errors
                    .GroupBy(error => ToJsonFieldName(error.PropertyName))
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                            ? "El valor enviado no es válido."
                            : error.ErrorMessage).ToArray());

                foreach (var error in validatorErrors)
                    errors[error.Key] = error.Value;
            }
        }

        var hasJsonError = context.ModelState.Keys.Any(key => key.StartsWith('$'));
        var parameterNames = context.ActionDescriptor.Parameters
            .Select(parameter => parameter.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var entry in context.ModelState.Where(entry => entry.Value?.Errors.Count > 0))
        {
            if (hasJsonError && parameterNames.Contains(entry.Key))
                continue;

            var fieldName = ToJsonFieldName(entry.Key);

            if (errors.ContainsKey(fieldName))
                continue;

            errors[fieldName] = entry.Value!.Errors
                .Select(error => entry.Key.StartsWith('$')
                    ? "El valor enviado no tiene el formato esperado."
                    : string.IsNullOrWhiteSpace(error.ErrorMessage)
                    ? "El valor enviado no es válido."
                    : error.ErrorMessage)
                .ToArray();
        }

        if (errors.Count > 0)
            throw new ValidationWebException(
                "La solicitud contiene datos inválidos.", errors);

        await next();
    }

    private static string ToJsonFieldName(string propertyName)
    {
        if (string.IsNullOrWhiteSpace(propertyName) || propertyName == "$")
            return propertyName;

        if (propertyName.StartsWith("$.", StringComparison.Ordinal))
            propertyName = propertyName[2..];

        return string.Join('.', propertyName.Split('.').Select(segment =>
        {
            var index = segment.IndexOf('[');
            var name = index < 0 ? segment : segment[..index];
            return JsonNamingPolicy.CamelCase.ConvertName(name)
                + (index < 0 ? string.Empty : segment[index..]);
        }));
    }
}
