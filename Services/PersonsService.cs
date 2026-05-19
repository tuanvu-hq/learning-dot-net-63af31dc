using Entities;
using Exceptions;
using RepositoryContracts;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using ServiceContracts.Helpers;
using Services.Helpers;

namespace Services;

public class PersonsService(ICountriesRepository countriesRepository, IPersonsRepository personsRepository) : IPersonsService
{
    private readonly ICountriesRepository _countriesRepository = countriesRepository;
    private readonly IPersonsRepository _personsRepository = personsRepository;


    public PersonResponse AddPerson(PersonAddRequest? personAddRequest)
    {
        ArgumentNullException.ThrowIfNull(personAddRequest);
        ValidationHelper.ModelValidation(personAddRequest);
        PersonsHelper.ThrowIfDuplicateName(personAddRequest.PersonName, _personsRepository.GetAllPersons());

        Person person = ConvertPersonAddRequestToPerson(personAddRequest);
        PersonResponse personResponse = person.ToPersonResponse();

        _personsRepository.AddPerson(person);

        return personResponse;
    }

    public List<PersonResponse> GetAllPersons()
    {
        return [.. _personsRepository.GetAllPersons().Select(person => person.ToPersonResponse())];
    }


    public PersonResponse? GetPersonByPersonID(Guid? personID)
    {
        if (personID == null) return null;

        Person? person = _personsRepository.GetPersonByPersonID(personID);

        if (person == null) return null;

        return person.ToPersonResponse();
    }

    public List<PersonResponse> GetFilteredPersons(string searchBy, string? searchString)
    {
        IEnumerable<PersonResponse> allPersons = _personsRepository.GetAllPersons().Select(person => person.ToPersonResponse());

        if (string.IsNullOrEmpty(searchString))
        {
            return [.. allPersons];
        }

        IEnumerable<PersonResponse> filteredPersons = string.IsNullOrEmpty(searchString)
        ? allPersons
        : searchBy switch
        {
            nameof(PersonResponse.PersonName) => allPersons.Where(p => !string.IsNullOrEmpty(p.PersonName) && p.PersonName.Contains(searchString, StringComparison.OrdinalIgnoreCase)),
            nameof(PersonResponse.Email) => allPersons.Where(p => !string.IsNullOrEmpty(p.Email) && p.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase)),
            nameof(PersonResponse.DateOfBirth) => allPersons.Where(p => p.DateOfBirth != null && p.DateOfBirth.Value.ToString("dd MMM yyyy").Contains(searchString, StringComparison.OrdinalIgnoreCase)),
            nameof(PersonResponse.Gender) => allPersons.Where(p => !string.IsNullOrEmpty(p.Gender) && p.Gender.Contains(searchString, StringComparison.OrdinalIgnoreCase)),
            nameof(PersonResponse.CountryID) => allPersons.Where(p => p.CountryID != null && p.CountryID.Value.ToString().Contains(searchString, StringComparison.OrdinalIgnoreCase)),
            nameof(PersonResponse.Address) => allPersons.Where(p => !string.IsNullOrEmpty(p.Address) && p.Address.Contains(searchString, StringComparison.OrdinalIgnoreCase)),
            _ => allPersons
        };

        return [.. filteredPersons];
    }

    public List<PersonResponse> GetSortedPersons(List<PersonResponse> personResponses, string sortBy, SortOrderOptions sortOrder)
    {
        if (string.IsNullOrEmpty(sortBy)) return personResponses;

        Func<PersonResponse, object?> keySelector = sortBy switch
        {
            nameof(PersonResponse.PersonName) => p => p.PersonName,
            nameof(PersonResponse.Email) => p => p.Email,
            nameof(PersonResponse.DateOfBirth) => p => p.DateOfBirth,
            nameof(PersonResponse.Age) => p => p.Age,
            nameof(PersonResponse.Country) => p => p.Country,
            nameof(PersonResponse.Address) => p => p.Address,
            nameof(PersonResponse.ReceiveNewsLetters) => p => p.ReceiveNewsLetters,
            _ => p => p.PersonName
        };

        var sorted = sortOrder == SortOrderOptions.ASC
            ? personResponses.OrderBy(keySelector)
            : personResponses.OrderByDescending(keySelector);

        return [.. sorted];
    }

    public PersonResponse UpdatePerson(PersonUpdateRequest? personUpdateRequest)
    {
        ArgumentNullException.ThrowIfNull(personUpdateRequest);
        ValidationHelper.ModelValidation(personUpdateRequest);

        Person? person = _personsRepository.GetPersonByPersonID(personUpdateRequest.PersonID);

        ArgumentNullException.ThrowIfNull(person);
        if (person == null)
        {
            throw new InvalidPersonIdException("Given Person ID is invalid");
        }

        person.PersonID = personUpdateRequest.PersonID;
        person.PersonName = personUpdateRequest.PersonName;
        person.Email = personUpdateRequest.Email;
        person.DateOfBirth = personUpdateRequest.DateOfBirth;
        person.Gender = personUpdateRequest.Gender.ToString();
        person.CountryID = personUpdateRequest.CountryID;
        person.Address = personUpdateRequest.Address;
        person.ReceiveNewsLetters = personUpdateRequest.ReceiveNewsLetters;

        _personsRepository.UpdatePerson(person);

        return person.ToPersonResponse();
    }

    public bool DeletePerson(Guid? personID)
    {
        if (!personID.HasValue)
        {
            throw new ArgumentNullException(nameof(personID));
        }

        Person? person = _personsRepository.GetPersonByPersonID(personID);

        if (person == null) return false;

        _personsRepository.DeletePersonByPersonID(personID);

        return true;
    }

    public async Task<PersonResponse> AddPersonAsync(PersonAddRequest? personAddRequest)
    {
        throw new NotImplementedException();
    }

    public async Task<List<PersonResponse>> GetAllPersonsAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<PersonResponse?> GetPersonByPersonIDAsync(Guid? personID)
    {
        throw new NotImplementedException();
    }

    public async Task<List<PersonResponse>> GetFilteredPersonsAsync(string searchBy, string? searchString)
    {
        throw new NotImplementedException();
    }

    public async Task<List<PersonResponse>> GetSortedPersonsAsync(List<PersonResponse> personResponses, string sortBy, SortOrderOptions sortOrder)
    {
        throw new NotImplementedException();
    }

    public async Task<PersonResponse> UpdatePersonAsync(PersonUpdateRequest? personUpdateRequest)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> DeletePersonAsync(Guid? personID)
    {
        throw new NotImplementedException();
    }

    private static Person ConvertPersonAddRequestToPerson(PersonAddRequest personAddRequest)
    {
        Person person = personAddRequest.ToPerson();

        return person;
    }
}
