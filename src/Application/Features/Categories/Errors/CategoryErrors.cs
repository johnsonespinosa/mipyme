using SharedKernel;

namespace Application.Features.Categories.Errors;

public static class CategoryErrors
{
    public static Error NotFound(Guid categoryId) => Error.NotFound(
        "Categories.NotFound",
        $"The category with Id = '{categoryId}' was not found");

    public static Error Conflict(string description) => Error.Conflict(
        "Categories.Conflict",
        description);
}