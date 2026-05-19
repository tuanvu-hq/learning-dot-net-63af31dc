using Microsoft.AspNetCore.Mvc.Filters;
using Project.Main.Controllers;
using ServiceContracts.DTO;

namespace Project.Main.Filters.ActionFilters;

public class PersonsListActionFilter(ILogger<PersonsListActionFilter> logger) : IActionFilter
{
    private readonly ILogger<PersonsListActionFilter> _logger = logger;

    public void OnActionExecuted(ActionExecutedContext context)
    {
        if (_logger.IsEnabled(LogLevel.Information)) _logger.LogInformation("{FilterName}.{MethodName}", nameof(PersonsListActionFilter), nameof(OnActionExecuted));

        PersonsController personsController = (PersonsController)context.Controller;
        IDictionary<string, object?>? parameters = (IDictionary<string, object?>?)context.HttpContext.Items["arguments"];

        if (parameters != null)
        {
            if (parameters.TryGetValue("searchBy", out object? searchByObj))
            {
                personsController.ViewData["CurrentSearchBy"] = Convert.ToString(searchByObj);
            }

            if (parameters.TryGetValue("searchString", out object? searchStringObj))
            {
                personsController.ViewData["CurrentSearchString"] = Convert.ToString(searchStringObj);
            }

            if (parameters.TryGetValue("sortBy", out object? sortByObj))
            {
                personsController.ViewData["CurrentSortBy"] = Convert.ToString(sortByObj);
            }

            if (parameters.TryGetValue("sortOrder", out object? sortOrderObj))
            {
                personsController.ViewData["CurrentSortOrder"] = Convert.ToString(sortOrderObj);
            }
        }
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (_logger.IsEnabled(LogLevel.Information)) _logger.LogInformation("{FilterName}.{MethodName}", nameof(PersonsListActionFilter), nameof(OnActionExecuting));

        context.HttpContext.Items["arguments"] = context.ActionArguments;

        if (context.ActionArguments.TryGetValue("searchBy", out var searchByObj))
        {
            string? searchBy = Convert.ToString(searchByObj);

            if (!string.IsNullOrEmpty(searchBy))
            {
                var searchByOptions = new List<string>()
                {
                    nameof(PersonResponse.PersonName),
                    nameof(PersonResponse.Email),
                    nameof(PersonResponse.DateOfBirth),
                    nameof(PersonResponse.Gender),
                    nameof(PersonResponse.CountryID),
                    nameof(PersonResponse.Address),
                };

                if (!searchByOptions.Contains(searchBy))
                {
                    _logger.LogInvalidSearchBy(searchBy);

                    context.ActionArguments["searchBy"] = nameof(PersonResponse.PersonName);
                }
            }
        }
    }
}

public static partial class LogExtensions
{
    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "PersonsListActionFilter - OnActionExecuting - searchBy {SearchBy} not valid")]
    public static partial void LogInvalidSearchBy(this ILogger logger, string searchBy);
}