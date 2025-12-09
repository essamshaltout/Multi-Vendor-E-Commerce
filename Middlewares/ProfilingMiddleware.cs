using System.Diagnostics;

namespace Multi_Vendor_E_Commerce.Middlewares
{
    public class ProfilingMiddleware
    {
        private readonly ILogger<ProfilingMiddleware> logger;
        private readonly RequestDelegate next;

        public ProfilingMiddleware(RequestDelegate _next, ILogger<ProfilingMiddleware> _logger) 
        { 
            logger = _logger;
            next = _next;
        }    

        public async Task Invoke(HttpContext context)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await next(context);
            stopwatch.Stop();
            logger.LogInformation($"Request {context.Request.Path} took {stopwatch.ElapsedMilliseconds} milliseconds to finish.");
        }

    }
}
