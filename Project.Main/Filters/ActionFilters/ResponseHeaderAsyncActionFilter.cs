using Microsoft.AspNetCore.Mvc.Filters;

namespace Project.Main.Filters.ActionFilters;

public class ResponseHeaderAsyncActionFilter(ILogger<ResponseHeaderActionFilter> logger, string key, string value) : IAsyncActionFilter
{
    private readonly ILogger<ResponseHeaderActionFilter> _logger = logger;
    private readonly string _key = key;
    private readonly string _value = value;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (_logger.IsEnabled(LogLevel.Information)) _logger.LogInformation("{FilterName}.{MethodName} - Before", nameof(ResponseHeaderAsyncActionFilter), nameof(OnActionExecutionAsync));

        await next();

        if (_logger.IsEnabled(LogLevel.Information)) _logger.LogInformation("{FilterName}.{MethodName} - After", nameof(ResponseHeaderAsyncActionFilter), nameof(OnActionExecutionAsync));

        context.HttpContext.Response.Headers[_key] = _value;
    }
}
