using CleanArchitectureStructure.Application.Common.Interfaces;
using CleanArchitectureStructure.Application.Common.Models.Collections;
using CleanArchitectureStructure.Domain.Events;
using CleanArchitectureStructure.Infrastructure.EventHandlers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace CleanArchitectureStructure.Application.Features.Products.EventHandlers
{

    // ============================================
    // Infrastructure/EventHandlers/OrderConfirmedEventHandler.cs
    // ============================================
    public class OrderConfirmedEventHandler : IDomainEventHandler<OrderConfirmedEvent>
    {
        private readonly IReadDbContext _readDb;
        private readonly IApplicationDbContext _writeDb;
        private readonly ILogger<OrderConfirmedEventHandler> _logger;

        public OrderConfirmedEventHandler(
            IReadDbContext readDb,
            IApplicationDbContext writeDb,
            ILogger<OrderConfirmedEventHandler> logger)
        {
            _readDb = readDb;
            _writeDb = writeDb;
            _logger = logger;
        }

        public async Task HandleAsync(OrderConfirmedEvent @event, CancellationToken cancellationToken)
        {
            try
            {
                // Get order with all related data
                var order = await _writeDb.Orders
                    .Include(o => o.Customer)
                    .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(o => o.Id == @event.OrderId, cancellationToken);

                if (order == null)
                    return;

                // Create read model
                var readModel = new OrderReadModel
                {
                    Id = order.Id,
                    OrderNumber = order.OrderNumber,
                    CustomerId = order.CustomerId,
                    CustomerName = order.Customer.GetFullName(),
                    Status = order.Status,
                    TotalAmount = order.TotalAmount.Amount,
                    Items = order.Items.Select(item => new OrderItemReadModel
                    {
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        Quantity = item.Quantity,
                        Price = item.UnitPrice.Amount
                    }).ToList(),
                    CreatedAt = order.CreatedAt
                };

                await _readDb.Orders.ReplaceOneAsync(x => x.Id == order.Id, readModel, new ReplaceOptions { IsUpsert = true }, cancellationToken);

                _logger.LogInformation("Order synced to read DB: {OrderId} - {OrderNumber}", @event.OrderId, @event.OrderNumber);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing order to read DB: {OrderId}", @event.OrderId);
            }
        }
    }

}
