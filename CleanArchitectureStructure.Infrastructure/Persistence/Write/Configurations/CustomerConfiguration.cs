using CleanArchitectureStructure.Domain.Entities;
using CleanArchitectureStructure.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitectureStructure.Infrastructure.Persistence.Write.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers", "dbo");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.LastName)
                .IsRequired()
                .HasMaxLength(100);

            // Email with constructor
            builder.Property(c => c.Email)
                .HasConversion(
                    e => e.Value,
                    v => new Email(v))
                .HasColumnName("Email")
                .IsRequired()
                .HasMaxLength(255);

            // Remove duplicate - keep only one unique index on Email
            builder.HasIndex(c => c.Email)
                .IsUnique();

            builder.Property(c => c.PhoneNumber)
                .HasMaxLength(20);

            builder.OwnsOne(c => c.DefaultAddress, address =>
            {
                address.Property(a => a.Street).HasColumnName("Street").HasMaxLength(200);
                address.Property(a => a.City).HasColumnName("City").HasMaxLength(100);
                address.Property(a => a.District).HasColumnName("District").HasMaxLength(100);
                address.Property(a => a.Ward).HasColumnName("Ward").HasMaxLength(100);
                address.Property(a => a.PostalCode).HasColumnName("PostalCode").HasMaxLength(20);
                address.Property(a => a.Country).HasColumnName("Country").HasMaxLength(100);
            });

            builder.Property(c => c.Status)
                .HasConversion<int>();

            // Relationships
            builder.HasMany(c => c.Orders)
                .WithOne(o => o.Customer)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(c => c.FirstName);
            builder.HasIndex(c => c.LastName);
            builder.HasIndex(c => c.Status);
            builder.HasIndex(c => c.CreatedAt);

            // Soft delete
            builder.HasQueryFilter(c => !c.IsDeleted);
            builder.Ignore(c => c.DomainEvents);
        }
    }
}