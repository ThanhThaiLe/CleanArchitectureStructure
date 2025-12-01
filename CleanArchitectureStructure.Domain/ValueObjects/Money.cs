using CleanArchitectureStructure.Domain.Exceptions;

namespace CleanArchitectureStructure.Domain.ValueObjects
{
    // ============================================
    // Domain/ValueObjects/Money.cs
    // ============================================
    public class Money : ValueObject
    {
        public decimal Amount { get; private set; }
        public string Currency { get; private set; }

        private Money() { } // EF Core

        public Money(decimal amount, string currency = "VND")
        {
            if (amount < 0)
                throw new DomainException("Money amount cannot be negative");

            Amount = amount;
            Currency = currency;
        }

        public static Money Zero(string currency = "VND") => new(0, currency);

        public static Money operator +(Money a, Money b)
        {
            if (a.Currency != b.Currency)
                throw new DomainException("Cannot add money with different currencies");

            return new Money(a.Amount + b.Amount, a.Currency);
        }

        public static Money operator -(Money a, Money b)
        {
            if (a.Currency != b.Currency)
                throw new DomainException("Cannot subtract money with different currencies");

            return new Money(a.Amount - b.Amount, a.Currency);
        }

        public static Money operator *(Money money, decimal multiplier)
        {
            return new Money(money.Amount * multiplier, money.Currency);
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Amount;
            yield return Currency;
        }
    }
}
