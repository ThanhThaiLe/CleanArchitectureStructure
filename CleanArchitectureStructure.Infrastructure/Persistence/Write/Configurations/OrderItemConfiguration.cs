using CleanArchitectureStructure.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitectureStructure.Infrastructure.Persistence.Write.Configurations
{
    // ============================================
    // Infrastructure/Persistence/Write/Configurations/OrderItemConfiguration.cs
    // ============================================
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems");
            builder.HasKey(oi => oi.Id);

            builder.Property(oi => oi.ProductName)
                .IsRequired()
                .HasMaxLength(200);

            builder.OwnsOne(oi => oi.UnitPrice, price =>
            {
                price.Property(m => m.Amount)
                    .HasColumnName("UnitPrice")
                    .HasPrecision(18, 2);

                price.Property(m => m.Currency)
                    .HasColumnName("Currency")
                    .HasMaxLength(3);
            });

            builder.OwnsOne(oi => oi.Subtotal, subtotal =>
            {
                subtotal.Property(m => m.Amount)
                    .HasColumnName("Subtotal")
                    .HasPrecision(18, 2);

                subtotal.Property(m => m.Currency)
                    .HasColumnName("SubtotalCurrency")
                    .HasMaxLength(3);
            });

            builder.Property(oi => oi.Quantity)
                .IsRequired();

            // Relationships
            builder.HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(oi => oi.OrderId);
            builder.HasIndex(oi => oi.ProductId);

            builder.Ignore(oi => oi.DomainEvents);
        }
    }

}
