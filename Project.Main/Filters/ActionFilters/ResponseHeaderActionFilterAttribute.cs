using Microsoft.AspNetCore.Mvc.Filters;

namespace Project.Main.Filters.ActionFilters;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class ResponseHeaderActionFilterAttribute : ActionFilterAttribute
{
    private readonly string _key;
    private readonly string _value;

    public ResponseHeaderActionFilterAttribute(string key, string value, int order = 0)
    {
        _key = key;
        _value = value;
        Order = order;
    }

    public override void OnActionExecuted(ActionExecutedContext context)
    {
        context.HttpContext.Response.Headers[_key] = _value;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
    }
}