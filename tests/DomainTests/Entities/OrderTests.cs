using Domain.Entities;
using Domain.Enums;
using Domain.Events;
using Domain.ValueObjects;
using FluentAssertions;

namespace DomainTests.Entities;

public class OrderTests
{
    private readonly Guid _customerId = Guid.NewGuid();
    private readonly Guid _productId = Guid.NewGuid();
    private readonly Guid _categoryId = Guid.NewGuid();

    private Order CreateOrderWithItems(int itemCount = 1, int quantity = 2)
    {
        var order = new Order(_customerId.ToString());

        var product = Product.Create(
            _categoryId,
            "Test Product",
            "Description",
            new Money(100m),
            new Sku("TEST-001"));

        for (var i = 0; i < itemCount; i++)
        {
            order.AddItem(product, quantity);
        }

        return order;
    }

    [Fact]
    public void Create_ValidData_ShouldSucceed()
    {
        var order = new Order(_customerId.ToString());

        order.Should().NotBeNull();
        order.CustomerId.Should().Be(_customerId.ToString());
        order.Status.Should().Be(OrderStatus.Pending);
        order.Date.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        order.Items.Should().BeEmpty();
        order.Total.Should().Be(0);
    }

    [Fact]
    public void Create_WithEmptyCustomerId_ShouldStillCreateOrder()
    {
        var order = new Order("");

        order.CustomerId.Should().Be("");
        order.Status.Should().Be(OrderStatus.Pending);
    }

    [Fact]
    public void ChangeStatus_PendingToPaid_ShouldSucceed()
    {
        var order = CreateOrderWithItems();

        order.ChangeStatus(OrderStatus.Paid);

        order.Status.Should().Be(OrderStatus.Paid);
    }

    [Fact]
    public void ChangeStatus_PendingToCanceled_ShouldSucceed()
    {
        var order = CreateOrderWithItems();

        order.ChangeStatus(OrderStatus.Canceled);

        order.Status.Should().Be(OrderStatus.Canceled);
    }

    [Fact]
    public void ChangeStatus_PaidToDispatched_ShouldSucceed()
    {
        var order = CreateOrderWithItems();
        order.ChangeStatus(OrderStatus.Paid);

        order.ChangeStatus(OrderStatus.Dispatched);

        order.Status.Should().Be(OrderStatus.Dispatched);
    }

    [Fact]
    public void ChangeStatus_PaidToCanceled_ShouldSucceed()
    {
        var order = CreateOrderWithItems();
        order.ChangeStatus(OrderStatus.Paid);

        order.ChangeStatus(OrderStatus.Canceled);

        order.Status.Should().Be(OrderStatus.Canceled);
    }

    [Fact]
    public void ChangeStatus_DispatchedToDelivered_ShouldSucceed()
    {
        var order = CreateOrderWithItems();
        order.ChangeStatus(OrderStatus.Paid);
        order.ChangeStatus(OrderStatus.Dispatched);

        order.ChangeStatus(OrderStatus.Delivered);

        order.Status.Should().Be(OrderStatus.Delivered);
    }

    [Fact]
    public void ChangeStatus_PendingToDelivered_ShouldThrowInvalidOperationException()
    {
        var order = CreateOrderWithItems();

        var act = () => order.ChangeStatus(OrderStatus.Delivered);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Transición de estado no permitida*");
    }

    [Fact]
    public void ChangeStatus_PendingToDispatched_ShouldThrowInvalidOperationException()
    {
        var order = CreateOrderWithItems();

        var act = () => order.ChangeStatus(OrderStatus.Dispatched);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Transición de estado no permitida*");
    }

    [Fact]
    public void ChangeStatus_DeliveredToAny_ShouldThrowInvalidOperationException()
    {
        var order = CreateOrderWithItems();
        order.ChangeStatus(OrderStatus.Paid);
        order.ChangeStatus(OrderStatus.Dispatched);
        order.ChangeStatus(OrderStatus.Delivered);

        var act = () => order.ChangeStatus(OrderStatus.Canceled);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Transición de estado no permitida*");
    }

    [Fact]
    public void ChangeStatus_CanceledToAny_ShouldThrowInvalidOperationException()
    {
        var order = CreateOrderWithItems();
        order.ChangeStatus(OrderStatus.Canceled);

        var act = () => order.ChangeStatus(OrderStatus.Paid);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Transición de estado no permitida*");
    }

    [Fact]
    public void Cancel_ShouldChangeStatusToCanceledAndRaiseDomainEvent()
    {
        var order = CreateOrderWithItems();

        order.Cancel();

        order.Status.Should().Be(OrderStatus.Canceled);
        order.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<OrderCancelledDomainEvent>()
            .Which.OrderId.Should().Be(order.Id);
    }

    [Fact]
    public void Cancel_FromPaidStatus_ShouldSucceedAndRaiseEvent()
    {
        var order = CreateOrderWithItems();
        order.ChangeStatus(OrderStatus.Paid);

        order.Cancel();

        order.Status.Should().Be(OrderStatus.Canceled);
        order.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<OrderCancelledDomainEvent>();
    }

    [Fact]
    public void Cancel_FromDispatchedStatus_ShouldThrowInvalidOperationException()
    {
        var order = CreateOrderWithItems();
        order.ChangeStatus(OrderStatus.Paid);
        order.ChangeStatus(OrderStatus.Dispatched);

        var act = () => order.Cancel();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Transición de estado no permitida*");
    }

    [Fact]
    public void AddItem_WhenOrderNotPending_ShouldThrowInvalidOperationException()
    {
        var order = CreateOrderWithItems();
        order.ChangeStatus(OrderStatus.Paid);

        var product = Product.Create(
            _categoryId,
            "Another Product",
            "Description",
            new Money(50m),
            new Sku("ANOTHER-001"));

        var act = () => order.AddItem(product, 1);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*No se pueden agregar items*");
    }

    [Fact]
    public void CanBeModified_WhenPending_ShouldReturnTrue()
    {
        var order = CreateOrderWithItems();

        order.CanBeModified().Should().BeTrue();
    }

    [Fact]
    public void CanBeModified_WhenNotPending_ShouldReturnFalse()
    {
        var order = CreateOrderWithItems();
        order.ChangeStatus(OrderStatus.Paid);

        order.CanBeModified().Should().BeFalse();
    }

    [Fact]
    public void Total_ShouldCalculateSumOfItems()
    {
        var order = new Order(_customerId.ToString());
        
        var product1 = Product.Create(_categoryId, "Product 1", "Desc", new Money(100m), new Sku("P1"));
        var product2 = Product.Create(_categoryId, "Product 2", "Desc", new Money(200m), new Sku("P2"));
        
        order.AddItem(product1, 2); // 200
        order.AddItem(product2, 3); // 600

        order.Total.Should().Be(800m);
    }

    [Fact]
    public void OrderCancelledDomainEvent_ShouldContainCorrectData()
    {
        var order = CreateOrderWithItems(2, 3);

        order.Cancel();

        var domainEvent = order.DomainEvents.OfType<OrderCancelledDomainEvent>().Single();
        
        domainEvent.OrderId.Should().Be(order.Id);
        domainEvent.Items.Should().HaveCount(2);
        domainEvent.Items[0].Quantity.Should().Be(3);
        domainEvent.Items[0].ProductId.Should().Be(order.Items.First().ProductId);
        domainEvent.Items.Should().BeEquivalentTo(order.Items, options => options
            .ComparingByMembers<OrderItem>()
            .ExcludingMissingMembers());
    }
}