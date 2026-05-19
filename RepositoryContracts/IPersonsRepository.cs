using System.Linq.Expressions;
using Entities;

namespace RepositoryContracts;

public interface IPersonsRepository
{
    Person AddPerson(Person person);
    List<Person> GetAllPersons();
    List<Person> GetFilteredPersons(Expression<Func<Person, bool>> predicate);
    Person? GetPersonByPersonID(Guid? personID);
    Person UpdatePerson(Person person);
    bool DeletePersonByPersonID(Guid? personID);
}
