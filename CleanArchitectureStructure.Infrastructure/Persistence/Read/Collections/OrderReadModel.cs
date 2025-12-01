using CleanArchitectureStructure.Domain.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CleanArchitectureStructure.Infrastructure.Persistence.Read.Collections
{
    // ============================================
    // Infrastructure/Persistence/Read/Collections/OrderReadModel.cs
    // ============================================
    public class OrderReadModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }

        [BsonElement("orderNumber")]
        public string OrderNumber { get; set; }

        [BsonElement("customerId")]
        [BsonRepresentation(BsonType.String)]
        public Guid CustomerId { get; set; }

        [BsonElement("customerName")]
        public string CustomerName { get; set; }

        [BsonElement("status")]
        [BsonRepresentation(BsonType.Int32)]
        public OrderStatus Status { get; set; }

        [BsonElement("totalAmount")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal TotalAmount { get; set; }

        [BsonElement("items")]
        public List<OrderItemReadModel> Items { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }
    }

    public class OrderItemReadModel
    {
        [BsonElement("productId")]
        [BsonRepresentation(BsonType.String)]
        public Guid ProductId { get; set; }

        [BsonElement("productName")]
        public string ProductName { get; set; }

        [BsonElement("quantity")]
        public int Quantity { get; set; }

        [BsonElement("price")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Price { get; set; }
    }
}
