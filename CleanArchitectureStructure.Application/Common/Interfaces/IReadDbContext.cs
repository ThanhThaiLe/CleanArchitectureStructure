using MongoDB.Driver;

namespace CleanArchitectureStructure.Application.Common.Interfaces
{
    // ============================================
    // Application/Common/Interfaces/IReadDbContext.cs
    // ============================================
    public interface IReadDbContext
    {
        IMongoCollection<ProductReadModel> Products { get; }
        IMongoCollection<OrderReadModel> Orders { get; }
        IMongoCollection<CustomerReadModel> Customers { get; }
    }

}
