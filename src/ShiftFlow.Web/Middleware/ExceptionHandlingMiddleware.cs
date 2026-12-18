namespace ShiftFlow.Web.Middleware;

/// <summary>
/// Глобална обработка на грешки. Хваща всяко необработено изключение в заявката,
/// записва го в лога заедно с номера на заявката и показва страницата за грешка
/// (/Home/Error) с HTTP код 500, вместо потребителят да види техническа информация.
/// В среда Development грешката се подава нататък, за да се види подробната страница.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private const string ErrorPath = "/Home/Error";

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Необработена грешка при {Method} {Path} (заявка {RequestId})",
                context.Request.Method, context.Request.Path, context.TraceIdentifier);

            // В Development показваме подробната страница; ако отговорът вече е започнал,
            // не можем да сменим страницата.
            if (_environment.IsDevelopment() || context.Response.HasStarted
                || context.Request.Path.StartsWithSegments(ErrorPath))
                throw;

            context.Response.Clear();
            context.SetEndpoint(null); // за да се намери отново маршрутът към страницата за грешка
            context.Request.RouteValues.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Request.Path = ErrorPath;
            context.Request.QueryString = QueryString.Empty;
            context.Request.Method = HttpMethods.Get;
            await _next(context);
        }
    }
}
