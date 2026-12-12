using Application.Features.Inventory.Errors;
using Application.Features.Inventory.Queries;
using Domain.Entities;
using Domain.ValueObjects;
using FluentAssertions;
using Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Moq;
using DomainInventory = Domain.Entities.Inventory;

namespace ApplicationTests.Features.Inventory;

public class GetInventoryByProductIdQueryHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;

    public GetInventoryByProductIdQueryHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var publisher = new Mock<IPublisher>().Object;
        _context = new ApplicationDbContext(options, publisher);
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task Handle_ExistingInventory_ReturnsDto()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();

        var category = Category.Create("Cat", "Desc");
        typeof(Category).GetProperty("Id")!.SetValue(category, categoryId);

        var product = Product.Create(categoryId, "Test Product", "Description", new Money(99.99m), new Sku("SKU-001"));
        typeof(Product).GetProperty("Id")!.SetValue(product, productId);

        var inventory = DomainInventory.Create(productId, initialAvailable: 10, minimum: 5);

        _context.Categories.Add(category);
        _context.Products.Add(product);
        _context.Inventories.Add(inventory);
        await _context.SaveChangesAsync();

        var handler = new GetInventoryByProductIdQueryHandler(_context);
        var query = new GetInventoryByProductIdQuery(productId);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.ProductId.Should().Be(productId);
        result.Value.ProductName.Should().Be("Test Product");
        result.Value.Sku.Should().Be("SKU-001");
        result.Value.Available.Should().Be(10);
        result.Value.Reserved.Should().Be(0);
        result.Value.Minimum.Should().Be(5);
        result.Value.IsBelowMinimum.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ExistingInventoryBelowMinimum_ReturnsIsBelowMinimumTrue()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();

        var category = Category.Create("Cat", "Desc");
        typeof(Category).GetProperty("Id")!.SetValue(category, categoryId);

        var product = Product.Create(categoryId, "Low Stock Product", "Description", new Money(99.99m), new Sku("SKU-002"));
        typeof(Product).GetProperty("Id")!.SetValue(product, productId);

        var inventory = DomainInventory.Create(productId, initialAvailable: 2, minimum: 5);

        _context.Categories.Add(category);
        _context.Products.Add(product);
        _context.Inventories.Add(inventory);
        await _context.SaveChangesAsync();

        var handler = new GetInventoryByProductIdQueryHandler(_context);
        var query = new GetInventoryByProductIdQuery(productId);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.IsBelowMinimum.Should().BeTrue();
        result.Value.Available.Should().Be(2);
        result.Value.Minimum.Should().Be(5);
    }

    [Fact]
    public async Task Handle_NonExistingInventory_ReturnsNotFound()
    {
        // Arrange
        var handler = new GetInventoryByProductIdQueryHandler(_context);
        var query = new GetInventoryByProductIdQuery(Guid.NewGuid());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(InventoryErrors.NotFound);
    }

    [Fact]
    public async Task Handle_ProductExistsButNoInventory_ReturnsNotFound()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();

        var category = Category.Create("Cat", "Desc");
        typeof(Category).GetProperty("Id")!.SetValue(category, categoryId);

        var product = Product.Create(categoryId, "Product No Inventory", "Description", new Money(99.99m), new Sku("SKU-003"));
        typeof(Product).GetProperty("Id")!.SetValue(product, productId);

        _context.Categories.Add(category);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var handler = new GetInventoryByProductIdQueryHandler(_context);
        var query = new GetInventoryByProductIdQuery(productId);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(InventoryErrors.NotFound);
    }
}
