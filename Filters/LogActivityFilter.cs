using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

namespace Multi_Vendor_E_Commerce.Filters
{
    public class LogActivityFilter : IActionFilter, IAsyncActionFilter
    {
        private readonly ILogger<LogActivityFilter> _logger;

        public LogActivityFilter(ILogger <LogActivityFilter> logger)
        {
            _logger = logger;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _logger.LogInformation($"Before Execution\nController : {context.Controller}\nMethod : {context.ActionDescriptor.DisplayName}\nArguments : {JsonSerializer.Serialize(context.ActionArguments)}\n");
        }
        public void OnActionExecuted(ActionExecutedContext context)
        {
            _logger.LogInformation($"After Execution\nController : {context.Controller}\nMethod : {context.ActionDescriptor.DisplayName}\n");
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            _logger.LogInformation($"Before Execution\nController : {context.Controller}\nMethod : {context.ActionDescriptor.DisplayName}\nArguments : {JsonSerializer.Serialize(context.ActionArguments)}\n");
            await next();
            _logger.LogInformation($"After Execution\nController : {context.Controller}\nMethod : {context.ActionDescriptor.DisplayName}\n");
        }
    }
}
