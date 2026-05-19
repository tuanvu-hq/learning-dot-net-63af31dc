using Microsoft.AspNetCore.Mvc.Filters;

namespace Project.Main.Filters.ResultFilters;

public class PersonsListAsyncResultFilter(ILogger<PersonsListAsyncResultFilter> logger) : IAsyncResultFilter
{
    private readonly ILogger<PersonsListAsyncResultFilter> _logger = logger;

    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (_logger.IsEnabled(LogLevel.Information)) _logger.LogInformation("{FilterName}.{MethodName} - Before", nameof(PersonsListAsyncResultFilter), nameof(OnResultExecutionAsync));

        await next();

        if (_logger.IsEnabled(LogLevel.Information)) _logger.LogInformation("{FilterName}.{MethodName} - After", nameof(PersonsListAsyncResultFilter), nameof(OnResultExecutionAsync));

        context.HttpContext.Response.Headers.LastModified = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
    }
}
