using CleanArchitectureStructure.Application.Common.Interfaces;
using CleanArchitectureStructure.Domain.Events;
using CleanArchitectureStructure.Infrastructure.EventHandlers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CleanArchitectureStructure.Infrastructure.Services
{


    // ============================================
    // Infrastructure/Services/EventBusService.cs
    // ============================================
    public class EventBusService : IEventBus
    {
        private readonly ILogger<EventBusService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public EventBusService(ILogger<EventBusService> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        public async Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : DomainEvent
        {
            _logger.LogInformation("Publishing event: {EventType}", typeof(T).Name);

            // Here you can integrate with RabbitMQ, Azure Service Bus, etc.
            // For now, we'll use in-memory publishing

            using var scope = _serviceProvider.CreateScope();
            var handlers = scope.ServiceProvider.GetServices<IDomainEventHandler<T>>();

            foreach (var handler in handlers)
            {
                await handler.HandleAsync(@event, cancellationToken);
            }
        }
    }

}
