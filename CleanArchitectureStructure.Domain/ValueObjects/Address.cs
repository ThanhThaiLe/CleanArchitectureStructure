namespace CleanArchitectureStructure.Domain.ValueObjects
{
    // ============================================
    // Domain/ValueObjects/Address.cs
    // ============================================
    public class Address : ValueObject
    {
        public string Street { get; private set; }
        public string City { get; private set; }
        public string District { get; private set; }
        public string Ward { get; private set; }
        public string PostalCode { get; private set; }
        public string Country { get; private set; }

        private Address() { } // EF Core

        public Address(string street, string city, string district, string ward, string postalCode, string country)
        {
            Street = street ?? throw new ArgumentNullException(nameof(street));
            City = city ?? throw new ArgumentNullException(nameof(city));
            District = district ?? throw new ArgumentNullException(nameof(district));
            Ward = ward ?? throw new ArgumentNullException(nameof(ward));
            PostalCode = postalCode;
            Country = country ?? throw new ArgumentNullException(nameof(country));
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Street;
            yield return City;
            yield return District;
            yield return Ward;
            yield return PostalCode;
            yield return Country;
        }

        public override string ToString()
        {
            return $"{Street}, {Ward}, {District}, {City}, {Country}";
        }
    }

}
