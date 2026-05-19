using Entities;

namespace ServiceContracts.DTO;

/// <summary>
/// Represents a Data Transfer Object (DTO) used as the return type for most Country service methods.
/// </summary>
public class CountryResponse
{
    public Guid CountryID { get; set; }
    public string? CountryName { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj == null) return false;
        if (obj.GetType() != typeof(CountryResponse)) return false;

        CountryResponse compare = (CountryResponse)obj;

        return CountryID == compare.CountryID &&
        CountryName == compare.CountryName;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CountryID, CountryName);
    }
}

public static class CountryExtensions
{
    /// <summary>
    /// An extension method to convert a Country domain model into a CountryResponse DTO.
    /// </summary>
    /// <param name="country">The Country object to be converted.</param>
    /// <returns>A CountryResponse object containing the mapped properties.</returns>
    public static CountryResponse ToCountryResponse(this Country country)
    {
        return new()
        {
            CountryID = country.CountryID,
            CountryName = country.CountryName
        };
    }
}