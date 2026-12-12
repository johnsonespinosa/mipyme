using Domain.Enums;
using Domain.Events;
using SharedKernel;

namespace Domain.Entities;

public class Order(string customerId) : Entity
{
    public Guid Id { get; private set; }
    public string CustomerId { get; private set; } = customerId;
    public DateTime Date { get; private set; } = DateTime.UtcNow;
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public List<OrderItem> Items { get; private set; } = [];
    public decimal Total => Items.Sum(orderItem => orderItem.Total);

    public void AddItem(Product product, int quantity)
    {
        if (!CanBeModified())
        {
            throw new InvalidOperationException("No se pueden agregar items a un pedido que no está en estado Pendiente");
        }

        var item = new OrderItem(this, product, quantity, product.Price.Value);
        Items.Add(item);
    }

    public void ChangeStatus(OrderStatus newStatus)
    {
        var transitionValid = (Status, nuevoEstado: newStatus) switch
        {
            (OrderStatus.Pending, OrderStatus.Paid) => true,
            (OrderStatus.Pending, OrderStatus.Canceled) => true,
            (OrderStatus.Paid, OrderStatus.Dispatched) => true,
            (OrderStatus.Paid, OrderStatus.Canceled) => true,
            (OrderStatus.Dispatched, OrderStatus.Delivered) => true,
            _ => false
        };

        if (!transitionValid)
        {
            throw new InvalidOperationException(
                $"Transición de estado no permitida: de '{Status}' a '{newStatus}'. " +
                $"Transiciones válidas: Pendiente → Pagado/Cancelado; Pagado → Enviado/Cancelado; Enviado → Entregado");
        }

        Status = newStatus;
    }

    public void Cancel()
    {
        ChangeStatus(OrderStatus.Canceled);
        Raise(new OrderCancelledDomainEvent(Id, Items.AsReadOnly()));
    }

    public bool CanBeModified()
    {
        return Status == OrderStatus.Pending;
    }
}