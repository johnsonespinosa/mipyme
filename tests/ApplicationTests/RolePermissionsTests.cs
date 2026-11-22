using Infrastructure.Authorization;
using Xunit;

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
            Permissions.ProductosRead,
            Permissions.ProductosWrite,
            Permissions.CategoriasRead,
            Permissions.PedidosRead,
            Permissions.PedidosWrite,
            Permissions.InventarioRead
        }.OrderBy(p => p).ToArray();

        var permissions = RolePermissions.GetPermissionsForRole("Vendedor");
        
        Assert.Equal(expected, permissions);
    }

    [Fact]
    public void GetPermissionsForRole_Almacenero_ReturnsExpectedPermissions()
    {
        var expected = new[]
        {
            Permissions.ProductosRead,
            Permissions.CategoriasRead,
            Permissions.InventarioRead,
            Permissions.InventarioWrite
        }.OrderBy(p => p).ToArray();

        var permissions = RolePermissions.GetPermissionsForRole("Almacenero");
        
        Assert.Equal(expected, permissions);
    }

    [Fact]
    public void GetPermissionsForRole_Cliente_ReturnsExpectedPermissions()
    {
        var expected = new[]
        {
            Permissions.ProductosRead,
            Permissions.CategoriasRead,
            Permissions.PedidosRead,
            Permissions.PedidosWrite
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

    [Fact]
    public void GetAllPermissionsForRoles_WithMultipleRoles_ReturnsDistinctOrdered()
    {
        var permissions = RolePermissions.GetAllPermissionsForRoles(new[] { "Vendedor", "Cliente" });
        
        var expected = new[]
        {
            Permissions.CategoriasRead,
            Permissions.InventarioRead,
            Permissions.PedidosRead,
            Permissions.PedidosWrite,
            Permissions.ProductosRead,
            Permissions.ProductosWrite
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
        var permissions = RolePermissions.GetAllPermissionsForRoles(new[] { "Vendedor", "Vendedor" });
        
        Assert.Equal(6, permissions.Count); // Vendedor has 6 unique permissions
    }
}