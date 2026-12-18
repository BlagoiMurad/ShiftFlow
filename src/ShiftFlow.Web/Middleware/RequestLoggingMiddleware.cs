using System.Diagnostics;

namespace ShiftFlow.Web.Middleware;

/// <summary>
/// Записва в лога всяка заявка към приложението: метод, адрес, потребител,
/// върнат HTTP код и колко милисекунди е отнела. Заявките за статични файлове
/// (CSS, JS, снимки) не минават оттук, защото се обслужват преди него.
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            await _next(context);
            Log(context, context.Response.StatusCode, stopwatch);
        }
        catch
        {
            // Грешката се обработва от ExceptionHandlingMiddleware; тук само отбелязваме код 500.
            Log(context, StatusCodes.Status500InternalServerError, stopwatch);
            throw;
        }
    }

    private void Log(HttpContext context, int statusCode, Stopwatch stopwatch)
    {
        var user = context.User.Identity?.IsAuthenticated == true ? context.User.Identity.Name : "анонимен";
        _logger.LogInformation("{Method} {Path} от {User} -> {StatusCode} за {Elapsed} ms",
            context.Request.Method, context.Request.Path, user, statusCode, stopwatch.ElapsedMilliseconds);
    }
}
