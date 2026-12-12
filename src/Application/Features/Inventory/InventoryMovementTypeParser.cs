using Domain.Enums;

namespace Application.Features.Inventory;

internal static class InventoryMovementTypeParser
{
    public static bool TryParse(string? value, out InventoryMovementType type)
    {
        type = default;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var trimmed = value.Trim();

        return Enum.TryParse(trimmed, ignoreCase: true, out type) &&
               Enum.IsDefined(type) &&
               string.Equals(trimmed, type.ToString(), StringComparison.OrdinalIgnoreCase);
    }
}
