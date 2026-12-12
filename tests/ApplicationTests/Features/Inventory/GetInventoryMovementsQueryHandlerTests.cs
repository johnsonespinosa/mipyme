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

public class GetInventoryMovementsQueryHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;

    public GetInventoryMovementsQueryHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var publisher = new Mock<IPublisher>().Object;
        _context = new ApplicationDbContext(options, publisher);
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task Handle_NoFilters_ReturnsAllPaginated()
    {
        // Arrange
        var product = await SeedProductAsync("P1");
        var baseTime = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        for (var i = 1; i <= 5; i++)
        {
            await SeedMovementAsync(product.Id, InventoryMovementType.Entry, 10, $"M{i}", baseTime.AddHours(i));
        }

        var handler = new GetInventoryMovementsQueryHandler(_context);
        var query = new GetInventoryMovementsQuery(null, null, null, null, Page: 2, PageSize: 2);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalItems.Should().Be(5);
        result.Value.TotalPages.Should().Be(3);
        result.Value.Page.Should().Be(2);
        result.Value.PageSize.Should().Be(2);
        result.Value.Items.Should().HaveCount(2);
        result.Value.Items[0].Reason.Should().Be("M3");
        result.Value.Items[1].Reason.Should().Be("M2");
        result.Value.Items.Should().OnlyContain(item => item.ProductName == "P1");
    }

    [Fact]
    public async Task Handle_ProductIdFilter_ReturnsOnlyThatProduct()
    {
        // Arrange
        var product1 = await SeedProductAsync("P1");
        var product2 = await SeedProductAsync("P2");

        await SeedMovementAsync(product1.Id, InventoryMovementType.Entry, 10, "P1-A");
        await SeedMovementAsync(product1.Id, InventoryMovementType.Exit, 5, "P1-B");
        await SeedMovementAsync(product2.Id, InventoryMovementType.Entry, 20, "P2-A");

        var handler = new GetInventoryMovementsQueryHandler(_context);
        var query = new GetInventoryMovementsQuery(product1.Id, null, null, null);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalItems.Should().Be(2);
        result.Value.Items.Should().HaveCount(2);
        result.Value.Items.Should().OnlyContain(item => item.ProductId == product1.Id);
    }

    [Fact]
    public async Task Handle_TypeFilter_ReturnsOnlyThatType()
    {
        // Arrange
        var product = await SeedProductAsync("P1");

        await SeedMovementAsync(product.Id, InventoryMovementType.Entry, 10, "Entry");
        await SeedMovementAsync(product.Id, InventoryMovementType.Exit, 5, "Exit");
        await SeedMovementAsync(product.Id, InventoryMovementType.Adjustment, 2, "Adjustment");

        var handler = new GetInventoryMovementsQueryHandler(_context);
        var query = new GetInventoryMovementsQuery(null, "exit", null, null);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalItems.Should().Be(1);
        result.Value.Items.Single().Type.Should().Be("Exit");
        result.Value.Items.Single().Reason.Should().Be("Exit");
    }

    [Fact]
    public async Task Handle_DateRangeFilter_ReturnsOnlyInRange()
    {
        // Arrange
        var product = await SeedProductAsync("P1");

        await SeedMovementAsync(product.Id, InventoryMovementType.Entry, 10, "Jan",
            new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc));
        await SeedMovementAsync(product.Id, InventoryMovementType.Entry, 10, "Jun",
            new DateTime(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc));
        await SeedMovementAsync(product.Id, InventoryMovementType.Entry, 10, "Dec",
            new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc));

        var handler = new GetInventoryMovementsQueryHandler(_context);
        var query = new GetInventoryMovementsQuery(
            null,
            null,
            new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc));

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalItems.Should().Be(1);
        result.Value.Items.Single().Reason.Should().Be("Jun");

        var invalidRange = new GetInventoryMovementsQuery(
            null,
            null,
            new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc));

        var invalidResult = await handler.Handle(invalidRange, CancellationToken.None);

        invalidResult.IsFailure.Should().BeTrue();
        invalidResult.Error.Should().Be(InventoryErrors.InvalidDateRange);
    }

    [Fact]
    public async Task Handle_InvalidType_ReturnsInvalidMovementType()
    {
        // Arrange
        var handler = new GetInventoryMovementsQueryHandler(_context);
        var invalidQuery = new GetInventoryMovementsQuery(null, "Invalid", null, null);

        // Act
        var result = await handler.Handle(invalidQuery, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(InventoryErrors.InvalidMovementType);

        var numericQuery = new GetInventoryMovementsQuery(null, "1", null, null);
        var numericResult = await handler.Handle(numericQuery, CancellationToken.None);

        numericResult.IsFailure.Should().BeTrue();
        numericResult.Error.Should().Be(InventoryErrors.InvalidMovementType);
    }

    [Fact]
    public async Task Handle_EmptyDatabase_ReturnsEmptyPage()
    {
        // Arrange
        var handler = new GetInventoryMovementsQueryHandler(_context);
        var query = new GetInventoryMovementsQuery(null, null, null, null);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalItems.Should().Be(0);
        result.Value.TotalPages.Should().Be(0);
        result.Value.Items.Should().BeEmpty();
        result.Value.Page.Should().Be(1);
        result.Value.PageSize.Should().Be(20);
    }

    private async Task<Product> SeedProductAsync(string name)
    {
        var category = Category.Create("Test Category", "Test Description");
        var product = Product.Create(
            category.Id,
            name,
            "Description",
            new Money(10m),
            new Sku(Guid.NewGuid().ToString("N")[..12]));

        _context.Categories.Add(category);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return product;
    }

    private async Task<InventoryMovement> SeedMovementAsync(
        Guid productId,
        InventoryMovementType type,
        int quantity,
        string reason,
        DateTime? createdAt = null)
    {
        var movement = InventoryMovement.Create(
            Guid.NewGuid(),
            productId,
            type,
            quantity,
            reason,
            Guid.NewGuid());

        if (createdAt.HasValue)
        {
            typeof(InventoryMovement)
                .GetProperty(nameof(InventoryMovement.CreatedAt))!
                .SetValue(movement, createdAt.Value);
        }

        _context.InventoryMovements.Add(movement);
        await _context.SaveChangesAsync();

        return movement;
    }
}
