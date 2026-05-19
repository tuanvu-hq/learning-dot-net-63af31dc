using Entities;
using ServiceContracts;
using ServiceContracts.DTO;
using RepositoryContracts;

namespace Services;

public class CountriesService(ICountriesRepository countriesRepository) : ICountriesService
{
    private readonly ICountriesRepository _countriesRepository = countriesRepository;

    /// <summary>
    /// Adds a new country to the system after validating the request.
    /// </summary>
    /// <param name="countryAddRequest">The request object containing country details.</param>
    /// <returns>The newly created country as a CountryResponse object.</returns>
    /// <exception cref="ArgumentNullException">Thrown when countryAddRequest is null.</exception>
    /// <exception cref="ArgumentException">Thrown when CountryName is null, empty, or already exists.</exception>
    public CountryResponse AddCountry(CountryAddRequest? countryAddRequest)
    {
        // Validation: Ensure the countryAddRequest is not null
        ArgumentNullException.ThrowIfNull(countryAddRequest);

        // Validation: Ensure the CountryName is provided
        ArgumentException.ThrowIfNullOrEmpty(countryAddRequest.CountryName);

        // Validation: Prevent duplicate country names
        if (_countriesRepository.GettCountryByCountryName(countryAddRequest.CountryName) != null)
        {
            throw new ArgumentException("The specified country name already exists.", nameof(countryAddRequest));
        }


        // Map the CountryAddRequest DTO to the Country domain model
        Country country = countryAddRequest.ToCountry();

        // Assign a unique identifier to the new country
        country.CountryID = Guid.NewGuid();

        // Persist the country object to the in-memory list
        _countriesRepository.AddCountry(country);

        return country.ToCountryResponse();
    }

    /// <summary>
    /// Returns all countries from the list.
    /// </summary>
    /// <returns>A list of CountryResponse objects.</returns>
    public List<CountryResponse> GetAllCountries()
    {
        // Map each Country domain model to a CountryResponse DTO and return as a list
        return [.. _countriesRepository.GetAllCountries().Select(country => country.ToCountryResponse())];
    }

    /// <summary>
    /// Searches for a country by its unique identifier.
    /// </summary>
    /// <param name="countryID">The CountryID (GUID) to search for.</param>
    /// <returns>The matching CountryResponse object if found; otherwise, null.</returns>
    public CountryResponse? GetCountryByCountryID(Guid? countryID)
    {
        // Validation: Return null if the provided countryID is null
        if (countryID == null)
        {
            return null;
        }

        // Search for the first country in the list that matches the given ID
        Country? country = _countriesRepository.GetCountryByCountryID(countryID);

        // Return null if no matching country was found
        if (country == null)
        {
            return null;
        }

        // Convert the domain model to a response DTO
        return country.ToCountryResponse();
    }

    public Task<CountryResponse> AsyncAddCountry(CountryAddRequest? countryAddRequest)
    {
        throw new NotImplementedException();
    }

    public Task<List<CountryResponse>> AsyncGetAllCountries()
    {
        throw new NotImplementedException();
    }

    public Task<CountryResponse?> AsyncGetCountryByCountryID(Guid? countryID)
    {
        throw new NotImplementedException();
    }
}