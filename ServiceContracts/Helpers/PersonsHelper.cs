using System.Runtime.CompilerServices;
using Entities;

namespace ServiceContracts.Helpers;

public static class PersonsHelper
{
    public static void ThrowIfDuplicateName(
        string? name,
        IEnumerable<Person?> persons,
        [CallerArgumentExpression(nameof(name))] string? paramName = null)
    {
        if (persons.Any(person => person?.PersonName == name))
        {
            throw new ArgumentException($"The name '{name}' already exists.", paramName);
        }
    }
}
