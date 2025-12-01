using CleanArchitectureStructure.Domain.Events;
using System.ComponentModel.DataAnnotations.Schema; // Cần thiết nếu dùng [NotMapped]

namespace CleanArchitectureStructure.Domain.Entities.Common
{
    public abstract class BaseEntity
    {
        public Guid Id { get; protected set; }

        // Khởi tạo List ngay lập tức để tránh NullReferenceException
        private readonly List<DomainEvent> _domainEvents = new();

        // Attribute này báo cho EF Core bỏ qua, không tạo cột trong DB
        // Nếu bạn muốn Domain "tinh khiết" (không dính System.ComponentModel),
        // hãy cấu hình .Ignore(b => b.DomainEvents) trong DbContext
        [NotMapped]
        public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        protected BaseEntity()
        {
            // Dùng Guid.NewGuid() là ổn. 
            // Lưu ý: Với SQL Server, Sequential Guid (NewId) tốt hơn cho hiệu năng Index.
            Id = Guid.NewGuid();
        }

        protected BaseEntity(Guid id)
        {
            Id = id;
        }

        public void AddDomainEvent(DomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }

        public void RemoveDomainEvent(DomainEvent domainEvent)
        {
            _domainEvents.Remove(domainEvent);
        }

        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }
}