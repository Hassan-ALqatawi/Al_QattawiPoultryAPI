using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Al_QattawiPoultryAPI.Middlewares
{
    public class TimeRequestMiddlewares
    {
        private readonly RequestDelegate next;
        private readonly ILogger<TimeRequestMiddlewares> _logger;

        public TimeRequestMiddlewares(RequestDelegate next, ILogger<TimeRequestMiddlewares> logger) {
            this.next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            var storwatch = new Stopwatch();
            storwatch.Start();
           await next(context);
            storwatch.Stop();
            _logger.LogInformation($"Time request is : {storwatch.ElapsedMilliseconds} ms");
        }
    }
}
