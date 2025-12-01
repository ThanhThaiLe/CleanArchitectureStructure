using CleanArchitectureStructure.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitectureStructure.Infrastructure.Persistence.Write.Configurations
{
    // ============================================
    // Infrastructure/Persistence/Write/Configurations/OrderConfiguration.cs
    // ============================================
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");
            builder.HasKey(o => o.Id);

            builder.Property(o => o.OrderNumber).IsRequired().HasMaxLength(50);
            builder.HasIndex(o => o.OrderNumber).IsUnique();

            builder.OwnsOne(o => o.ShippingAddress, address =>
            {
                address.Property(a => a.Street).HasColumnName("ShippingStreet").HasMaxLength(200);
                address.Property(a => a.City).HasColumnName("ShippingCity").HasMaxLength(100);
                address.Property(a => a.District).HasColumnName("ShippingDistrict").HasMaxLength(100);
                address.Property(a => a.Ward).HasColumnName("ShippingWard").HasMaxLength(100);
                address.Property(a => a.PostalCode).HasColumnName("ShippingPostalCode").HasMaxLength(20);
                address.Property(a => a.Country).HasColumnName("ShippingCountry").HasMaxLength(100);
            });

            builder.OwnsOne(o => o.TotalAmount, money =>
            {
                money.Property(m => m.Amount).HasColumnName("TotalAmount").HasPrecision(18, 2);
                money.Property(m => m.Currency).HasColumnName("Currency").HasMaxLength(3);
            });

            builder.HasMany(o => o.Items).WithOne().HasForeignKey("OrderId");
            builder.HasIndex(o => o.CustomerId);
            builder.HasIndex(o => o.Status);
            builder.HasIndex(o => o.CreatedAt);

            builder.HasQueryFilter(o => !o.IsDeleted);
            builder.Ignore(o => o.DomainEvents);
        }
    }

}
