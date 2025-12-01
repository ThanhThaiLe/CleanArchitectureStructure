using CleanArchitectureStructure.Domain.Entities.Common;
using CleanArchitectureStructure.Domain.Entities.Common.Interfaces;
using CleanArchitectureStructure.Domain.Enums;
using CleanArchitectureStructure.Domain.Events;
using CleanArchitectureStructure.Domain.Exceptions;
using CleanArchitectureStructure.Domain.ValueObjects;

namespace CleanArchitectureStructure.Domain.Entities
{
    // ============================================
    // Domain/Entities/Product.cs
    // ============================================
    public class Product : AuditableEntity, IAggregateRoot
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public string SKU { get; private set; }
        public Money Price { get; private set; }
        public int StockQuantity { get; private set; }
        public ProductCategory Category { get; private set; }
        public ProductStatus Status { get; private set; }

        // Navigation properties
        public ICollection<OrderItem> OrderItems { get; private set; } = new List<OrderItem>();

        private Product() { } // EF Core

        public static Product Create(string name, string description, string sku, Money price, int stockQuantity, ProductCategory category)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Product name cannot be empty");

            if (price.Amount <= 0)
                throw new DomainException("Product price must be greater than zero");

            var product = new Product
            {
                Name = name,
                Description = description,
                SKU = sku,
                Price = price,
                StockQuantity = stockQuantity,
                Category = category,
                Status = ProductStatus.Active
            };

            product.AddDomainEvent(new ProductCreatedEvent(product.Id, product.Name, product.SKU));
            return product;
        }

        public void UpdatePrice(Money newPrice)
        {
            if (newPrice.Amount <= 0)
                throw new DomainException("Price must be greater than zero");

            var oldPrice = Price;
            Price = newPrice;

            AddDomainEvent(new ProductPriceChangedEvent(Id, oldPrice.Amount, newPrice.Amount));
        }

        public void UpdateStock(int quantity)
        {
            if (StockQuantity + quantity < 0)
                throw new DomainException("Insufficient stock");

            StockQuantity += quantity;

            if (StockQuantity == 0)
                AddDomainEvent(new ProductOutOfStockEvent(Id, Name));
        }

        public void Deactivate()
        {
            Status = ProductStatus.Inactive;
            AddDomainEvent(new ProductDeactivatedEvent(Id));
        }
    }
}
