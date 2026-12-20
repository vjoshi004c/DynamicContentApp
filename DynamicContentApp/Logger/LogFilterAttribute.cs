using log4net;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DynamicContentApp.Logger
{
    public class LogFilterAttribute : ExceptionFilterAttribute
    {
        private readonly ILog _logger = log4net.LogManager.GetLogger(typeof(LogFilterAttribute));

        public override void OnException(ExceptionContext context)
        {
            _logger.Error("_________________________________________________________________________________________________________________________________________________________");
            _logger.Error("AVPM Universal CMS Error Occured-->.{Utc}" + DateTime.UtcNow.ToString() + context.Exception.Message);
            _logger.Error("AVPM Universal CMS Error Message-->" + context.Exception.Message);
            _logger.Error("AVPM Universal CMS Error StackTrace-->" + context.Exception.StackTrace);
            _logger.Error("__________________________________________________________________________________________________________________________________________________________");
            context.ExceptionHandled = true;
        }
    }
}
