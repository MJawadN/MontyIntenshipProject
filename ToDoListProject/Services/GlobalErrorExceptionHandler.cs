using Microsoft.AspNetCore.Diagnostics;
using System.Diagnostics;
using ToDoListProject.Exceptions;

namespace ToDoListProject.Services
{
    public class GlobalErrorExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalErrorExceptionHandler> _logger;


        public GlobalErrorExceptionHandler(ILogger<GlobalErrorExceptionHandler> logger)
        {
            _logger = logger;
        }


        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var traceId = Activity.Current? .Id
                ?? httpContext.TraceIdentifier;

            _logger.LogError(exception, "Error occured for this traceId: " + traceId);

            var (statusCode, title) = GetProblemDetails(exception);

            await Results.Problem(
                title: title,
                statusCode: statusCode,
                extensions: new Dictionary<string, object?>()
                {
                    {"TraceId", traceId },
                    {"error", exception.Message }
                }
            ).ExecuteAsync(httpContext);

            return true;

        }

        private static (int statusCode, string title) GetProblemDetails(Exception exception)
        {
            return exception switch
            {
                ArgumentException => (StatusCodes.Status400BadRequest, "Invalid argument provided " + exception.Message),
                UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized access"),
                NoIdException => (StatusCodes.Status404NotFound, "Id was not found"),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occured")
            };
        }
    }
}
