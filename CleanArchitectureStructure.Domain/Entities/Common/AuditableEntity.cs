namespace CleanArchitectureStructure.Domain.Entities.Common
{
    public abstract class AuditableEntity : BaseEntity
    {
        public DateTime CreatedAt { get; set; }

        // Thêm dấu ? để cho phép null (nullable)
        public string? CreatedBy { get; set; }

        public DateTime? LastModifiedAt { get; set; }

        // Thêm dấu ? để cho phép null
        public string? LastModifiedBy { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}