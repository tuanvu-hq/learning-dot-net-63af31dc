using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using Project.Main.Controllers;
using ServiceContracts;
using ServiceContracts.DTO;

namespace Project.Main.Filters.ActionFilters;

public class PersonsCreateAndEditAsyncActionFilter(ICountriesService countriesService) : IAsyncActionFilter
{
    private readonly ICountriesService _countriesService = countriesService;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (context.Controller is PersonsController personsController)
        {
            if (!personsController.ModelState.IsValid)
            {
                var personRequest = context.ActionArguments["personRequest"];

                List<CountryResponse> countries = _countriesService.GetAllCountries();

                personsController.ViewBag.Countries = new SelectList(countries, nameof(CountryResponse.CountryID), nameof(CountryResponse.CountryName));

                context.Result = personsController.View(personRequest);
            }
        }
        else
        {
            await next();
        }
    }
}
