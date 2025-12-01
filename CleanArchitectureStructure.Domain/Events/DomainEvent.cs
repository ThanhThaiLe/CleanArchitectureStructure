using MediatR;

namespace CleanArchitectureStructure.Domain.Events
{
    // ============================================
    // Domain/Events/DomainEvent.cs
    // ============================================

    public abstract record DomainEvent : INotification
    {
        public Guid EventId { get; init; } = Guid.NewGuid();
        public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
    }
}
