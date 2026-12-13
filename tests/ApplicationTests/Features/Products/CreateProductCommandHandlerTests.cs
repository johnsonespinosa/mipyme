using Application.Features.Products.Commands;
using Application.Features.Products.Errors;
using Domain.Entities;
using Domain.Events;
using Domain.ValueObjects;
using FluentAssertions;
using Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace ApplicationTests.Features.Products;

public class CreateProductCommandHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;

    public CreateProductCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var publisher = new Mock<IPublisher>().Object;
        _context = new ApplicationDbContext(options, publisher);
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task Handle_ValidProduct_CreatesProductAndInventory()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var category = Category.Create("Cat", "Desc");
        typeof(Category).GetProperty("Id")!.SetValue(category, categoryId);
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var handler = new CreateProductCommandHandler(_context);
        var command = new CreateProductCommand(
            categoryId,
            "Test Product",
            "Description",
            99.99m,
            "SKU-001");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();

        var product = await _context.Products.FirstOrDefaultAsync();
        product.Should().NotBeNull();
        product!.Name.Should().Be("Test Product");

        var inventory = await _context.Inventories.FirstOrDefaultAsync();
        inventory.Should().NotBeNull();
        inventory!.ProductId.Should().Be(product.Id);
        inventory.Available.Should().Be(0);
    }

    [Fact]
    public async Task Handle_MissingCategory_ReturnsNotFound_NoProductCreated()
    {
        // Arrange — DB sin categorías
        var handler = new CreateProductCommandHandler(_context);
        var command = new CreateProductCommand(
            Guid.NewGuid(),
            "Orphan Product",
            "Desc",
            99.99m,
            "ORPHAN-001");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert — doble verificación
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Categories.NotFound");

        // DEFENSA: verificar que no se creó producto ni inventory
        (await _context.Products.CountAsync()).Should().Be(0);
        (await _context.Inventories.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Handle_DuplicateSku_ReturnsConflict_NoProductOrInventoryCreated()
    {
        // Arrange — producto existente con SKU
        var categoryId = Guid.NewGuid();
        var category = Category.Create("Cat", "Desc");
        typeof(Category).GetProperty("Id")!.SetValue(category, categoryId);
        _context.Categories.Add(category);

        var existingProduct = Product.Create(categoryId, "Existing", "Desc", new Money(10m), new Sku("DUP-SKU"));
        existingProduct.Raise(new ProductCreatedDomainEvent(existingProduct.Id));
        _context.Products.Add(existingProduct);

        var existingInventory = Domain.Entities.Inventory.Create(existingProduct.Id, 0, 0);
        _context.Inventories.Add(existingInventory);

        await _context.SaveChangesAsync();

        var productCountBefore = await _context.Products.CountAsync();
        var inventoryCountBefore = await _context.Inventories.CountAsync();

        var handler = new CreateProductCommandHandler(_context);
        var command = new CreateProductCommand(
            categoryId,
            "Duplicate Product",
            "Desc",
            20m,
            "DUP-SKU"); // mismo SKU

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Product.SkuAlreadyExists");
        result.Error.Description.Should().Be("A product with SKU 'DUP-SKU' already exists.");

        // Paridad antes/después — no se creó nada nuevo
        (await _context.Products.CountAsync()).Should().Be(productCountBefore);
        (await _context.Inventories.CountAsync()).Should().Be(inventoryCountBefore);
    }
}