using CleanArchitectureStructure.Domain.Entities.Common;
using CleanArchitectureStructure.Domain.Entities.Common.Interfaces;
using CleanArchitectureStructure.Domain.Enums;
using CleanArchitectureStructure.Domain.Events;
using CleanArchitectureStructure.Domain.Exceptions;
using CleanArchitectureStructure.Domain.ValueObjects;

namespace CleanArchitectureStructure.Domain.Entities
{
    // ============================================
    // Domain/Entities/Customer.cs
    // ============================================
    public class Customer : AuditableEntity, IAggregateRoot
    {
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public Email Email { get; private set; }
        public string PhoneNumber { get; private set; }
        public Address DefaultAddress { get; private set; }
        public CustomerStatus Status { get; private set; }

        // Navigation properties
        public ICollection<Order> Orders { get; private set; } = new List<Order>();

        public Customer() { }
        public static Customer Create(string firstName, string lastName, Email email, string phoneNumber, Address defaultAddress)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new DomainException("First name cannot be empty");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new DomainException("Last name cannot be empty");

            var customer = new Customer
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = phoneNumber,
                DefaultAddress = defaultAddress,
                Status = CustomerStatus.Active
            };

            customer.AddDomainEvent(new CustomerCreatedEvent(customer.Id, customer.Email.Value));
            return customer;
        }

        public string GetFullName() => $"{FirstName} {LastName}";

        public void UpdateContactInfo(string phoneNumber, Address newAddress)
        {
            PhoneNumber = phoneNumber;
            DefaultAddress = newAddress;
        }

        public void Deactivate()
        {
            Status = CustomerStatus.Inactive;
            AddDomainEvent(new CustomerDeactivatedEvent(Id));
        }
    }

}
