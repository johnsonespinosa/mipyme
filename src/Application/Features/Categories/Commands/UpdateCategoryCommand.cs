using Application.Common.Data;
using Application.Common.DTOs;
using Application.Common.Messaging;
using Application.Features.Categories.Errors;
using FluentValidation;
using SharedKernel;

namespace Application.Features.Categories.Commands;

public record UpdateCategoryCommand(Guid Id, string Name, string? Description) : ICommand<CategoryDto>;

internal sealed class UpdateCategoryCommandHandler(IApplicationDbContext context)
    : ICommandHandler<UpdateCategoryCommand, CategoryDto>
{
    public async Task<Result<CategoryDto>> Handle(
        UpdateCategoryCommand command,
        CancellationToken cancellationToken)
    {
        var category = await context.Categories.FindAsync(
            [command.Id], cancellationToken);

        if (category is null)
        {
            return Result.Failure<CategoryDto>(CategoryErrors.NotFound(command.Id));
        }

        category.Update(command.Name, command.Description);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(new CategoryDto(category.Id, category.Name));
    }
}