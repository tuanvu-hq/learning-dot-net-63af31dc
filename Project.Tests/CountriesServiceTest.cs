using Entities;
using EntityFrameworkCoreMock;
using Microsoft.EntityFrameworkCore;
using Repositories;
using RepositoryContracts;
using ServiceContracts.DTO;
using Services;

namespace Project.Tests;

public class CountriesServiceTest
{
    private readonly CountriesService _countriesService;

    public CountriesServiceTest()
    {
        List<Country> countries = [];

        DbContextOptions<ApplicationDbContext>? options = new DbContextOptionsBuilder<ApplicationDbContext>().Options;
        DbContextMock<ApplicationDbContext> dbContextMock = new(options);
        ApplicationDbContext applicationDbContext = dbContextMock.Object;
        ICountriesRepository countriesRepository = new CountriesRepository(applicationDbContext);

        dbContextMock.CreateDbSetMock(temp => temp.Countries, countries);

        _countriesService = new CountriesService(countriesRepository);
    }

    #region AddCountry
    // Should throw ArgumentNullException when the CountryAddRequest is null
    [Fact]
    public void AddCountry_CountryIsNull()
    {
        CountryAddRequest? request = null;

        Assert.Throws<ArgumentNullException>(() =>
        {
            _countriesService.AddCountry(request);
        });
    }

    // Should throw ArgumentException when the CountryName is null
    [Fact]
    public void AddCountry_CountryNameIsNull()
    {
        CountryAddRequest? request = new() { CountryName = null };

        Assert.Throws<ArgumentNullException>(() =>
        {
            _countriesService.AddCountry(request);
        });
    }

    // Should throw ArgumentException when the CountryName already exists
    [Fact]
    public void AddCountry_CountryNameIsDuplicate()
    {
        CountryAddRequest request1 = new() { CountryName = "Norway" };
        CountryAddRequest request2 = new() { CountryName = "Norway" };

        _countriesService.AddCountry(request1);

        Assert.Throws<ArgumentException>(() =>
        {
            _countriesService.AddCountry(request2);
        });
    }

    // Should successfully insert the country when valid details are provided
    [Fact]
    public void AddCountry_Ok()
    {
        CountryAddRequest request = new() { CountryName = "Norway" };

        CountryResponse response = _countriesService.AddCountry(request);
        List<CountryResponse> list = _countriesService.GetAllCountries();

        Assert.NotEqual(Guid.Empty, response.CountryID);
        Assert.Equal(request.CountryName, response.CountryName);
        Assert.Contains(response, list);
    }
    #endregion

    #region GetAllCountries
    // The list should be empty by default when no countries have been added
    [Fact]
    public void GetAllCountries_EmptyList_ShouldReturnEmptyList()
    {
        List<CountryResponse> actualList = _countriesService.GetAllCountries();

        Assert.Empty(actualList);
    }

    // Should return all added countries in the list
    [Fact]
    public void GetAllCountries_AddFewCountries_ShouldReturnAllAddedCountries()
    {
        List<CountryAddRequest> requestList =
        [
            new() { CountryName = "Norway" },
            new() { CountryName = "Finland" },
        ];

        List<CountryResponse> expectedResponseList = [];

        foreach (CountryAddRequest request in requestList)
        {
            expectedResponseList.Add(_countriesService.AddCountry(request));
        }

        List<CountryResponse> actualCountryList = _countriesService.GetAllCountries();

        foreach (CountryResponse expectedResponse in expectedResponseList)
        {
            Assert.Contains(expectedResponse, actualCountryList);
        }
    }
    #endregion

    #region GetCountryByCountryID

    // Should return null when the provided CountryID is null
    [Fact]
    public void GetCountryByCountryID_NullCountryID_ShouldReturnNull()
    {
        Guid? countryID = null;

        CountryResponse? response = _countriesService.GetCountryByCountryID(countryID);

        Assert.Null(response);
    }

    [Fact]
    public void GetCountryByCountryID_ValidCountryID_ShouldReturnMatchingCountry()
    {
        CountryAddRequest request = new() { CountryName = "Norway" };
        CountryResponse expectedResponse = _countriesService.AddCountry(request);

        CountryResponse? actualResponse = _countriesService.GetCountryByCountryID(expectedResponse.CountryID);

        Assert.Equal(expectedResponse, actualResponse);
    }
    #endregion
}