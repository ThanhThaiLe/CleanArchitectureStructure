using CleanArchitectureStructure.Application.Common.Interfaces;
using CleanArchitectureStructure.Domain.Entities;
using CleanArchitectureStructure.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace CleanArchitectureStructure.Infrastructure.Persistence.Write
{
    // ============================================
    // Infrastructure/Persistence/Write/ApplicationDbContext.cs
    // ============================================
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IEventBus _eventBus;

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            ICurrentUserService currentUserService,
            IEventBus eventBus) : base(options)
        {
            _currentUserService = currentUserService;
            _eventBus = eventBus;
        }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Audit fields
            foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedBy = _currentUserService.UserId;
                        entry.Entity.CreatedAt = DateTime.UtcNow;
                        break;
                    case EntityState.Modified:
                        entry.Entity.LastModifiedBy = _currentUserService.UserId;
                        entry.Entity.LastModifiedAt = DateTime.UtcNow;
                        break;
                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.Entity.IsDeleted = true;
                        entry.Entity.DeletedAt = DateTime.UtcNow;
                        break;
                }
            }

            // Domain events
            var domainEvents = ChangeTracker.Entries<BaseEntity>()
                .SelectMany(e => e.Entity.DomainEvents)
                .ToList();

            // Clear domain events before publishing to prevent duplicate publishing
            // (Best practice for DDD)
            ChangeTracker.Entries<BaseEntity>()
                .ToList()
                .ForEach(e => e.Entity.ClearDomainEvents());

            var result = await base.SaveChangesAsync(cancellationToken);


            foreach (var domainEvent in domainEvents)
            {
                // Ensure IEventBus has this method, or use .Publish()
                await _eventBus.PublishAsync(domainEvent, cancellationToken);
            }

            return result;
        }
    }

}
