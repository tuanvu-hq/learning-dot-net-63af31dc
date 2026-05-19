using System.Linq.Expressions;
using Entities;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;

namespace Repositories;

public class PersonsRepository(ApplicationDbContext db) : IPersonsRepository
{
    private readonly ApplicationDbContext _db = db;

    public Person AddPerson(Person person)
    {
        _db.Persons.Add(person);
        _db.SaveChanges();

        return person;
    }

    public List<Person> GetAllPersons()
    {
        return [.. _db.Persons.Include(p => p.Country)];
    }

    public List<Person> GetFilteredPersons(Expression<Func<Person, bool>> predicate)
    {
        return [.. _db.Persons.Include(p => p.Country).Where(predicate)];
    }

    public Person? GetPersonByPersonID(Guid? personID)
    {
        return _db.Persons.Include(p => p.Country).FirstOrDefault(temp => temp.PersonID == personID);
    }

    public Person UpdatePerson(Person person)
    {
        Person? matchingPerson = _db.Persons.FirstOrDefault(temp => temp.PersonID == person.PersonID);

        if (matchingPerson == null) return person;


        matchingPerson.PersonID = person.PersonID;
        matchingPerson.PersonName = person.PersonName;
        matchingPerson.Email = person.Email;
        matchingPerson.DateOfBirth = person.DateOfBirth;
        matchingPerson.Gender = person.Gender?.ToString();
        matchingPerson.CountryID = person.CountryID;
        matchingPerson.Address = person.Address;
        matchingPerson.ReceiveNewsLetters = person.ReceiveNewsLetters;

        _db.SaveChanges();

        return matchingPerson;
    }

    public bool DeletePersonByPersonID(Guid? personID)
    {
        _db.Persons.RemoveRange(_db.Persons.Where(temp => temp.PersonID == personID));
        int rowsDeleted = _db.SaveChanges();

        return rowsDeleted > 0;
    }
}
