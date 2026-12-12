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

public class DeleteProductCommandHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;

    public DeleteProductCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var publisher = new Mock<IPublisher>().Object;
        _context = new ApplicationDbContext(options, publisher);
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task Handle_ExistingWithoutOrders_DeletesAndReturnsSuccess()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = Product.Create(Guid.NewGuid(), "Product", "Desc", new Money(10m), new Sku("SKU-001"));
        typeof(Product).GetProperty("Id")!.SetValue(product, productId);

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var handler = new DeleteProductCommandHandler(_context);
        var command = new DeleteProductCommand(productId);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var deleted = await _context.Products.FindAsync(productId);
        deleted.Should().BeNull();
    }

    [Fact]
    public async Task Handle_NonExistingProduct_ReturnsNotFound()
    {
        // Arrange
        var handler = new DeleteProductCommandHandler(_context);
        var command = new DeleteProductCommand(Guid.NewGuid());

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(ProductErrors.NotFound(Guid.Empty).Code);
    }

    [Fact]
    public async Task Handle_ProductWithOrders_ReturnsHasOrders()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = Product.Create(Guid.NewGuid(), "Product", "Desc", new Money(10m), new Sku("SKU-001"));
        typeof(Product).GetProperty("Id")!.SetValue(product, productId);

        var orderId = Guid.NewGuid();
        var order = new Order("customer-1");
        typeof(Order).GetProperty("Id")!.SetValue(order, orderId);

        var orderItem = new OrderItem(order, product, 1, 10m);
        typeof(OrderItem).GetProperty("Id")!.SetValue(orderItem, Guid.NewGuid());

        _context.Products.Add(product);
        _context.Orders.Add(order);
        _context.OrderItems.Add(orderItem);
        await _context.SaveChangesAsync();

        var handler = new DeleteProductCommandHandler(_context);
        var command = new DeleteProductCommand(productId);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(ProductErrors.HasOrders(Guid.Empty).Code);
        var stillExists = await _context.Products.FindAsync(productId);
        stillExists.Should().NotBeNull();
    }
}
