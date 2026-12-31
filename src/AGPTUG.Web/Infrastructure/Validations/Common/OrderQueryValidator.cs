namespace AGPTUG.Web.Infrastructure.Validations.Common;

public sealed class OrderQueryValidator : AbstractValidator<OrderQueryDto>
{
    public OrderQueryValidator()
    {
        RuleFor(x => x.Orden).IsInEnum();
    }
}
