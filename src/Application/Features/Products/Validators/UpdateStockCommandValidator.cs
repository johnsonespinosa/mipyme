using Application.Features.Products.Commands;
using FluentValidation;

namespace Application.Features.Products.Validators;

internal sealed class UpdateStockCommandValidator : AbstractValidator<UpdateStockCommand>
{
    public UpdateStockCommandValidator()
    {
        RuleFor(command => command.Quantity).NotEqual(0);
    }
}