using Application.Common.Data;
using Application.Common.Messaging;
using Application.Features.Categories.Errors;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Categories.Commands;

public record DeleteCategoryCommand(Guid Id) : ICommand;

internal sealed class DeleteCategoryCommandHandler(IApplicationDbContext context)
    : ICommandHandler<DeleteCategoryCommand>
{
    public async Task<Result> Handle(
        DeleteCategoryCommand command,
        CancellationToken cancellationToken)
    {
        var category = await context.Categories.FindAsync(
            [command.Id], cancellationToken);

        if (category is null)
        {
            return Result.Failure(CategoryErrors.NotFound(command.Id));
        }

        var hasProducts = await context.Products
            .AnyAsync(p => p.CategoryId == command.Id, cancellationToken);

        if (hasProducts)
        {
            return Result.Failure(CategoryErrors.Conflict(
                $"The category '{category.Name}' cannot be deleted because it has associated products."));
        }

        context.Categories.Remove(category);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}