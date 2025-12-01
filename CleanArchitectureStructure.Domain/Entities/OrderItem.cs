using CleanArchitectureStructure.Domain.Entities.Common;
using CleanArchitectureStructure.Domain.Exceptions;
using CleanArchitectureStructure.Domain.ValueObjects;

namespace CleanArchitectureStructure.Domain.Entities
{
    // ============================================
    // Domain/Entities/OrderItem.cs
    // ============================================
    public class OrderItem : BaseEntity
    {
        public Guid OrderId { get; private set; }
        public Guid ProductId { get; private set; }
        public string ProductName { get; private set; }
        public Money UnitPrice { get; private set; }
        public int Quantity { get; private set; }
        public Money Subtotal { get; private set; }

        // Navigation property
        public Product Product { get; private set; }

        private OrderItem() { } // EF Core

        public static OrderItem Create(Guid orderId, Guid productId, string productName, Money unitPrice, int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than zero");

            var orderItem = new OrderItem
            {
                OrderId = orderId,
                ProductId = productId,
                ProductName = productName,
                UnitPrice = unitPrice,
                Quantity = quantity
            };

            orderItem.CalculateSubtotal();
            return orderItem;
        }

        public void UpdateQuantity(int newQuantity)
        {
            if (newQuantity <= 0)
                throw new DomainException("Quantity must be greater than zero");

            Quantity = newQuantity;
            CalculateSubtotal();
        }

        private void CalculateSubtotal()
        {
            Subtotal = UnitPrice * Quantity;
        }
    }
}
