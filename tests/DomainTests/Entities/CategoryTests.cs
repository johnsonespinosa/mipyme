using Domain.Entities;
using FluentAssertions;

namespace DomainTests.Entities;

public class CategoryTests
{
    [Fact]
    public void Create_WithValidName_ShouldCreateCategory()
    {
        var category = Category.Create("Electrónicos", "Productos electrónicos");

        category.Should().NotBeNull();
        category.Name.Should().Be("Electrónicos");
        category.Description.Should().Be("Productos electrónicos");
        category.Id.Should().NotBeEmpty();
        category.Products.Should().BeEmpty();
    }

    [Fact]
    public void Create_WithValidNameOnly_ShouldCreateCategoryWithoutDescription()
    {
        var category = Category.Create("Ropa");

        category.Should().NotBeNull();
        category.Name.Should().Be("Ropa");
        category.Description.Should().BeNull();
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowArgumentException()
    {
        Action act = () => Category.Create("");

        act.Should().Throw<ArgumentException>()
            .WithMessage("El nombre de la categoría es requerido");
    }

    [Fact]
    public void Create_WithWhitespaceName_ShouldThrowArgumentException()
    {
        Action act = () => Category.Create("   ");

        act.Should().Throw<ArgumentException>()
            .WithMessage("El nombre de la categoría es requerido");
    }

    [Fact]
    public void Create_WithNullName_ShouldThrowArgumentException()
    {
        Action act = () => Category.Create(null!);

        act.Should().Throw<ArgumentException>()
            .WithMessage("El nombre de la categoría es requerido");
    }

    [Fact]
    public void Create_ShouldTrimNameAndDescription()
    {
        var category = Category.Create("  Hogar  ", "  Artículos para el hogar  ");

        category.Name.Should().Be("Hogar");
        category.Description.Should().Be("Artículos para el hogar");
    }
}