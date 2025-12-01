using CleanArchitectureStructure.Application.Common.Interfaces;
using CleanArchitectureStructure.Infrastructure.Persistence.Read.Collections;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace CleanArchitectureStructure.Infrastructure.Persistence.Read
{
    // ============================================
    // Infrastructure/Persistence/Read/ReadDbContext.cs (MongoDB)
    // ============================================
    public class ReadDbContext : IReadDbContext
    {
        private readonly IMongoDatabase _database;

        public ReadDbContext(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MongoDb");
            var databaseName = configuration["MongoDB:DatabaseName"];

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
            ConfigureIndexes();
        }

        public IMongoCollection<ProductReadModel> Products => _database.GetCollection<ProductReadModel>("products");

        public IMongoCollection<OrderReadModel> Orders => _database.GetCollection<OrderReadModel>("orders");

        public IMongoCollection<CustomerReadModel> Customers => _database.GetCollection<CustomerReadModel>("customers");

        private void ConfigureIndexes()
        {
            // Product indexes
            var productKeys = Builders<ProductReadModel>.IndexKeys;
            Products.Indexes.CreateMany(new[]
            {
            new CreateIndexModel<ProductReadModel>(productKeys.Ascending(x => x.SKU), new CreateIndexOptions { Unique = true }),
            new CreateIndexModel<ProductReadModel>(productKeys.Text(x => x.Name).Text(x => x.Description)),
            new CreateIndexModel<ProductReadModel>(productKeys.Ascending(x => x.Category).Ascending(x => x.Status)),
            new CreateIndexModel<ProductReadModel>(productKeys.Ascending(x => x.Price)),
            new CreateIndexModel<ProductReadModel>(productKeys.Descending(x => x.CreatedAt))
        });

            // Order indexes
            var orderKeys = Builders<OrderReadModel>.IndexKeys;
            Orders.Indexes.CreateMany(new[]
            {
            new CreateIndexModel<OrderReadModel>(orderKeys.Ascending(x => x.OrderNumber), new CreateIndexOptions { Unique = true }),
            new CreateIndexModel<OrderReadModel>(orderKeys.Ascending(x => x.CustomerId)),
            new CreateIndexModel<OrderReadModel>(orderKeys.Ascending(x => x.Status)),
            new CreateIndexModel<OrderReadModel>(orderKeys.Descending(x => x.CreatedAt))
        });
        }
    }


}
