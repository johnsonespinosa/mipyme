namespace Domain.ValueObjects;

public class Sku
{
    public string Value { get; private set; } = null!;

    // EF Core requires parameterless constructor for owned entities
    private Sku() { }

    public Sku(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("SKU es requerido");
        }
        Value = value.Trim();
        if (Value.Length > 50) throw new ArgumentException("SKU muy largo (máx 50 caracteres)");
    }

    public static implicit operator string(Sku sku) => sku.Value;
}