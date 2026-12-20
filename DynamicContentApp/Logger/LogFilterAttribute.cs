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
            //_logger.InfoFormat("VPM Universal CMS Information--> {Utc}" + " - " + context.Exception.StackTrace, DateTime..ToString());
            _logger.Error("AVPM Universal CMS Information-->.{Utc}" + DateTime.UtcNow.ToString()+context.Exception.Message);
        }
    }
}
