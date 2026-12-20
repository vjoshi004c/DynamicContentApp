using log4net;
using Microsoft.AspNetCore.Diagnostics;

namespace DynamicContentApp.Logger
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILog _logger = log4net.LogManager.GetLogger(typeof(GlobalExceptionHandler));

        public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            _logger.Error($"Unhandled exception: {exception.Message} {exception.StackTrace}");
            // Optionally return a ProblemDetails response here
            return ValueTask.FromResult(false); // let fallback handle
        }
    }
}
