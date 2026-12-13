using SharedKernel;

namespace Application.Features.Products.Errors;

public static class ProductErrors
{
    public static Error NotFound(Guid productId) => Error.NotFound(
        "Products.NotFound",
        $"The product with the Id = '{productId}' was not found");

    public static Error HasOrders(Guid productId) => Error.Conflict(
        "Product.HasOrders",
        $"El producto con Id = '{productId}' tiene pedidos asociados y no puede eliminarse.");

    public static Error InvalidQuantity => Error.Validation(
        "Product.InvalidQuantity",
        "La cantidad no puede ser cero.");

    public static Error InventoryNotFound(Guid productId) => Error.NotFound(
        "Product.InventoryNotFound",
        $"El producto con Id = '{productId}' no tiene inventario asociado.");

    public static Error InsufficientStock(int available, int requested) => Error.Conflict(
        "Product.InsufficientStock",
        $"Stock insuficiente. Disponible: {available}, Solicitado: {requested}.");

    public static Error SkuAlreadyExists(string sku) => Error.Conflict(
        "Product.SkuAlreadyExists",
        $"A product with SKU '{sku}' already exists.");
}