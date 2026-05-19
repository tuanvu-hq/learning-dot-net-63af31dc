using ServiceContracts.DTO;
using ServiceContracts.Enums;

namespace ServiceContracts;

public interface IPersonsService
{
    PersonResponse AddPerson(PersonAddRequest? personAddRequest);
    List<PersonResponse> GetAllPersons();
    PersonResponse? GetPersonByPersonID(Guid? personID);
    List<PersonResponse> GetFilteredPersons(string searchBy, string? searchString);
    List<PersonResponse> GetSortedPersons(List<PersonResponse> personResponses, string sortBy, SortOrderOptions sortOrder);
    PersonResponse UpdatePerson(PersonUpdateRequest? personUpdateRequest);
    bool DeletePerson(Guid? personID);
    Task<PersonResponse> AddPersonAsync(PersonAddRequest? personAddRequest);
    Task<List<PersonResponse>> GetAllPersonsAsync();
    Task<PersonResponse?> GetPersonByPersonIDAsync(Guid? personID);
    Task<List<PersonResponse>> GetFilteredPersonsAsync(string searchBy, string? searchString);
    Task<List<PersonResponse>> GetSortedPersonsAsync(List<PersonResponse> allPersons, string sortBy, SortOrderOptions sortOrder);
    Task<PersonResponse> UpdatePersonAsync(PersonUpdateRequest? personUpdateRequest);
    Task<bool> DeletePersonAsync(Guid? personID);
}
