using Application.Common.Data;
using Application.Common.Messaging;
using Application.Features.Products.Errors;
using Domain.Events;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Products.Commands.UpdateStock;

public record UpdateStockCommand(Guid ProductId, int Quantity) : ICommand;

internal sealed class UpdateStockCommandHandler(IApplicationDbContext context) : ICommandHandler<UpdateStockCommand>
{
    public async Task<Result> Handle(UpdateStockCommand command, CancellationToken cancellationToken)
    {
        var productFromDb = await context.Products.SingleOrDefaultAsync(product => product.Id.Equals(command.ProductId), cancellationToken: cancellationToken);
        if (productFromDb == null)
            return Result.Failure(ProductErrors.NotFound(command.ProductId));
        
        productFromDb.Raise(new ProductUpdatedStockDomainEvent(productFromDb.Id));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}