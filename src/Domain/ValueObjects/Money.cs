namespace Domain.ValueObjects;

public class Money
{
    public decimal Value { get; private set; }

    // EF Core requires parameterless constructor for owned entities
    private Money() { }

    public Money(decimal value)
    {
        if (value < 0) throw new ArgumentException("El monto no puede ser negativo");
        Value = value;
    }

    public static Money operator +(Money a, Money b) => new(a.Value + b.Value);
    public static Money operator -(Money a, Money b) => new(a.Value - b.Value);
    public static implicit operator decimal(Money d) => d.Value;
}