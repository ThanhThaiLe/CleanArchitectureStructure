using CleanArchitectureStructure.Domain.Events;

namespace CleanArchitectureStructure.Application.Common.Interfaces
{
    public interface IEventBus
    {
        // This is the line you are missing:
        Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default)
            where T : DomainEvent;
    }
}
