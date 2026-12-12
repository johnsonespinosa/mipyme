using Application.Features.Products.Errors;
using Application.Features.Products.Queries;
using Domain.Entities;
using Domain.ValueObjects;
using FluentAssertions;
using Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Moq;
using DomainInventory = Domain.Entities.Inventory;

namespace ApplicationTests.Features.Products;

public class GetProductByIdQueryHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;

    public GetProductByIdQueryHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var publisher = new Mock<IPublisher>().Object;
        _context = new ApplicationDbContext(options, publisher);
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task Handle_ExistingProduct_ReturnsDto()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var category = Category.Create("Cat", "Desc");
        typeof(Category).GetProperty("Id")!.SetValue(category, categoryId);

        var product = Product.Create(categoryId, "Test Product", "Description", new Money(99.99m), new Sku("SKU-001"));
        typeof(Product).GetProperty("Id")!.SetValue(product, productId);
        var inventory = DomainInventory.Create(productId, initialAvailable: 10, minimum: 0);

        _context.Categories.Add(category);
        _context.Products.Add(product);
        _context.Inventories.Add(inventory);
        await _context.SaveChangesAsync();

        var handler = new GetProductByIdQueryHandler(_context);
        var query = new GetProductByIdQuery(productId);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Id.Should().Be(productId);
        result.Value.Name.Should().Be("Test Product");
        result.Value.Price.Should().Be(99.99m);
    }

    [Fact]
    public async Task Handle_NonExistingProduct_ReturnsNotFound()
    {
        // Arrange
        var handler = new GetProductByIdQueryHandler(_context);
        var query = new GetProductByIdQuery(Guid.NewGuid());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(ProductErrors.NotFound(Guid.Empty).Code);
    }
}
