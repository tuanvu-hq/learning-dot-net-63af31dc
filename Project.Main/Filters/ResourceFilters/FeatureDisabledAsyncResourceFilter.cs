using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Project.Main.Filters.ResourceFilters;

public class FeatureDisabledAsyncResourceFilter(ILogger<FeatureDisabledAsyncResourceFilter> logger, bool isDisabled = true) : IAsyncResourceFilter
{
    private readonly ILogger<FeatureDisabledAsyncResourceFilter> _logger = logger;
    private readonly bool _isDisabled = isDisabled;

    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        if (_logger.IsEnabled(LogLevel.Information)) _logger.LogInformation("{FilterName}.{MethodName} - Before", nameof(FeatureDisabledAsyncResourceFilter), nameof(OnResourceExecutionAsync));

        if (_isDisabled)
        {
            context.Result = new NotFoundResult();
        }
        else
        {
            await next();
        }

        if (_logger.IsEnabled(LogLevel.Information)) _logger.LogInformation("{FilterName}.{MethodName} - After", nameof(FeatureDisabledAsyncResourceFilter), nameof(OnResourceExecutionAsync));

        context.HttpContext.Response.Headers.LastModified = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
    }
}
