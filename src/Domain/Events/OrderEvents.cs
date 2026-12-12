using Domain.Entities;
using SharedKernel;

namespace Domain.Events;

public sealed record OrderCancelledDomainEvent(Guid OrderId, IReadOnlyList<OrderItem> Items) : IDomainEvent;