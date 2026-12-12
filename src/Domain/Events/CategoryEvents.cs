using SharedKernel;

namespace Domain.Events;

public sealed record CategoryCreatedDomainEvent(Guid CategoryId): IDomainEvent;