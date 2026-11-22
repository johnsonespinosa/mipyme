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
                Permissions.ProductosRead,
                Permissions.ProductosWrite,
                Permissions.CategoriasRead,
                Permissions.PedidosRead,
                Permissions.PedidosWrite,
                Permissions.InventarioRead
            }.OrderBy(p => p).ToArray(),
            ["Almacenero"] = new[]
            {
                Permissions.ProductosRead,
                Permissions.CategoriasRead,
                Permissions.InventarioRead,
                Permissions.InventarioWrite
            }.OrderBy(p => p).ToArray(),
["Cliente"] = new[]
{
    Permissions.ProductosRead,
    Permissions.CategoriasRead,
    Permissions.PedidosRead,
    Permissions.PedidosWrite
}.OrderBy(p => p).ToArray()
        }.ToFrozenDictionary();

    public static IReadOnlyList<string> GetPermissionsForRole(string role) =>
        Map.TryGetValue(role, out var permissions) ? permissions : Array.Empty<string>();

    public static IReadOnlyList<string> GetAllPermissionsForRoles(IEnumerable<string> roles) =>
        roles.SelectMany(GetPermissionsForRole).Distinct().OrderBy(p => p).ToArray();
}