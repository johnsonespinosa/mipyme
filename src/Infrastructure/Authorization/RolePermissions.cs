using System.Collections.Frozen;

namespace Infrastructure.Authorization;

public static class RolePermissions
{
    private static readonly FrozenDictionary<string, IReadOnlyList<string>> Map =
        new Dictionary<string, IReadOnlyList<string>>
        {
            ["Administrador"] = Permissions.All,
            ["Vendedor"] = new[]
            {
                Permissions.ProductsRead,
                Permissions.ProductsWrite,
                Permissions.CategoriesRead,
                Permissions.OrdersRead,
                Permissions.OrdersWrite,
                Permissions.InventoryRead
            }.OrderBy(p => p).ToArray(),
            ["Almacenero"] = new[]
            {
                Permissions.ProductsRead,
                Permissions.CategoriesRead,
                Permissions.InventoryRead,
                Permissions.InventoryWrite
            }.OrderBy(p => p).ToArray(),
["Cliente"] = new[]
{
    Permissions.ProductsRead,
    Permissions.CategoriesRead,
    Permissions.OrdersRead,
    Permissions.OrdersWrite
}.OrderBy(p => p).ToArray()
        }.ToFrozenDictionary();

    public static IReadOnlyList<string> GetPermissionsForRole(string role) =>
        Map.TryGetValue(role, out var permissions) ? permissions : Array.Empty<string>();

    public static IReadOnlyList<string> GetAllPermissionsForRoles(IEnumerable<string> roles) =>
        roles.SelectMany(GetPermissionsForRole).Distinct().OrderBy(p => p).ToArray();
}