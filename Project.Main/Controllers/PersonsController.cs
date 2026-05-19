using Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Project.Main.Filters.ActionFilters;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;

namespace Project.Main.Controllers;

[Route("[controller]")]
public class PersonsController(IPersonsService personsService, ICountriesService countriesService, ILogger<PersonsController> logger) : Controller
{
    private readonly IPersonsService _personsService = personsService;
    private readonly ICountriesService _countriesService = countriesService;
    private readonly ILogger<PersonsController> _logger = logger;

    [HttpGet]
    [Route("[action]")]
    [Route("/")]
    [TypeFilter(typeof(PersonsListActionFilter))]
    [TypeFilter(typeof(ResponseHeaderActionFilter), Arguments = new object[] { "X-Custom-Key", "Custom-Value", 1 })]
    public IActionResult Index(string searchBy, string? searchString, string sortBy = nameof(PersonResponse.PersonName), SortOrderOptions sortOrder = SortOrderOptions.ASC)
    {
        List<PersonResponse> persons = _personsService.GetFilteredPersons(searchBy, searchString);
        List<PersonResponse> sortedPersons = _personsService.GetSortedPersons(persons, sortBy, sortOrder);

        ViewBag.SearchFields = new Dictionary<string, string>()
        {
            { nameof(PersonResponse.PersonName), "Person name" },
            { nameof(PersonResponse.Email), "Email" },
            { nameof(PersonResponse.DateOfBirth), "Date of birth" },
            { nameof(PersonResponse.Gender), "Gender" },
            { nameof(PersonResponse.CountryID), "Country" },
            { nameof(PersonResponse.Address), "Address" },
        };

        return View(sortedPersons);
    }

    [HttpGet]
    [Route("[action]")]
    public IActionResult Create()
    {
        List<CountryResponse> countries = _countriesService.GetAllCountries();

        ViewBag.Countries = new SelectList(countries, nameof(CountryResponse.CountryID), nameof(CountryResponse.CountryName));

        return View();
    }

    [HttpPost]
    [Route("[action]")]
    [TypeFilter(typeof(PersonsCreateAndEditAsyncActionFilter))]
    public IActionResult Create(PersonAddRequest personRequest)
    {
        _personsService.AddPerson(personRequest);

        return RedirectToAction("Index");
    }

    [HttpGet]
    [Route("[action]/{personID}")]
    public IActionResult Edit(Guid? personID)
    {
        PersonResponse? personResponse = _personsService.GetPersonByPersonID(personID);

        if (personResponse == null)
        {
            return RedirectToAction("Index");
        }

        PersonUpdateRequest personUpdateRequest = personResponse.ToPersonUpdateRequest();
        List<CountryResponse> countries = _countriesService.GetAllCountries();

        ViewBag.Countries = new SelectList(countries, nameof(CountryResponse.CountryID), nameof(CountryResponse.CountryName));

        return View(personUpdateRequest);
    }

    [HttpPost]
    [Route("[action]/{personID}")]
    [TypeFilter(typeof(PersonsCreateAndEditAsyncActionFilter))]
    public IActionResult Edit(PersonUpdateRequest personRequest)
    {
        PersonResponse? personResponse = _personsService.GetPersonByPersonID(personRequest.PersonID);

        if (personResponse == null)
        {
            return RedirectToAction("Index");
        }

        _personsService.UpdatePerson(personRequest);

        return RedirectToAction("Index");
    }

    [HttpGet]
    [Route("[action]/{personID}")]
    public IActionResult Delete(Guid? personID)
    {
        PersonResponse? personResponse = _personsService.GetPersonByPersonID(personID);

        if (personResponse == null)
        {
            return RedirectToAction("Index");
        }

        return View(personResponse);
    }

    [HttpPost]
    [Route("[action]/{personID}")]
    public IActionResult Delete(PersonUpdateRequest personUpdateRequest)
    {
        PersonResponse? personResponse = _personsService.GetPersonByPersonID(personUpdateRequest.PersonID);

        if (personResponse == null) return RedirectToAction("Index");

        if (personResponse.PersonName != personUpdateRequest.PersonName)
        {
            ModelState.AddModelError("PersonName", "The name entered does not match the person you are trying to delete.");

            return View(personResponse);
        }

        _personsService.DeletePerson(personUpdateRequest.PersonID);

        return RedirectToAction("Index");
    }
}
