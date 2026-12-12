using SharedKernel;

namespace Domain.Entities;

public class OrderItem : Entity
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal Total => Quantity * UnitPrice;

    private OrderItem() { }

    public OrderItem(Order order, Product product, int quantity, decimal unitPrice)
    {
        OrderId = order.Id;
        ProductId = product.Id;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }
}