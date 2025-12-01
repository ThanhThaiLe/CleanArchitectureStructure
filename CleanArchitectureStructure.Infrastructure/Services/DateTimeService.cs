using CleanArchitectureStructure.Application.Common.Interfaces;

namespace CleanArchitectureStructure.Infrastructure.Services
{

    public class DateTimeService : IDateTimeService
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
