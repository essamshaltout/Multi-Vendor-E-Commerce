using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace Multi_Vendor_E_Commerce.Filters
{
    public class LogSensetiveActionAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            Debug.Write("Sensetive Action will be executed!!!!!!!!!!!!!!!!!\n");
        }
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            Debug.Write("Sensetive Action has been executed!!!!!!!!!!!!!!!!!\n");
        }
    }
}
