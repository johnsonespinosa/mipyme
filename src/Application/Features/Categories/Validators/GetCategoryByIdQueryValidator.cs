using Application.Features.Categories.Queries;
using FluentValidation;

namespace Application.Features.Categories.Validators;

internal sealed class GetCategoryByIdQueryValidator : AbstractValidator<GetCategoryByIdQuery>
{
    public GetCategoryByIdQueryValidator()
    {
        RuleFor(query => query.Id).NotEmpty();
    }
}