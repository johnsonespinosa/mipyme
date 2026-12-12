using Application.Common.Data;
using Application.Common.DTOs;
using Application.Common.Messaging;
using Application.Features.Categories.Errors;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Categories.Queries;

public record GetCategoryByIdQuery(Guid Id) : IQuery<CategoryDto>;

internal sealed class GetCategoryByIdQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetCategoryByIdQuery, CategoryDto>
{
    public async Task<Result<CategoryDto>> Handle(
        GetCategoryByIdQuery query,
        CancellationToken cancellationToken)
    {
        var categoryDto = await context.Categories
            .Where(category => category.Id == query.Id)
            .Select(category => new CategoryDto(category.Id, category.Name, category.Description))
            .FirstOrDefaultAsync(cancellationToken);

        return categoryDto is null ? Result.Failure<CategoryDto>(CategoryErrors.NotFound(query.Id)) : Result.Success(categoryDto);
    }
}