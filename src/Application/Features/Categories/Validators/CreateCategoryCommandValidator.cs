using Application.Features.Categories.Commands;
using FluentValidation;

namespace Application.Features.Categories.Validators;

internal sealed class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(command => command.Name).NotEmpty().MaximumLength(100);
    }
}