using Microsoft.AspNetCore.Mvc.Filters;

namespace Project.Main.Filters.ActionFilters;

public class ResponseHeaderActionFilter(ILogger<ResponseHeaderActionFilter> logger, string key, string value, int order) : IActionFilter, IOrderedFilter
{
    private readonly ILogger<ResponseHeaderActionFilter> _logger = logger;
    private readonly string _key = key;
    private readonly string _value = value;
    public int Order { get; set; } = order;

    public void OnActionExecuted(ActionExecutedContext context)
    {
        if (_logger.IsEnabled(LogLevel.Information)) _logger.LogInformation("{FilterName}.{MethodName}", nameof(ResponseHeaderActionFilter), nameof(OnActionExecuted));

        context.HttpContext.Response.Headers[_key] = _value;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (_logger.IsEnabled(LogLevel.Information)) _logger.LogInformation("{FilterName}.{MethodName}", nameof(ResponseHeaderActionFilter), nameof(OnActionExecuting));
    }
}
