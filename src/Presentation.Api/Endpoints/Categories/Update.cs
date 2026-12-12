using Application.Common.DTOs;
using Application.Features.Categories.Commands;
using Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;

namespace Presentation.Api.Endpoints.Categories;

internal sealed class Update : IEndpoint
{
    private sealed class Request
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    /// <summary>
    /// Updates an existing category.
    /// </summary>
    /// <returns>The updated category.</returns>
    /// <response code="200">Category updated successfully.</returns>
    /// <response code="400">Validation error.</returns>
    /// <response code="401">Unauthorized.</returns>
    /// <response code="403">Forbidden - missing categorias:write permission.</returns>
    /// <response code="404">Category not found.</response>
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("api/v1/categories/{id:guid}", async (
            Guid id,
            [FromBody] Request request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var command = new UpdateCategoryCommand(id, request.Name, request.Description);
            var result = await sender.Send(command, cancellationToken);

            return result.Match(
                category => Results.Ok(category),
                CustomResults.Problem);
        })
        .WithTags(Tags.Categories)
        .WithName("UpdateCategory")
        .RequireAuthorization(Permissions.CategoriesWrite)
        .Produces<CategoryDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}