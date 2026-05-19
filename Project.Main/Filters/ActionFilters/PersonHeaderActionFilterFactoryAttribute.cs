using Microsoft.AspNetCore.Mvc.Filters;

namespace Project.Main.Filters.ActionFilters;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class PersonHeaderActionFilterFactoryAttribute(string key, string value, int order = 0) : Attribute, IFilterFactory, IOrderedFilter
{
    private readonly string _key = key;
    private readonly string _value = value;
    public int Order { get; set; } = order;


    // This tells ASP.NET Core whether the filter instance can be reused across requests
    public bool IsReusable => false;

    public IFilterMetadata CreateInstance(IServiceProvider serviceProvider)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<ResponseHeaderFilter>>();

        return new ResponseHeaderFilter(logger, _key, _value);
    }

    private class ResponseHeaderFilter(ILogger<ResponseHeaderFilter> logger, string key, string value) : IActionFilter
    {
        private readonly ILogger<ResponseHeaderFilter> _logger = logger;
        private readonly string _key = key;
        private readonly string _value = value;

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("{FilterName}.{MethodName}", nameof(ResponseHeaderFilter), nameof(OnActionExecuting));
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("{FilterName}.{MethodName}", nameof(ResponseHeaderFilter), nameof(OnActionExecuted));
            }

            context.HttpContext.Response.Headers[_key] = _value;
        }
    }
}