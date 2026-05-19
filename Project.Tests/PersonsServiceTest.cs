using AutoFixture;
using Entities;
using EntityFrameworkCoreMock;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using Services;
using Xunit.Abstractions;
using FluentAssertions;
using RepositoryContracts;
using Repositories;

namespace Project.Tests;

public class PersonsServiceTest
{
    private readonly ICountriesService _countriesService;
    private readonly IPersonsService _personsService;
    private readonly ITestOutputHelper _testOutputHelper;
    private readonly IFixture _fixture;

    public PersonsServiceTest(ITestOutputHelper testOutputHelper)
    {
        _fixture = new Fixture();

        List<Country> countries = [];
        List<Person> persons = [];


        DbContextOptions<ApplicationDbContext>? options = new DbContextOptionsBuilder<ApplicationDbContext>().Options;
        DbContextMock<ApplicationDbContext> dbContextMock = new(options);
        ApplicationDbContext applicationDbContext = dbContextMock.Object;
        ICountriesRepository countriesRepository = new CountriesRepository(applicationDbContext);
        IPersonsRepository personsRepository = new PersonsRepository(applicationDbContext);

        dbContextMock.CreateDbSetMock(temp => temp.Countries, countries);
        dbContextMock.CreateDbSetMock(temp => temp.Persons, persons);

        _countriesService = new CountriesService(countriesRepository);
        _personsService = new PersonsService(countriesRepository, personsRepository);
        _testOutputHelper = testOutputHelper;
    }

    #region AddPerson

    [Fact]
    public void AddPerson_PersonIsNull()
    {
        PersonAddRequest? request = null;

        Action action = () => _personsService.AddPerson(request);

        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AddPerson_PersonNameIsNull()
    {
        PersonAddRequest? personAddRequest = _fixture
        .Build<PersonAddRequest>()
        .With(temp => temp.PersonName, null as string)
        .Create();

        Action action = () => _personsService.AddPerson(personAddRequest);

        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AddPerson_Ok()
    {
        PersonAddRequest personAddRequest = GetPersonAddRequestFixture();

        PersonResponse personResponse = _personsService.AddPerson(personAddRequest);
        List<PersonResponse> list = _personsService.GetAllPersons();

        personResponse.PersonID.Should().NotBeEmpty();
        list.Should().Contain(personResponse);
    }

    #endregion

    #region GetAllPersons

    [Fact]
    public void GetAllPersons_ListIsEmpty()
    {
        List<PersonResponse> list = _personsService.GetAllPersons();

        list.Should().BeEmpty();
    }


    [Fact]
    public void GetAllPersons_Ok()
    {
        bool shouldDebug = false;

        List<PersonAddRequest> requestList =
        [
            GetPersonAddRequestFixture(),
            GetPersonAddRequestFixture(),
        ];

        List<PersonResponse> expectedResponseList = [];

        foreach (PersonAddRequest personAddRequest in requestList)
        {
            expectedResponseList.Add(_personsService.AddPerson(personAddRequest));
        }

        if (shouldDebug)
        {
            _testOutputHelper.WriteLine("Expected: ");
            foreach (PersonResponse personResponse in expectedResponseList)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }
        }

        List<PersonResponse> actualPersonList = _personsService.GetAllPersons();

        if (shouldDebug)
        {
            _testOutputHelper.WriteLine("Result: ");
            foreach (PersonResponse personResponse in actualPersonList)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }
        }

        actualPersonList.Should().BeEquivalentTo(expectedResponseList);
    }

    #endregion

    #region GetPersonByPersonID

    [Fact]
    public void GetPersonByPersonID_PersonIDIsNull()
    {
        Guid? personID = null;

        PersonResponse? personResponse = _personsService.GetPersonByPersonID(personID);

        personResponse.Should().BeNull();
    }

    [Fact]
    public void GetPersonByPersonID_Ok()
    {
        CountryAddRequest countryAddRequest = GetCountryAddRequestFixture();
        _countriesService.AddCountry(countryAddRequest);

        PersonAddRequest personAddRequest = GetPersonAddRequestFixture();
        PersonResponse personResponse = _personsService.AddPerson(personAddRequest);
        PersonResponse? personResponseViaID = _personsService.GetPersonByPersonID(personResponse.PersonID);

        personResponseViaID.Should().Be(personResponse);
    }

    #endregion

    #region GetFilteredPersons

    [Fact]
    public void GetFilteredPersons_EmptySearchText()
    {
        List<PersonAddRequest> requestList =
        [
            GetPersonAddRequestFixture(),
            GetPersonAddRequestFixture(),
        ];

        List<PersonResponse> expectedPersonList = [];

        foreach (PersonAddRequest personAddRequest in requestList)
        {
            expectedPersonList.Add(_personsService.AddPerson(personAddRequest));
        }

        List<PersonResponse> personList = _personsService.GetFilteredPersons(nameof(Person.PersonName), "");

        personList.Should().Contain(expectedPersonList);
    }

    [Fact]
    public void GetFilteredPersons_Ok()
    {
        List<PersonAddRequest> requestList =
        [
            GetPersonAddRequestFixture(),
            _fixture
            .Build<PersonAddRequest>()
            .With(temp => temp.PersonName, "John Wick")
            .With(temp => temp.Email, "john.wick@email.com")
            .With(temp => temp.DateOfBirth, DateTime.Today.AddYears(-30))
            .Create()
        ];

        List<PersonResponse> expectedPersonList = [];

        foreach (PersonAddRequest personAddRequest in requestList)
        {
            expectedPersonList.Add(_personsService.AddPerson(personAddRequest));
        }

        List<PersonResponse> personList = _personsService.GetFilteredPersons(nameof(Person.PersonName), "john wick");

        personList.Should().NotBeEmpty();
        personList.Should().OnlyContain(p => p.PersonName != null &&
                                             p.PersonName.Contains("john wick", StringComparison.OrdinalIgnoreCase));
    }

    #endregion

    #region GetSortedPersons

    [Fact]
    public void GetSortedPersons_DescendingOrder()
    {
        List<PersonAddRequest> requestList =
        [
            GetPersonAddRequestFixture(),
            GetPersonAddRequestFixture(),
        ];

        List<PersonResponse> expectedPersonList = [];

        foreach (PersonAddRequest personAddRequest in requestList)
        {
            expectedPersonList.Add(_personsService.AddPerson(personAddRequest));
        }

        List<PersonResponse> personsList = _personsService.GetAllPersons();
        List<PersonResponse> sortedPersonsList = _personsService.GetSortedPersons(personsList, nameof(Person.PersonName), SortOrderOptions.DESC);

        var expectedSortedList = expectedPersonList
        .OrderByDescending(p => p.PersonName)
        .ToList();

        sortedPersonsList.Should().BeInDescendingOrder(p => p.PersonName);
    }

    #endregion

    #region UpdatePerson

    [Fact]
    public void UpdatePerson_PersonIsNull()
    {
        PersonUpdateRequest? personUpdateRequest = null;

        Action action = () => _personsService.UpdatePerson(personUpdateRequest);

        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void UpdatePerson_PersonIDIsInvalid()
    {
        PersonUpdateRequest? personUpdateRequest = _fixture
        .Build<PersonUpdateRequest>()
        .With(temp => temp.PersonID, Guid.NewGuid())
        .Create();

        Action action = () => _personsService.UpdatePerson(personUpdateRequest);

        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void UpdatePerson_PersonNameIsNull()
    {
        CountryAddRequest countryAddRequest = GetCountryAddRequestFixture();
        CountryResponse countryResponse = _countriesService.AddCountry(countryAddRequest);

        PersonAddRequest personAddRequest = GetPersonAddRequestFixture();
        PersonResponse personResponse = _personsService.AddPerson(personAddRequest);

        PersonUpdateRequest personUpdateRequest = personResponse.ToPersonUpdateRequest();
        personUpdateRequest.PersonName = null;

        Action action = () => _personsService.UpdatePerson(personUpdateRequest);

        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void UpdatePerson_Ok()
    {
        CountryAddRequest countryAddRequest = GetCountryAddRequestFixture();

        _countriesService.AddCountry(countryAddRequest);

        PersonAddRequest personAddRequest = GetPersonAddRequestFixture();
        PersonResponse personResponse = _personsService.AddPerson(personAddRequest);

        PersonUpdateRequest personUpdateRequest = personResponse.ToPersonUpdateRequest();
        personUpdateRequest.PersonName = "Johny Wicko";

        PersonResponse updatedPerson = _personsService.UpdatePerson(personUpdateRequest);
        PersonResponse? personByID = _personsService.GetPersonByPersonID(updatedPerson.PersonID);

        personByID.Should().Be(updatedPerson);
    }

    #endregion

    #region DeletePerson

    [Fact]
    public void DeletePerson_PersonIDIsInvalid()
    {
        bool isPersonDeleted = _personsService.DeletePerson(Guid.NewGuid());

        isPersonDeleted.Should().BeFalse();
    }

    [Fact]
    public void DeletePerson_Ok()
    {
        CountryAddRequest countryAddRequest = GetCountryAddRequestFixture();

        _countriesService.AddCountry(countryAddRequest);

        PersonAddRequest personAddRequest = GetPersonAddRequestFixture();
        PersonResponse personResponse = _personsService.AddPerson(personAddRequest);
        bool isPersonDeleted = _personsService.DeletePerson(personResponse.PersonID);

        isPersonDeleted.Should().BeTrue();
    }

    #endregion

    private CountryAddRequest GetCountryAddRequestFixture()
    {
        return _fixture.Create<CountryAddRequest>();
    }

    private PersonAddRequest GetPersonAddRequestFixture()
    {
        return _fixture
        .Build<PersonAddRequest>()
        .With(temp => temp.PersonName, string.Concat(_fixture.Create<string>().Where(char.IsLetter)) + " Smith")
        .With(temp => temp.Email, $"{_fixture.Create<string>()[..5]}@email.com")
        .With(temp => temp.DateOfBirth, DateTime.Today.AddYears(-30))
        .Create();
    }
}
