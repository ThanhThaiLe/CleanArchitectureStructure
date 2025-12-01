using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CleanArchitectureStructure.Infrastructure.Persistence.Read.Collections
{
    // ============================================
    // Infrastructure/Persistence/Read/Collections/OrderReadModel.cs
    // ============================================

    public class CustomerReadModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        // Address (denormalized)
        public AddressReadModel DefaultAddress { get; set; }

        public string Status { get; set; }

        // Aggregated data for quick queries
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
        public DateTime? LastOrderDate { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? LastModifiedAt { get; set; }

        // Computed properties
        public bool IsActive => Status == "Active";
        public string CustomerTier => TotalSpent switch
        {
            >= 10000 => "Platinum",
            >= 5000 => "Gold",
            >= 1000 => "Silver",
            _ => "Bronze"
        };
    }

    public class AddressReadModel
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string Ward { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string FullAddress { get; set; }
    }
}
