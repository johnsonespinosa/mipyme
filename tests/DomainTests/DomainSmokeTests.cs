using Domain.Entities;
using Domain.ValueObjects;
using FluentAssertions;

namespace DomainTests;

public class DomainSmokeTests
{
    [Fact]
    public void Category_CanBeInstantiated()
    {
        var category = Category.Create("Test Category");

        category.Should().NotBeNull();
        category.Name.Should().Be("Test Category");
        category.Products.Should().BeEmpty();
    }

    [Fact]
    public void Product_CanBeInstantiated()
    {
        var categoryId = Guid.NewGuid();
        var product = Product.Create(categoryId, "Test Product", "Description", new Money(99.99m), new Sku("SKU-001"));

        product.Should().NotBeNull();
        product.Name.Should().Be("Test Product");
        product.Description.Should().Be("Description");
        product.Price.Value.Should().Be(99.99m);
        product.Sku.Value.Should().Be("SKU-001");
        product.CategoryId.Should().Be(categoryId);
    }

    [Fact]
    public void Money_ValueObject_Works()
    {
        var money = new Money(123.45m);

        money.Should().NotBeNull();
        money.Value.Should().Be(123.45m);
    }

    [Fact]
    public void Sku_ValueObject_Works()
    {
        var sku = new Sku("ABC-123");

        sku.Should().NotBeNull();
        sku.Value.Should().Be("ABC-123");
    }

    [Fact]
    public void DomainAssembly_ShouldBeLoadable()
    {
        var assembly = typeof(Category).Assembly;

        assembly.Should().NotBeNull();
        assembly.FullName.Should().Contain("Domain");
    }
}