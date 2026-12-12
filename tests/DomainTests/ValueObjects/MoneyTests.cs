using Domain.ValueObjects;
using FluentAssertions;

namespace DomainTests.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void Builder_WithPositiveValue_ShouldCreateInstance()
    {
        var money = new Money(100.50m);

        money.Should().NotBeNull();
        money.Value.Should().Be(100.50m);
    }

    [Fact]
    public void Builder_WithZeroValue_ShouldCreateInstance()
    {
        var money = new Money(0m);

        money.Value.Should().Be(0m);
    }

    [Fact]
    public void Builder_WithNegativeValue_ShouldThrowArgumentException()
    {
        var act = () =>
        {
            var money = new Money(-10m);
        };

        act.Should().Throw<ArgumentException>()
            .WithMessage("El monto no puede ser negativo");
    }

    [Fact]
    public void Addition_ShouldReturnNewMoneyWithSum()
    {
        var a = new Money(50m);
        var b = new Money(30m);

        var result = a + b;

        result.Value.Should().Be(80m);
    }

    [Fact]
    public void Subtraction_ShouldReturnNewMoneyWithDifference()
    {
        var a = new Money(100m);
        var b = new Money(30m);

        var result = a - b;

        result.Value.Should().Be(70m);
    }

    [Fact]
    public void ImplicitConversion_ToDecimal_ShouldWork()
    {
        var money = new Money(25.75m);

        decimal value = money;

        value.Should().Be(25.75m);
    }
}