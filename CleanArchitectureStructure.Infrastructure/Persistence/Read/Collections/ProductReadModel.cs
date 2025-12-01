using CleanArchitectureStructure.Domain.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CleanArchitectureStructure.Infrastructure.Persistence.Read.Collections
{

    // ============================================
    // Infrastructure/Persistence/Read/Collections/ProductReadModel.cs
    // ============================================
    public class ProductReadModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; }

        [BsonElement("description")]
        public string Description { get; set; }

        [BsonElement("sku")]
        public string SKU { get; set; }

        [BsonElement("price")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Price { get; set; }

        [BsonElement("currency")]
        public string Currency { get; set; }

        [BsonElement("stockQuantity")]
        public int StockQuantity { get; set; }

        [BsonElement("category")]
        [BsonRepresentation(BsonType.Int32)]
        public ProductCategory Category { get; set; }

        [BsonElement("status")]
        [BsonRepresentation(BsonType.Int32)]
        public ProductStatus Status { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }

        [BsonElement("lastModifiedAt")]
        public DateTime? LastModifiedAt { get; set; }
    }
}
