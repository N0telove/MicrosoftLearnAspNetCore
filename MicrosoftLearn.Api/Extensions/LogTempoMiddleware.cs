using System.Data.SqlTypes;
using System.Diagnostics;

namespace MicrosoftLearn.Api.Extensions;

public class LogTempoMiddleware(ILogger<LogTempoMiddleware> _logger) : IMiddleware
{
    private readonly ILogger _logger = _logger;

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var sw = Stopwatch.StartNew();

        await next(context);

        sw.Stop();
        if(_logger.IsEnabled(LogLevel.Information))
            _logger.LogInformation(
                "Requisição {Method} {Path}, concluída em {ElapsedMs}ms",
                context.Request.Method,
                context.Request.Path,
                sw.ElapsedMilliseconds);
    }
}
