using Domain.ValueObjects;
using FluentAssertions;

namespace DomainTests.ValueObjects;

public class SkuTests
{
    [Fact]
    public void Builder_WithValidSku_ShouldCreateInstance()
    {
        var sku = new Sku("ABC-123");

        sku.Should().NotBeNull();
        sku.Value.Should().Be("ABC-123");
    }

    [Fact]
    public void Builder_WithWhitespace_ShouldTrim()
    {
        var sku = new Sku("  SKU-001  ");

        sku.Value.Should().Be("SKU-001");
    }

    [Fact]
    public void Builder_WithNull_ShouldThrowArgumentException()
    {
        var act = () =>
        {
            var sku = new Sku(null!);
        };

        act.Should().Throw<ArgumentException>()
            .WithMessage("SKU es requerido");
    }

    [Fact]
    public void Builder_WithEmptyString_ShouldThrowArgumentException()
    {
        var act = () =>
        {
            var sku = new Sku("");
        };

        act.Should().Throw<ArgumentException>()
            .WithMessage("SKU es requerido");
    }

    [Fact]
    public void Builder_WithWhitespaceOnly_ShouldThrowArgumentException()
    {
        var act = () =>
        {
            var sku = new Sku("   ");
        };

        act.Should().Throw<ArgumentException>()
            .WithMessage("SKU es requerido");
    }

    [Fact]
    public void Builder_WithTooLongSku_ShouldThrowArgumentException()
    {
        var longSku = new string('A', 51);

        var act = () =>
        {
            var sku = new Sku(longSku);
        };

        act.Should().Throw<ArgumentException>()
            .WithMessage("SKU muy largo (máx 50 caracteres)");
    }

    [Fact]
    public void Builder_WithMaxLengthSku_ShouldCreateInstance()
    {
        var maxSku = new string('A', 50);

        var sku = new Sku(maxSku);

        sku.Value.Should().Be(maxSku);
    }

    [Fact]
    public void ImplicitConversion_ToString_ShouldWork()
    {
        var sku = new Sku("TEST-001");

        string value = sku;

        value.Should().Be("TEST-001");
    }
}