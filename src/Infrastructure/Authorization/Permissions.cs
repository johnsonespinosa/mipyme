namespace Infrastructure.Authorization;

public static class Permissions
{
    public const string ProductsRead = "products:read";
    public const string ProductsWrite = "products:write";
    public const string CategoriesRead = "categories:read";
    public const string CategoriesWrite = "categories:write";
    public const string InventoryRead = "inventory:read";
    public const string InventoryWrite = "inventory:write";
    public const string OrdersRead = "orders:read";
    public const string OrdersWrite = "orders:write";
    public const string UsersRead = "users:read";
    public const string UsersWrite = "users:write";
    // Deferred permissions (US-44, US-60, US-90) - not assigned to roles yet
    public const string PermissionsRead = "permissions:read";
    public const string PermissionsWrite = "permissions:write";
    public const string PaymentsRead = "payments:read";
    public const string PaymentsWrite = "payments:write";
    public const string ReportsRead = "reports:read";

    public static readonly IReadOnlyList<string> All = new[]
    {
        ProductsRead,
        ProductsWrite,
        CategoriesRead,
        CategoriesWrite,
        InventoryRead,
        InventoryWrite,
        OrdersRead,
        OrdersWrite,
        UsersRead,
        UsersWrite,
        PermissionsRead,
        PermissionsWrite,
        PaymentsRead,
        PaymentsWrite,
        ReportsRead
    }.OrderBy(p => p).ToArray();
}
