using Entities;

namespace RepositoryContracts;

public interface ICountriesRepository
{
    Country AddCountry(Country country);
    List<Country> GetAllCountries();
    Country? GetCountryByCountryID(Guid? countryID);
    Country? GettCountryByCountryName(string countryName);
}
