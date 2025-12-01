using System.ComponentModel.DataAnnotations;

namespace CleanArchitectureStructure.API.Middlewares
{
    // ============================================
    // API/Middlewares/ExceptionHandlingMiddleware.cs
    // ============================================
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = exception switch
            {
                ValidationException validationException => new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = "Validation failed",
                    errors = validationException.Errors.Select(e => new
                    {
                        property = e.PropertyName,
                        message = e.ErrorMessage
                    })
                },
                DomainException domainException => new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = domainException.Message
                },
                NotFoundException notFoundException => new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = notFoundException.Message
                },
                _ => new
                {
                    statusCode = StatusCodes.Status500InternalServerError,
                    message = "An error occurred while processing your request"
                }
            };

            context.Response.StatusCode = response.statusCode;
            await context.Response.WriteAsJsonAsync(response);
        }
    }

}
