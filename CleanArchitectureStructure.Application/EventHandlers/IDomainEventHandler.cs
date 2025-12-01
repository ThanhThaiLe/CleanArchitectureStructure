using CleanArchitectureStructure.Domain.Events;

namespace CleanArchitectureStructure.Infrastructure.EventHandlers
{
    // ============================================
    // Infrastructure/EventHandlers/IDomainEventHandler.cs
    // ============================================
    public interface IDomainEventHandler<in T> where T : DomainEvent
    {
        Task HandleAsync(T @event, CancellationToken cancellationToken);
    }
}
