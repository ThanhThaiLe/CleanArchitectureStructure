using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace CleanArchitectureStructure.Application.Common.Behaviours
{

    // ============================================
    // Application/Common/Behaviours/PerformanceBehaviour.cs
    // ============================================
    public class PerformanceBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly Stopwatch _timer;
        private readonly ILogger<PerformanceBehaviour<TRequest, TResponse>> _logger;

        public PerformanceBehaviour(ILogger<PerformanceBehaviour<TRequest, TResponse>> logger)
        {
            _timer = new Stopwatch();
            _logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            _timer.Start();
            var response = await next();
            _timer.Stop();

            if (_timer.ElapsedMilliseconds > 500)
            {
                _logger.LogWarning("Long Request: {Name} ({Time}ms)", typeof(TRequest).Name, _timer.ElapsedMilliseconds);
            }

            return response;
        }
    }

}
