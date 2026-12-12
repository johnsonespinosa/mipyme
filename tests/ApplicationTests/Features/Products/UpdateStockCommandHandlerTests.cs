using Application.Features.Products.Commands;
using Application.Features.Products.Errors;
using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;
using FluentAssertions;
using Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Moq;
using DomainInventory = Domain.Entities.Inventory;

namespace ApplicationTests.Features.Products;

public class UpdateStockCommandHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;

    public UpdateStockCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var publisher = new Mock<IPublisher>().Object;
        _context = new ApplicationDbContext(options, publisher);
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task Handle_PositiveQuantity_CreatesEntryAndMovement()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();

        var product = Product.Create(categoryId, "Test Product", "Desc", new Money(10m), new Sku("SKU-001"));
        typeof(Product).GetProperty("Id")!.SetValue(product, productId);

        var inventory = DomainInventory.Create(productId, initialAvailable: 5, minimum: 0);

        _context.Products.Add(product);
        _context.Inventories.Add(inventory);
        await _context.SaveChangesAsync();

        _context.ChangeTracker.Clear();

        var handler = new UpdateStockCommandHandler(_context);
        var command = new UpdateStockCommand(productId, 10);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();

        var updatedInventory = await _context.Inventories
            .FirstOrDefaultAsync(i => i.ProductId == productId);
        updatedInventory!.Available.Should().Be(15);

        var movement = await _context.InventoryMovements
            .FirstOrDefaultAsync(m => m.ProductId == productId);
        movement.Should().NotBeNull();
        movement!.Type.Should().Be(InventoryMovementType.Entry);
        movement.Quantity.Should().Be(10);
    }

    [Fact]
    public async Task Handle_NegativeQuantity_CreatesExitAndMovement()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();

        var product = Product.Create(categoryId, "Test Product", "Desc", new Money(10m), new Sku("SKU-001"));
        typeof(Product).GetProperty("Id")!.SetValue(product, productId);

        var inventory = DomainInventory.Create(productId, initialAvailable: 20, minimum: 0);

        _context.Products.Add(product);
        _context.Inventories.Add(inventory);
        await _context.SaveChangesAsync();

        _context.ChangeTracker.Clear();

        var handler = new UpdateStockCommandHandler(_context);
        var command = new UpdateStockCommand(productId, -5);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();

        var updatedInventory = await _context.Inventories
            .FirstOrDefaultAsync(i => i.ProductId == productId);
        updatedInventory!.Available.Should().Be(15);

        var movement = await _context.InventoryMovements
            .FirstOrDefaultAsync(m => m.ProductId == productId);
        movement.Should().NotBeNull();
        movement!.Type.Should().Be(InventoryMovementType.Exit);
        movement.Quantity.Should().Be(5);
    }

    [Fact]
    public async Task Handle_NegativeQuantityExceedingStock_ReturnsInsufficient()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();

        var product = Product.Create(categoryId, "Test Product", "Desc", new Money(10m), new Sku("SKU-001"));
        typeof(Product).GetProperty("Id")!.SetValue(product, productId);

        var inventory = DomainInventory.Create(productId, initialAvailable: 3, minimum: 0);

        _context.Products.Add(product);
        _context.Inventories.Add(inventory);
        await _context.SaveChangesAsync();

        var handler = new UpdateStockCommandHandler(_context);
        var command = new UpdateStockCommand(productId, -10);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(ProductErrors.InsufficientStock(3, 10).Code);

        var inventoryAfter = await _context.Inventories
            .FirstOrDefaultAsync(i => i.ProductId == productId);
        inventoryAfter!.Available.Should().Be(3);

        var movements = await _context.InventoryMovements
            .Where(m => m.ProductId == productId)
            .ToListAsync();
        movements.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ZeroQuantity_ReturnsInvalidQuantity()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();

        var product = Product.Create(categoryId, "Test Product", "Desc", new Money(10m), new Sku("SKU-001"));
        typeof(Product).GetProperty("Id")!.SetValue(product, productId);

        var inventory = DomainInventory.Create(productId, initialAvailable: 5, minimum: 0);

        _context.Products.Add(product);
        _context.Inventories.Add(inventory);
        await _context.SaveChangesAsync();

        var handler = new UpdateStockCommandHandler(_context);
        var command = new UpdateStockCommand(productId, 0);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(ProductErrors.InvalidQuantity.Code);
    }

    [Fact]
    public async Task Handle_ProductNotFound_ReturnsNotFound()
    {
        // Arrange
        var handler = new UpdateStockCommandHandler(_context);
        var command = new UpdateStockCommand(Guid.NewGuid(), 10);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(ProductErrors.NotFound(Guid.Empty).Code);
    }

    [Fact]
    public async Task Handle_InventoryNotFound_ReturnsInventoryNotFound()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();

        var product = Product.Create(categoryId, "Test Product", "Desc", new Money(10m), new Sku("SKU-001"));
        typeof(Product).GetProperty("Id")!.SetValue(product, productId);

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var handler = new UpdateStockCommandHandler(_context);
        var command = new UpdateStockCommand(productId, 10);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(ProductErrors.InventoryNotFound(productId).Code);
    }
}
