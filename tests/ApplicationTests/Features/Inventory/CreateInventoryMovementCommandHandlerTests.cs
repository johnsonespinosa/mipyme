using Application.Common.Authentication;
using Application.Features.Inventory.Commands;
using Application.Features.Inventory.Errors;
using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;
using FluentAssertions;
using Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Moq;
using DomainInventory = Domain.Entities.Inventory;

namespace ApplicationTests.Features.Inventory;

public class CreateInventoryMovementCommandHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly Mock<IUserContext> _userContext = new();
    private readonly Guid _userId = Guid.NewGuid();

    public CreateInventoryMovementCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var publisher = new Mock<IPublisher>().Object;
        _context = new ApplicationDbContext(options, publisher);

        _userContext.SetupGet(context => context.UserId).Returns(_userId);
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task Handle_Entry_IncreasesAvailableAndCreatesMovement()
    {
        // Arrange
        var productId = await SeedProductAndInventoryAsync(initialAvailable: 5);
        var handler = CreateHandler();
        var command = new CreateInventoryMovementCommand(productId, "entry", 10, "Compra a proveedor");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.ProductId.Should().Be(productId);
        result.Value.Type.Should().Be("Entry");
        result.Value.Quantity.Should().Be(10);
        result.Value.AvailableAfter.Should().Be(15);

        var inventory = await _context.Inventories.SingleAsync(i => i.ProductId == productId);
        inventory.Available.Should().Be(15);

        var movement = await _context.InventoryMovements.SingleAsync(m => m.ProductId == productId);
        movement.Type.Should().Be(InventoryMovementType.Entry);
        movement.Quantity.Should().Be(10);
        movement.Reason.Should().Be("Compra a proveedor");
        movement.UserId.Should().Be(_userId);
    }

    [Fact]
    public async Task Handle_Exit_DecreasesAvailableAndCreatesMovement()
    {
        // Arrange
        var productId = await SeedProductAndInventoryAsync(initialAvailable: 20);
        var handler = CreateHandler();
        var command = new CreateInventoryMovementCommand(productId, "Exit", 5, "Venta");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Type.Should().Be("Exit");
        result.Value.Quantity.Should().Be(5);
        result.Value.AvailableAfter.Should().Be(15);

        var inventory = await _context.Inventories.SingleAsync(i => i.ProductId == productId);
        inventory.Available.Should().Be(15);

        var movement = await _context.InventoryMovements.SingleAsync(m => m.ProductId == productId);
        movement.Type.Should().Be(InventoryMovementType.Exit);
        movement.Quantity.Should().Be(5);
    }

    [Fact]
    public async Task Handle_AdjustmentPositive_IncreasesAvailableAndCreatesSignedMovement()
    {
        // Arrange
        var productId = await SeedProductAndInventoryAsync(initialAvailable: 10);
        var handler = CreateHandler();
        var command = new CreateInventoryMovementCommand(productId, "Adjustment", 4, "Conteo físico");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Type.Should().Be("Adjustment");
        result.Value.Quantity.Should().Be(4);
        result.Value.AvailableAfter.Should().Be(14);

        var movement = await _context.InventoryMovements.SingleAsync(m => m.ProductId == productId);
        movement.Type.Should().Be(InventoryMovementType.Adjustment);
        movement.Quantity.Should().Be(4);
    }

    [Fact]
    public async Task Handle_AdjustmentNegative_DecreasesAvailableAndKeepsMovementSigned()
    {
        // Arrange
        var productId = await SeedProductAndInventoryAsync(initialAvailable: 10);
        var handler = CreateHandler();
        var command = new CreateInventoryMovementCommand(productId, "adjustment", -3, "Merma");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Type.Should().Be("Adjustment");
        result.Value.Quantity.Should().Be(-3);
        result.Value.AvailableAfter.Should().Be(7);

        var inventory = await _context.Inventories.SingleAsync(i => i.ProductId == productId);
        inventory.Available.Should().Be(7);

        var movement = await _context.InventoryMovements.SingleAsync(m => m.ProductId == productId);
        movement.Type.Should().Be(InventoryMovementType.Adjustment);
        movement.Quantity.Should().Be(-3);
    }

    [Fact]
    public async Task Handle_ExitExceedingStock_ReturnsInsufficientStock()
    {
        // Arrange
        var productId = await SeedProductAndInventoryAsync(initialAvailable: 5);
        var handler = CreateHandler();
        var command = new CreateInventoryMovementCommand(productId, "Exit", 10, "Venta");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(InventoryErrors.InsufficientStock);

        var inventory = await _context.Inventories.SingleAsync(i => i.ProductId == productId);
        inventory.Available.Should().Be(5);

        var movements = await _context.InventoryMovements
            .Where(m => m.ProductId == productId)
            .ToListAsync();
        movements.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_AdjustmentResultingInNegativeStock_ReturnsInsufficientStock()
    {
        // Arrange
        var productId = await SeedProductAndInventoryAsync(initialAvailable: 5);
        var handler = CreateHandler();
        var command = new CreateInventoryMovementCommand(productId, "Adjustment", -8, "Merma");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(InventoryErrors.InsufficientStock);

        var inventory = await _context.Inventories.SingleAsync(i => i.ProductId == productId);
        inventory.Available.Should().Be(5);

        var movements = await _context.InventoryMovements
            .Where(m => m.ProductId == productId)
            .ToListAsync();
        movements.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ProductNotFound_ReturnsProductNotFound()
    {
        // Arrange
        var handler = CreateHandler();
        var command = new CreateInventoryMovementCommand(Guid.NewGuid(), "Entry", 10, "Compra");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(InventoryErrors.ProductNotFound);
    }

    [Fact]
    public async Task Handle_InventoryNotFound_ReturnsInventoryNotFound()
    {
        // Arrange
        var productId = await SeedProductAsync();
        var handler = CreateHandler();
        var command = new CreateInventoryMovementCommand(productId, "Entry", 10, "Compra");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(InventoryErrors.NotFound);
    }

    [Fact]
    public async Task Handle_InvalidMovementType_ReturnsInvalidMovementType()
    {
        // Arrange
        var productId = await SeedProductAndInventoryAsync(initialAvailable: 10);
        var handler = CreateHandler();
        var command = new CreateInventoryMovementCommand(productId, "Transfer", 3, "Traslado");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(InventoryErrors.InvalidMovementType);

        var inventory = await _context.Inventories.SingleAsync(i => i.ProductId == productId);
        inventory.Available.Should().Be(10);
    }

    [Fact]
    public async Task Handle_ExitWithNegativeQuantity_ReturnsInvalidQuantity()
    {
        // Arrange
        var productId = await SeedProductAndInventoryAsync(initialAvailable: 10);
        var handler = CreateHandler();
        var command = new CreateInventoryMovementCommand(productId, "Exit", -5, "Venta");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(InventoryErrors.InvalidQuantity);

        var inventory = await _context.Inventories.SingleAsync(i => i.ProductId == productId);
        inventory.Available.Should().Be(10);

        var movements = await _context.InventoryMovements
            .Where(m => m.ProductId == productId)
            .ToListAsync();
        movements.Should().BeEmpty();
    }

    private CreateInventoryMovementCommandHandler CreateHandler() => new(_context, _userContext.Object);

    private async Task<Guid> SeedProductAsync()
    {
        var productId = Guid.NewGuid();
        var product = Product.Create(
            Guid.NewGuid(),
            "Test Product",
            "Description",
            new Money(10m),
            new Sku($"SKU-{productId:N}"));
        typeof(Product).GetProperty("Id")!.SetValue(product, productId);

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return productId;
    }

    private async Task<Guid> SeedProductAndInventoryAsync(int initialAvailable)
    {
        var productId = await SeedProductAsync();
        var inventory = DomainInventory.Create(productId, initialAvailable, minimum: 0);

        _context.Inventories.Add(inventory);
        await _context.SaveChangesAsync();

        return productId;
    }
}
