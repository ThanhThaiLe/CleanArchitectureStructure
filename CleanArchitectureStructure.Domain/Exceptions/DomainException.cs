namespace CleanArchitectureStructure.Domain.Exceptions
{

    // ============================================
    // Domain/Exceptions/DomainException.cs
    // ============================================
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message)
        {
        }

        public DomainException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }


}
