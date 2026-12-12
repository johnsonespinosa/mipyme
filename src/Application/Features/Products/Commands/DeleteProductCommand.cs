using Application.Common.Data;
using Application.Common.Messaging;
using Application.Features.Products.Errors;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Products.Commands;

public record DeleteProductCommand(Guid Id) : ICommand;

internal sealed class DeleteProductCommandHandler(IApplicationDbContext context)
    : ICommandHandler<DeleteProductCommand>
{
    public async Task<Result> Handle(
        DeleteProductCommand command,
        CancellationToken cancellationToken)
    {
        var product = await context.Products.FindAsync(
            [command.Id], cancellationToken);

        if (product is null)
        {
            return Result.Failure(ProductErrors.NotFound(command.Id));
        }

        var hasOrderItems = await context.OrderItems
            .AnyAsync(oi => oi.ProductId == command.Id, cancellationToken);

        if (hasOrderItems)
        {
            return Result.Failure(ProductErrors.HasOrders(command.Id));
        }

        context.Products.Remove(product);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
