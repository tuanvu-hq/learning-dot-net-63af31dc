using Entities;
using RepositoryContracts;

namespace Repositories;

public class CountriesRepository(ApplicationDbContext db) : ICountriesRepository
{
    private readonly ApplicationDbContext _db = db;

    public Country AddCountry(Country country)
    {
        _db.Countries.Add(country);
        _db.SaveChanges();

        return country;
    }

    public List<Country> GetAllCountries()
    {
        return [.. _db.Countries];
    }

    public Country? GetCountryByCountryID(Guid? countryID)
    {
        return _db.Countries.FirstOrDefault(temp => temp.CountryID == countryID);
    }

    public Country? GettCountryByCountryName(string countryName)
    {
        return _db.Countries.FirstOrDefault(temp => temp.CountryName == countryName);
    }
}
