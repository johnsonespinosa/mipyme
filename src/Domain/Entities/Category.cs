using SharedKernel;

namespace Domain;

public class Category : Entity
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public List<Product> Products { get; private set; } = [];
}