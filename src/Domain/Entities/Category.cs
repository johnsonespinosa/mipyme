using SharedKernel;

namespace Domain.Entities;

public class Category : Entity
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public List<Product> Products { get; private set; } = [];

    private Category() { }

    private Category(string name, string? description)
    {
        Name = name;
        Description = description;
    }

    public static Category Create(string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("El nombre de la categoría es requerido");
        }

        return new Category(name.Trim(), description?.Trim());
    }

    public void Update(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("El nombre de la categoría es requerido");
        }

        Name = name.Trim();
        Description = description?.Trim();
    }
}