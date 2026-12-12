using Application.Features.Products.Queries;
using FluentValidation;

namespace Application.Features.Products.Validators;

internal sealed class GetProductByIdQueryValidator : AbstractValidator<GetProductByIdQuery>
{
    public GetProductByIdQueryValidator()
    {
        RuleFor(query => query.Id).NotEmpty();
    }
}