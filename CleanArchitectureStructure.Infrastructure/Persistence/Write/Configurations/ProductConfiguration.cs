using CleanArchitectureStructure.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitectureStructure.Infrastructure.Persistence.Write.Configurations
{
    // ============================================
    // Infrastructure/Persistence/Write/Configurations/ProductConfiguration.cs
    // ============================================
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
            builder.Property(p => p.SKU).IsRequired().HasMaxLength(50);
            builder.HasIndex(p => p.SKU).IsUnique();

            builder.OwnsOne(p => p.Price, price =>
            {
                price.Property(m => m.Amount).HasColumnName("Price").HasPrecision(18, 2);
                price.Property(m => m.Currency).HasColumnName("Currency").HasMaxLength(3).HasDefaultValue("VND");
            });

            builder.Property(p => p.Status).HasConversion<int>();
            builder.Property(p => p.Category).HasConversion<int>();

            // Indexes
            builder.HasIndex(p => p.Name);
            builder.HasIndex(p => p.Category);
            builder.HasIndex(p => p.Status);
            builder.HasIndex(p => p.CreatedAt);

            // Soft delete
            builder.HasQueryFilter(p => !p.IsDeleted);
            builder.Ignore(p => p.DomainEvents);
        }
    }

}
