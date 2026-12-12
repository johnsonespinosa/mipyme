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

public class GetProductsQueryHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;

    public GetProductsQueryHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var publisher = new Mock<IPublisher>().Object;
        _context = new ApplicationDbContext(options, publisher);
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task Handle_EmptyDatabase_ReturnsEmptyPage()
    {
        // Arrange
        var handler = new GetProductsQueryHandler(_context);
        var query = new GetProductsQuery(1, 20);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().BeEmpty();
        result.Value.TotalItems.Should().Be(0);
        result.Value.TotalPages.Should().Be(0);
        result.Value.Page.Should().Be(1);
        result.Value.PageSize.Should().Be(20);
    }

    [Fact]
    public async Task Handle_MultipleProducts_ReturnsPagedResult()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var category = Category.Create("Cat", "Desc");
        typeof(Category).GetProperty("Id")!.SetValue(category, categoryId);
        _context.Categories.Add(category);

        for (var i = 1; i <= 25; i++)
        {
            var p = Product.Create(categoryId, $"Product {i}", "Desc", new Money(i * 10m), new Sku($"SKU-{i:D3}"));
            typeof(Product).GetProperty("Id")!.SetValue(p, Guid.NewGuid());
            _context.Products.Add(p);
            _context.Inventories.Add(DomainInventory.Create(p.Id, initialAvailable: i * 10, minimum: 0));
        }

        await _context.SaveChangesAsync();

        var handler = new GetProductsQueryHandler(_context);
        var query = new GetProductsQuery(1, 20);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(20);
        result.Value.TotalItems.Should().Be(25);
        result.Value.TotalPages.Should().Be(2);
        result.Value.Page.Should().Be(1);
        result.Value.PageSize.Should().Be(20);
    }
}
