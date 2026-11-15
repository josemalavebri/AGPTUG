using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AGPTUG.Web.Infra.Filters;

public sealed class ValidationModelFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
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
                await validator.ValidateAsync(validationContext);

            if (!validationResult.IsValid)
            {
                var message = string.Join(
                    " ",
                    validationResult.Errors.Select(e =>
                        string.IsNullOrWhiteSpace(e.ErrorMessage)
                            ? "El valor enviado no es válido."
                            : e.ErrorMessage));

                throw new Exceptions.ValidationException(message);
            }
        }

        await next();
    }
}