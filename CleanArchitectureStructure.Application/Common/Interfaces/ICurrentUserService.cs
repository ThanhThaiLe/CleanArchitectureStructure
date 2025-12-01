namespace CleanArchitectureStructure.Application.Common.Interfaces
{
    // ============================================
    // Infrastructure/Services/DateTimeService.cs
    // ============================================
    public interface ICurrentUserService
    {
        string UserId { get; }
        string Username { get; }
        bool IsAuthenticated { get; }
    }
}
