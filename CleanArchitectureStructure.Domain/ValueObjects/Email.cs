using CleanArchitectureStructure.Domain.Exceptions;

namespace CleanArchitectureStructure.Domain.ValueObjects
{
    // ============================================
    // Domain/ValueObjects/Email.cs
    // ============================================
    public class Email : ValueObject
    {
        public string Value { get; private set; }

        private Email() { } // EF Core

        public Email(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Email cannot be empty");

            if (!IsValidEmail(value))
                throw new DomainException("Invalid email format");

            Value = value.ToLowerInvariant();
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;
    }

}
