using CleanArchitectureStructure.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureStructure.Application.Common.Interfaces
{
    // ============================================
    // Application/Common/Interfaces/IApplicationDbContext.cs
    // ============================================
    public interface IApplicationDbContext
    {
        DbSet<Product> Products { get; }
        DbSet<Order> Orders { get; }
        DbSet<Customer> Customers { get; }
        DbSet<OrderItem> OrderItems { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }

}
