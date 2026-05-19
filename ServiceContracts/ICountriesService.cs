using ServiceContracts.DTO;

namespace ServiceContracts;

/// <summary>
/// Represents the business logic for manipulating the Country entity
/// </summary>
public interface ICountriesService
{
    /// <summary>
    /// Adds a ccountry object to the list of countries
    /// </summary>
    /// <param name="countryAddRequest">Country object to add</param>
    /// <returns>Returns the country object after adding it (including newly generated country id)</returns>
    CountryResponse AddCountry(CountryAddRequest? countryAddRequest);

    /// <summary>
    /// Retrieves all countries from the existing list.
    /// </summary>
    /// <returns>Returns a list of all countries as CountryResponse objects.</returns>
    List<CountryResponse> GetAllCountries();

    /// <summary>
    /// Retrieves a specific country based on the provided country ID.
    /// </summary>
    /// <param name="countryID">The unique identifier (GUID) of the country to search for.</param>
    /// <returns>A matching CountryResponse object, or null if the country is not found.</returns>
    CountryResponse? GetCountryByCountryID(Guid? countryID);

    Task<CountryResponse> AsyncAddCountry(CountryAddRequest? countryAddRequest);
    Task<List<CountryResponse>> AsyncGetAllCountries();
    Task<CountryResponse?> AsyncGetCountryByCountryID(Guid? countryID);
}
