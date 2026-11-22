using Application.Common.Data;
using Application.Common.Messaging;
using Domain.Entities;
using Domain.Events;
using SharedKernel;

namespace Application.Features.Products.Commands.Create;

public record CreateProductCommand(
    Guid CategoryId,
    string Name,
    string Description,
    decimal Price,
    string? Sku) : ICommand<Guid>;
    
internal sealed class CreateProductCommandHandler(IApplicationDbContext context) : ICommandHandler<CreateProductCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var product = new Product(command.CategoryId, command.Name, command.Description, command.Price, command.Sku);
        
        product.Raise(new ProductCreatedDomainEvent(product.Id));
        
        await context.Products.AddAsync(product, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        
        return Result.Success(product.Id);
    }
}