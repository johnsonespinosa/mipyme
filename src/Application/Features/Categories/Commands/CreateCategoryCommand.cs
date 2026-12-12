using Application.Common.Data;
using Application.Common.Messaging;
using Domain.Entities;
using Domain.Events;
using SharedKernel;

namespace Application.Features.Categories.Commands;

public record CreateCategoryCommand(string Name, string? Description) : ICommand<Guid>;

internal sealed class CreateCategoryCommandHandler(IApplicationDbContext context) : ICommandHandler<CreateCategoryCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateCategoryCommand command, CancellationToken cancellationToken)
    {
        var category = Category.Create(command.Name, command.Description);

        category.Raise(new CategoryCreatedDomainEvent(category.Id));

        await context.Categories.AddAsync(category, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(category.Id);
    }
}