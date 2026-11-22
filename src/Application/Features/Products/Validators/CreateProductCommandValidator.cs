using FluentValidation;

namespace Application.Features.Products.Commands.Create;

internal sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(command => command.Name).NotEmpty().MaximumLength(100);
        RuleFor(command => command.Description).NotEmpty();
        RuleFor(command => command.Price).GreaterThan(0);
        RuleFor(command => command.Sku).NotEmpty().MaximumLength(50);
    }
}