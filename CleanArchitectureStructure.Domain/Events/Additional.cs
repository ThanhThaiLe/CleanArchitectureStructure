namespace CleanArchitectureStructure.Domain.Events
{
    // ============================================
    // Domain/Events/Additional Events
    // ============================================
    public record ProductOutOfStockEvent(Guid ProductId, string ProductName) : DomainEvent;
    public record ProductDeactivatedEvent(Guid ProductId) : DomainEvent;
    public record OrderShippedEvent(Guid OrderId, string OrderNumber) : DomainEvent;
    public record OrderCreatedEvent(Guid OrderId, string OrderNumber, Guid customerId) : DomainEvent;
    public record OrderCompletedEvent(Guid OrderId, string OrderNumber) : DomainEvent;
    public record OrderCancelledEvent(Guid OrderId, string OrderNumber) : DomainEvent;
    public record CustomerCreatedEvent(Guid CustomerId, string Email) : DomainEvent;
    public record OrderConfirmedEvent(Guid OrderId, string OrderNumber, decimal Amount) : DomainEvent;
    public record CustomerDeactivatedEvent(Guid CustomerId) : DomainEvent;
    public record ProductCreatedEvent(Guid ProductId, string Name, string SKU) : DomainEvent;
    public record ProductPriceChangedEvent(Guid ProductId, decimal oldPrice, decimal newPrice) : DomainEvent;
}
