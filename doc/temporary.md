```cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
    public IActionResult Index(string searchBy, string? searchString, string sortBy = nameof(PersonResponse.PersonName), SortOrderOptions sortOrder = SortOrderOptions.ASC)
    {
        _logger.LogInformation("Index action of PersonsController started. SearchBy: {SearchBy}, SearchString: {SearchString}", searchBy, searchString);

        // ...
    }

    [HttpGet]
    [Route("[action]")]
    public IActionResult Create()
    {
        _logger.LogInformation("Create (HttpGet) action of PersonsController started.");

        // ...
    }

    [HttpPost]
    [Route("[action]")]
    public IActionResult Create(PersonAddRequest personAddRequest)
    {
        _logger.LogInformation("Create (HttpPost) action initiated for Person: {PersonName}", personAddRequest.PersonName);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Create Person failed due to invalid model state. Errors: {ModelStateErrors}");

            // ...
        }

        PersonResponse personResponse = _personsService.AddPerson(personAddRequest);
            _logger.LogInformation("Person successfully created with ID: {PersonID}", personResponse.PersonID);

        // ...
    }

    [HttpGet]
    [Route("[action]/{personID}")]
    public IActionResult Edit(Guid? personID)
    {
        _logger.LogInformation("Edit (HttpGet) action requested for PersonID: {PersonID}", personID);

        if (personID == null)
        {
            _logger.LogWarning("Edit requested but PersonID was null.");

            // ...
        }

        // ...
    }

    [HttpPost]
    [Route("[action]/{personID}")]
    public IActionResult Edit(PersonUpdateRequest personUpdateRequest)
    {
        _logger.LogInformation("Edit (HttpPost) action initiated for PersonID: {PersonID}", personUpdateRequest.PersonID);

        if (personID == null)
        {
            _logger.LogWarning("Edit requested but PersonID was null.");

            // ...
        }

        _logger.LogInformation("PersonID: {PersonID} successfully updated.", updatedPerson.PersonID);

        // ...
    }

    [HttpGet]
    [Route("[action]/{personID}")]
    public IActionResult Delete(Guid? personID)
    {
        _logger.LogInformation("Delete (HttpGet) confirmation page requested for PersonID: {PersonID}", personID);

        if (personID == null)
        {
            _logger.LogWarning("Delete confirmation requested but PersonID was null.");

            // ...
        }

        // ...
    }

    [HttpPost]
    [Route("[action]/{personID}")]
    public IActionResult Delete(PersonUpdateRequest personUpdateRequest)
    {
        _logger.LogInformation("Delete (HttpPost) action initiated for PersonID: {PersonID}", personUpdateRequest.PersonID);

        if (personID == null)
        {
            _logger.LogWarning("Delete confirmation requested but PersonID was null.");

            // ...
        }

        _logger.LogInformation("PersonID: {PersonID} was successfully deleted.", personUpdateRequest.PersonID);

        // ...
    }
}
```
