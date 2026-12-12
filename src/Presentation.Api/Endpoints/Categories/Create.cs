using Application.Features.Categories.Commands;
using Infrastructure.Authorization;
using MediatR;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;

namespace Presentation.Api.Endpoints.Categories;

internal sealed class Create : IEndpoint
{
    private sealed class Request
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/categories", async (Request request, ISender sender, CancellationToken cancellationToken) =>
            {
                var command = new CreateCategoryCommand(request.Name, request.Description);

                var result = await sender.Send(command, cancellationToken);

                return result.Match(Results.Ok, CustomResults.Problem);
            })
            .WithTags(Tags.Categories)
            .RequireAuthorization(Permissions.CategoriesWrite);
    }
}