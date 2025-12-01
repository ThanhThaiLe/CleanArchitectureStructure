using CleanArchitectureStructure.Application.Common.Interfaces;
using CleanArchitectureStructure.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CleanArchitectureStructure.Application.Features.Products.EventHandlers
{
    // ============================================
    // Infrastructure/EventHandlers/ProductCreatedEventHandler.cs
    // ============================================
    public class ProductCreatedEventHandler : INotificationHandler<ProductCreatedEvent>
    {
        private readonly IReadDbContext _readDb;
        private readonly IApplicationDbContext _writeDb;
        private readonly ILogger<ProductCreatedEventHandler> _logger;

        public ProductCreatedEventHandler(
            IReadDbContext readDb,
            IApplicationDbContext writeDb,
            ILogger<ProductCreatedEventHandler> logger)
        {
            _readDb = readDb;
            _writeDb = writeDb;
            _logger = logger;
        }

        public async Task Handle(ProductCreatedEvent @event, CancellationToken cancellationToken)
        {
            try
            {
                // Get full product data from write DB
                var product = await _writeDb.Products
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == @event.ProductId, cancellationToken);

                if (product == null)
                    return;

                // Create read model for MongoDB
                var readModel = new ProductReadModel
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    SKU = product.SKU,
                    Price = product.Price.Amount,
                    Currency = product.Price.Currency,
                    StockQuantity = product.StockQuantity,
                    Category = product.Category,
                    Status = product.Status,
                    CreatedAt = product.CreatedAt,
                    LastModifiedAt = product.LastModifiedAt
                };

                // Insert to MongoDB
                await _readDb.Products.InsertOneAsync(readModel, cancellationToken: cancellationToken);

                _logger.LogInformation(
                    "Product synced to read DB: {ProductId} - {ProductName}",
                    @event.ProductId,
                    @event.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing product to read DB: {ProductId}", @event.ProductId);
            }
        }
    }
}
