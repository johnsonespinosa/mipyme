using Application.Features.Categories.Commands;
using FluentValidation;

namespace Application.Features.Categories.Validators;

internal sealed class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(command => command.Name).NotEmpty().MaximumLength(200);
        RuleFor(command => command.Id).NotEmpty();
    }
}