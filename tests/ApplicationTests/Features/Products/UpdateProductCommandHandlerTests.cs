using Application.Features.Products.Commands;
using Application.Features.Products.Errors;
using Domain.Entities;
using Domain.ValueObjects;
using FluentAssertions;
using Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace ApplicationTests.Features.Products;

public class UpdateProductCommandHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;

    public UpdateProductCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var publisher = new Mock<IPublisher>().Object;
        _context = new ApplicationDbContext(options, publisher);
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task Handle_ExistingProduct_UpdatesAndReturnsDto()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var category = Category.Create("Cat", "Desc");
        typeof(Category).GetProperty("Id")!.SetValue(category, categoryId);

        var product = Product.Create(categoryId, "Original", "Desc", new Money(10m), new Sku("SKU-001"));
        typeof(Product).GetProperty("Id")!.SetValue(product, productId);

        _context.Categories.Add(category);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var handler = new UpdateProductCommandHandler(_context);
        var command = new UpdateProductCommand(productId, categoryId, "Updated Name", "Updated Desc", 25.50m);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Name.Should().Be("Updated Name");
        result.Value.Description.Should().Be("Updated Desc");
        result.Value.Price.Should().Be(25.50m);
        result.Value.Id.Should().Be(productId);
    }

    [Fact]
    public async Task Handle_NonExistingProduct_ReturnsNotFound()
    {
        // Arrange
        var handler = new UpdateProductCommandHandler(_context);
        var command = new UpdateProductCommand(Guid.NewGuid(), Guid.NewGuid(), "Name", "Desc", 10m);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(ProductErrors.NotFound(Guid.Empty).Code);
    }

    [Fact]
    public async Task Handle_NonExistingCategory_ReturnsNotFound()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var product = Product.Create(categoryId, "Original", "Desc", new Money(10m), new Sku("SKU-001"));
        typeof(Product).GetProperty("Id")!.SetValue(product, productId);

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var handler = new UpdateProductCommandHandler(_context);
        var command = new UpdateProductCommand(productId, categoryId, "Name", "Desc", 10m);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Categories.NotFound");
    }
}
