using Application.Features.Products.Commands;
using FluentValidation;

namespace Application.Features.Products.Validators;

internal sealed class DeleteProductCommandValidator : AbstractValidator<DeleteProductCommand>
{
    public DeleteProductCommandValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
    }
}