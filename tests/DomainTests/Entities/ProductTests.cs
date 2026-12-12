using Domain.Entities;
using Domain.ValueObjects;
using FluentAssertions;

namespace DomainTests.Entities;

public class ProductTests
{
    private readonly Guid _categoryId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidData_ShouldCreateProduct()
    {
        var product = Product.Create(
            _categoryId,
            "Laptop",
            "Laptop gaming",
            new Money(1500.00m),
            new Sku("LAP-001"));

        product.Should().NotBeNull();
        product.Name.Should().Be("Laptop");
        product.Description.Should().Be("Laptop gaming");
        product.Price.Value.Should().Be(1500.00m);
        product.Sku.Value.Should().Be("LAP-001");
        product.CategoryId.Should().Be(_categoryId);
        product.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        product.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public void Create_WithValidData_ShouldHaveNoInventoryInitially()
    {
        var product = Product.Create(
            _categoryId,
            "Mouse",
            "Mouse inalámbrico",
            new Money(25.00m),
            new Sku("MOU-001"));

        product.Should().NotBeNull();
        product.Inventory.Should().BeNull();
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowArgumentException()
    {
        Action act = () => Product.Create(
            _categoryId,
            "",
            "Descripción",
            new Money(100m),
            new Sku("TEST-001"));

        act.Should().Throw<ArgumentException>()
            .WithMessage("El nombre del producto es requerido");
    }

    [Fact]
    public void Create_WithWhitespaceName_ShouldThrowArgumentException()
    {
        Action act = () => Product.Create(
            _categoryId,
            "   ",
            "Descripción",
            new Money(100m),
            new Sku("TEST-001"));

        act.Should().Throw<ArgumentException>()
            .WithMessage("El nombre del producto es requerido");
    }

    [Fact]
    public void Create_WithNullName_ShouldThrowArgumentException()
    {
        Action act = () => Product.Create(
            _categoryId,
            null!,
            "Descripción",
            new Money(100m),
            new Sku("TEST-001"));

        act.Should().Throw<ArgumentException>()
            .WithMessage("El nombre del producto es requerido");
    }

    [Fact]
    public void Create_WithNegativePrice_ShouldThrowArgumentException()
    {
        Action act = () => Product.Create(
            _categoryId,
            "Producto",
            "Descripción",
            new Money(-10m),
            new Sku("TEST-001"));

        act.Should().Throw<ArgumentException>()
            .WithMessage("El monto no puede ser negativo");
    }

    [Fact]
    public void Create_WithZeroPrice_ShouldThrowArgumentException()
    {
        Action act = () => Product.Create(
            _categoryId,
            "Producto",
            "Descripción",
            new Money(0m),
            new Sku("TEST-001"));

        act.Should().Throw<ArgumentException>()
            .WithMessage("El precio debe ser mayor a cero");
    }

    [Fact]
    public void Update_WithValidData_ShouldUpdateProperties()
    {
        var product = Product.Create(
            _categoryId,
            "Producto Original",
            "Descripción original",
            new Money(100m),
            new Sku("ORI-001"));

        product.Update(
            "Producto Actualizado",
            "Descripción actualizada",
            new Money(150m));

        product.Name.Should().Be("Producto Actualizado");
        product.Description.Should().Be("Descripción actualizada");
        product.Price.Value.Should().Be(150m);
        product.Sku.Value.Should().Be("ORI-001");
        product.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void Update_WithEmptyName_ShouldThrowArgumentException()
    {
        var product = Product.Create(
            _categoryId,
            "Producto",
            "Descripción",
            new Money(100m),
            new Sku("TEST-001"));

        var act = () => product.Update(
            "",
            "Descripción",
            new Money(150m));

        act.Should().Throw<ArgumentException>()
            .WithMessage("El nombre del producto es requerido");
    }

    [Fact]
    public void Update_WithNegativePrice_ShouldThrowArgumentException()
    {
        var product = Product.Create(
            _categoryId,
            "Producto",
            "Descripción",
            new Money(100m),
            new Sku("TEST-001"));

        var act = () => product.Update(
            "Producto",
            "Descripción",
            new Money(-50m));

        act.Should().Throw<ArgumentException>()
            .WithMessage("El monto no puede ser negativo");
    }

    [Fact]
    public void Update_WithZeroPrice_ShouldThrowArgumentException()
    {
        var product = Product.Create(
            _categoryId,
            "Producto",
            "Descripción",
            new Money(100m),
            new Sku("TEST-001"));

        var act = () => product.Update(
            "Producto",
            "Descripción",
            new Money(0m));

        act.Should().Throw<ArgumentException>()
            .WithMessage("El precio debe ser mayor a cero");
    }

    [Fact]
    public void Update_ShouldTrimNameAndDescription()
    {
        var product = Product.Create(
            _categoryId,
            "Producto",
            "Descripción",
            new Money(100m),
            new Sku("TEST-001"));

        product.Update(
            "  Nuevo Nombre  ",
            "  Nueva Descripción  ",
            new Money(150m));

        product.Name.Should().Be("Nuevo Nombre");
        product.Description.Should().Be("Nueva Descripción");
    }
}
