using CleanArchitectureStructure.Domain.Entities.Common;
using CleanArchitectureStructure.Domain.Entities.Common.Interfaces;
using CleanArchitectureStructure.Domain.Enums;
using CleanArchitectureStructure.Domain.Events;
using CleanArchitectureStructure.Domain.Exceptions;
using CleanArchitectureStructure.Domain.ValueObjects;

namespace CleanArchitectureStructure.Domain.Entities
{
    // ============================================
    // Domain/Entities/Order.cs
    // ============================================
    public class Order : AuditableEntity, IAggregateRoot
    {
        public string OrderNumber { get; private set; }
        public Guid CustomerId { get; private set; }
        public Customer Customer { get; private set; }
        public OrderStatus Status { get; private set; }
        public Address ShippingAddress { get; private set; }
        public Money TotalAmount { get; private set; }

        private readonly List<OrderItem> _items = new();
        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

        private Order() { } // EF Core

        public static Order Create(Guid customerId, Address shippingAddress)
        {
            var order = new Order
            {
                OrderNumber = GenerateOrderNumber(),
                CustomerId = customerId,
                ShippingAddress = shippingAddress,
                Status = OrderStatus.Pending,
                TotalAmount = Money.Zero()
            };

            order.AddDomainEvent(new OrderCreatedEvent(order.Id, order.OrderNumber, customerId));
            return order;
        }

        public void AddItem(Product product, int quantity)
        {
            if (Status != OrderStatus.Pending)
                throw new DomainException("Cannot add items to a confirmed order");

            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than zero");

            var existingItem = _items.FirstOrDefault(x => x.ProductId == product.Id);

            if (existingItem != null)
            {
                existingItem.UpdateQuantity(existingItem.Quantity + quantity);
            }
            else
            {
                var orderItem = OrderItem.Create(Id, product.Id, product.Name, product.Price, quantity);
                _items.Add(orderItem);
            }

            RecalculateTotal();
        }

        public void RemoveItem(Guid productId)
        {
            if (Status != OrderStatus.Pending)
                throw new DomainException("Cannot remove items from a confirmed order");

            var item = _items.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                _items.Remove(item);
                RecalculateTotal();
            }
        }

        public void Confirm()
        {
            if (!_items.Any())
                throw new DomainException("Cannot confirm an empty order");

            if (Status != OrderStatus.Pending)
                throw new DomainException("Order is not in pending status");

            Status = OrderStatus.Confirmed;
            AddDomainEvent(new OrderConfirmedEvent(Id, OrderNumber, TotalAmount.Amount));
        }

        public void Ship()
        {
            if (Status != OrderStatus.Confirmed)
                throw new DomainException("Order must be confirmed before shipping");

            Status = OrderStatus.Shipped;
            AddDomainEvent(new OrderShippedEvent(Id, OrderNumber));
        }

        public void Complete()
        {
            if (Status != OrderStatus.Shipped)
                throw new DomainException("Order must be shipped before completion");

            Status = OrderStatus.Completed;
            AddDomainEvent(new OrderCompletedEvent(Id, OrderNumber));
        }

        public void Cancel()
        {
            if (Status == OrderStatus.Completed)
                throw new DomainException("Cannot cancel a completed order");

            Status = OrderStatus.Cancelled;
            AddDomainEvent(new OrderCancelledEvent(Id, OrderNumber));
        }

        private void RecalculateTotal()
        {
            var total = _items.Sum(item => item.Subtotal.Amount);
            TotalAmount = new Money(total);
        }

        private static string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        }
    }

}
