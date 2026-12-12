using Application.Features.Inventory.Errors;
using Application.Features.Inventory.Queries;
using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;
using FluentAssertions;
using Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace ApplicationTests.Features.Inventory;

public class GetInventoryMovementByIdQueryHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;

    public GetInventoryMovementByIdQueryHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var publisher = new Mock<IPublisher>().Object;
        _context = new ApplicationDbContext(options, publisher);
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task Handle_ExistingMovement_ReturnsDto()
    {
        // Arrange
        var category = Category.Create("Test Category", "Test Description");
        var product = Product.Create(
            category.Id,
            "P1",
            "Description",
            new Money(10m),
            new Sku(Guid.NewGuid().ToString("N")[..12]));

        _context.Categories.Add(category);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var userId = Guid.NewGuid();
        var createdAt = new DateTime(2026, 3, 10, 12, 0, 0, DateTimeKind.Utc);
        var movement = InventoryMovement.Create(
            Guid.NewGuid(),
            product.Id,
            InventoryMovementType.Exit,
            7,
            "Venta",
            userId);

        typeof(InventoryMovement)
            .GetProperty(nameof(InventoryMovement.CreatedAt))!
            .SetValue(movement, createdAt);

        _context.InventoryMovements.Add(movement);
        await _context.SaveChangesAsync();

        var handler = new GetInventoryMovementByIdQueryHandler(_context);
        var query = new GetInventoryMovementByIdQuery(movement.Id);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Id.Should().Be(movement.Id);
        result.Value.ProductId.Should().Be(product.Id);
        result.Value.ProductName.Should().Be("P1");
        result.Value.Type.Should().Be("Exit");
        result.Value.Quantity.Should().Be(7);
        result.Value.Reason.Should().Be("Venta");
        result.Value.UserId.Should().Be(userId);
        result.Value.CreatedAt.Should().Be(createdAt);
    }

    [Fact]
    public async Task Handle_NonExistingMovement_ReturnsNotFound()
    {
        // Arrange
        var handler = new GetInventoryMovementByIdQueryHandler(_context);
        var query = new GetInventoryMovementByIdQuery(Guid.NewGuid());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(InventoryErrors.MovementNotFound);
    }
}
