using Application.Features.Products.Commands;
using Domain.Entities;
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
}
