using FluentValidation;

namespace Application.Features.Products.Commands.UpdateStock;

internal sealed class UpdateStockCommandValidator : AbstractValidator<UpdateStockCommand>
{
    public UpdateStockCommandValidator()
    {
        RuleFor(command => command.Quantity).GreaterThanOrEqualTo(0);
    }
}