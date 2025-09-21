
using System.Diagnostics.Metrics;

namespace Booking.API.Middlewares
{
    public class LoggingMiddlewares : IMiddleware
    {
        private readonly ILogger<LoggingMiddlewares> _logger;
        private static readonly Meter _meter = new("Booking.API");
        private static readonly Counter<int> _requestCounter =
            _meter.CreateCounter<int>("booking_api_requests_total", "Total number of API requests");
        private static readonly Histogram<double> _requestDuration =
            _meter.CreateHistogram<double>("booking_api_request_duration_ms", "Request duration in milliseconds");

        public LoggingMiddlewares(ILogger<LoggingMiddlewares> logger)
        {
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            _logger.LogInformation("Request started: {Method} {Path}", context.Request.Method, context.Request.Path);

            await next(context);

            stopwatch.Stop();
            _logger.LogInformation("Request completed: {Method} {Path} - Status: {StatusCode} - Duration: {Duration}ms",
                context.Request.Method, context.Request.Path, context.Response.StatusCode, stopwatch.ElapsedMilliseconds);

            // Record metrics
            _requestCounter.Add(1, new KeyValuePair<string, object?>("method", context.Request.Method),
                                   new KeyValuePair<string, object?>("path", context.Request.Path.Value),
                                   new KeyValuePair<string, object?>("status_code", context.Response.StatusCode.ToString()));
            _requestDuration.Record(stopwatch.ElapsedMilliseconds, new KeyValuePair<string, object?>("method", context.Request.Method),
                                                                  new KeyValuePair<string, object?>("path", context.Request.Path.Value));

        }
    }
}
