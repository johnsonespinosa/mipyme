using Infrastructure.Authorization;

namespace ApplicationTests;

public class RolePermissionsTests
{
    [Fact]
    public void GetPermissionsForRole_Administrador_ReturnsAllPermissions()
    {
        var permissions = RolePermissions.GetPermissionsForRole("Administrador");
        
        Assert.Equal(Permissions.All.Count, permissions.Count);
        Assert.Equal(Permissions.All, permissions);
    }

    [Fact]
    public void GetPermissionsForRole_Vendedor_ReturnsExpectedPermissions()
    {
        var expected = new[]
        {
            Permissions.ProductsRead,
            Permissions.ProductsWrite,
            Permissions.CategoriesRead,
            Permissions.OrdersRead,
            Permissions.OrdersWrite,
            Permissions.InventoryRead
        }.OrderBy(p => p).ToArray();

        var permissions = RolePermissions.GetPermissionsForRole("Vendedor");
        
        Assert.Equal(expected, permissions);
    }

    [Fact]
    public void GetPermissionsForRole_Almacenero_ReturnsExpectedPermissions()
    {
        var expected = new[]
        {
            Permissions.ProductsRead,
            Permissions.CategoriesRead,
            Permissions.InventoryRead,
            Permissions.InventoryWrite
        }.OrderBy(p => p).ToArray();

        var permissions = RolePermissions.GetPermissionsForRole("Almacenero");
        
        Assert.Equal(expected, permissions);
    }

    [Fact]
    public void GetPermissionsForRole_Cliente_ReturnsExpectedPermissions()
    {
        var expected = new[]
        {
            Permissions.ProductsRead,
            Permissions.CategoriesRead,
            Permissions.OrdersRead,
            Permissions.OrdersWrite
        }.OrderBy(p => p).ToArray();

        var permissions = RolePermissions.GetPermissionsForRole("Cliente");
        
        Assert.Equal(expected, permissions);
    }

    [Fact]
    public void GetPermissionsForRole_UnknownRole_ReturnsEmpty()
    {
        var permissions = RolePermissions.GetPermissionsForRole("Inexistente");
        
        Assert.Empty(permissions);
    }

    private static readonly string[] Roles = ["Vendedor", "Cliente"];

    [Fact]
    public void GetAllPermissionsForRoles_WithMultipleRoles_ReturnsDistinctOrdered()
    {
        var permissions = RolePermissions.GetAllPermissionsForRoles(Roles);
        
        var expected = new[]
        {
            Permissions.CategoriesRead,
            Permissions.InventoryRead,
            Permissions.OrdersRead,
            Permissions.OrdersWrite,
            Permissions.ProductsRead,
            Permissions.ProductsWrite
        }.OrderBy(p => p).ToArray();

        Assert.Equal(expected, permissions);
    }

    [Fact]
    public void GetAllPermissionsForRoles_WithEmptyRoles_ReturnsEmpty()
    {
        var permissions = RolePermissions.GetAllPermissionsForRoles(Array.Empty<string>());
        
        Assert.Empty(permissions);
    }

    [Fact]
    public void GetAllPermissionsForRoles_WithDuplicateRoles_ReturnsDistinct()
    {
        var permissions = RolePermissions.GetAllPermissionsForRoles(Roles);
        
        Assert.Equal(6, permissions.Count); // Vendedor has 6 unique permissions
    }
}