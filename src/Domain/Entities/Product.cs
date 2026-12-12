using Domain.ValueObjects;
using SharedKernel;

namespace Domain.Entities;

public class Product : Entity
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public Money Price { get; private set; } = null!;
    public Sku Sku { get; private set; } = null!;
    public Guid CategoryId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public Category? Category { get; private set; }
    public Inventory? Inventory { get; private set; }

    private Product() { }

    private Product(Guid categoryId, string name, string description, Money price, Sku sku)
    {
        CategoryId = categoryId;
        Name = name;
        Description = description;
        Price = price;
        Sku = sku;
        CreatedAt = DateTime.UtcNow;
    }

    public static Product Create(
        Guid categoryId,
        string name,
        string description,
        Money price,
        Sku sku)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("El nombre del producto es requerido");
        }

        if (price.Value <= 0)
        {
            throw new ArgumentException("El precio debe ser mayor a cero");
        }

        return new Product(categoryId, name.Trim(), description?.Trim() ?? string.Empty, price, sku);
    }

    /// <summary>
    /// Actualiza los datos editables del producto.
    /// </summary>
    /// <param name="name">Nombre del producto (requerido).</param>
    /// <param name="description">Descripción del producto.</param>
    /// <param name="price">Precio del producto (debe ser mayor a cero).</param>
    /// <remarks>
    /// NOTA: el SKU es inmutable después de la creación. Si un SKU debe cambiar,
    /// crear un producto nuevo y migrar los pedidos históricos.
    /// </remarks>
    public void Update(string name, string description, Money price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("El nombre del producto es requerido");
        }

        if (price.Value <= 0)
        {
            throw new ArgumentException("El precio debe ser mayor a cero");
        }

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Price = price;
        UpdatedAt = DateTime.UtcNow;
    }
}