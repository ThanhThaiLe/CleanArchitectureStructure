using CleanArchitectureStructure.Application.Common.Interfaces;
using CleanArchitectureStructure.Infrastructure.Persistence.Read.Collections;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace CleanArchitectureStructure.Infrastructure.BackgroundJobs
{

    // ============================================
    // Infrastructure/BackgroundJobs/SyncReadModelJob.cs
    // ============================================
    public class SyncReadModelJob
    {
        private readonly IApplicationDbContext _writeDb;
        private readonly IReadDbContext _readDb;
        private readonly ILogger<SyncReadModelJob> _logger;

        public SyncReadModelJob(IApplicationDbContext writeDb, IReadDbContext readDb, ILogger<SyncReadModelJob> logger)
        {
            _writeDb = writeDb;
            _readDb = readDb;
            _logger = logger;
        }

        public async Task SyncProductsAsync()
        {
            try
            {
                var cutoffTime = DateTime.UtcNow.AddMinutes(-5);
                var products = await _writeDb.Products
                    .AsNoTracking()
                    .Where(p => p.LastModifiedAt > cutoffTime || p.CreatedAt > cutoffTime)
                    .ToListAsync();

                foreach (var product in products)
                {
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
                    // Change your code to:
                    var filter = Builders<ProductReadModel>.Filter.Eq(x => x.Id, readModel.Id);

                    await _readDb.Products.ReplaceOneAsync(filter, readModel, new ReplaceOptions { IsUpsert = true });
                }

                _logger.LogInformation("Synced {Count} products", products.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing products");
            }
        }
    }
}
