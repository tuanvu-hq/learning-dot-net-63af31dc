using Entities;

namespace ServiceContracts.DTO;

/// <summary>
/// Represents a Data Transfer Object (DTO) for adding a new country.
/// </summary>
public class CountryAddRequest
{
    public string? CountryName { get; set; }

    /// <summary>
    /// Converts the current CountryAddRequest object into a Country domain model.
    /// </summary>
    /// <returns>A new Country object with the mapped properties.</returns>
    public Country ToCountry()
    {
        return new Country()
        {
            CountryName = CountryName
        };
    }
}