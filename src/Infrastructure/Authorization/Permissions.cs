namespace Infrastructure.Authorization;

public static class Permissions
{
    public const string ProductosRead = "productos:read";
    public const string ProductosWrite = "productos:write";
    public const string CategoriasRead = "categorias:read";
    public const string CategoriasWrite = "categorias:write";
    public const string InventarioRead = "inventario:read";
    public const string InventarioWrite = "inventario:write";
    public const string PedidosRead = "pedidos:read";
    public const string PedidosWrite = "pedidos:write";
    public const string UsuariosRead = "usuarios:read";
    public const string UsuariosWrite = "usuarios:write";
    // Deferred permissions (US-44, US-60, US-90) - not assigned to roles yet
    public const string PermisosRead = "permisos:read";
    public const string PermisosWrite = "permisos:write";
    public const string PagosRead = "pagos:read";
    public const string PagosWrite = "pagos:write";
    public const string ReportesRead = "reportes:read";

    public static readonly IReadOnlyList<string> All = new[]
    {
        ProductosRead,
        ProductosWrite,
        CategoriasRead,
        CategoriasWrite,
        InventarioRead,
        InventarioWrite,
        PedidosRead,
        PedidosWrite,
        UsuariosRead,
        UsuariosWrite,
        PermisosRead,
        PermisosWrite,
        PagosRead,
        PagosWrite,
        ReportesRead
    }.OrderBy(p => p).ToArray();
}